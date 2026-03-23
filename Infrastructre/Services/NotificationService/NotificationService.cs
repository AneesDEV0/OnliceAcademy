using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.DbContext;
using Data.Enums;
using Data.Models;
using EFCore.BulkExtensions;
using FirebaseAdmin.Messaging;
using Infrastructre.Dtos.Notifications;
using Infrastructre.Dtos.Course;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Infrastructre.Services.NotificationService
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<NotificationService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public NotificationService(ApplicationDbContext dbContext,
            IMapper mapper, ILogger<NotificationService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> SendFcmToStudentAsync(int studentProfileId, string title, string body, NotificationType type, int? dataId = null, string? imageRelativePath = null)
        {
            var deviceFcmToken = await _dbContext.StudentProfiles
                 .Where(s => s.Id == studentProfileId)
                 .Select(s => s.UserDevice != null ? s.UserDevice.FCMToken : null)
                 .FirstOrDefaultAsync();

            if (!string.IsNullOrWhiteSpace(deviceFcmToken))
            {
                var message = new Message
                {
                    Token = deviceFcmToken,
                    Notification = new Notification
                    {
                        Title = title,
                        Body = body,
                        ImageUrl = BuildImageUrl(imageRelativePath),
                    },
                    Data = BuildNotificationData(type, dataId),
                };

                try
                {
                    await FirebaseMessaging.DefaultInstance.SendAsync(message);
                }
                catch (FirebaseMessagingException ex)
                {
                    _logger.LogWarning(ex, "Failed to send FCM to token {Token}. Reason: {Reason}", deviceFcmToken, ex.Message);
                }
            }
            try
            {
                var appNotification = new AppNotification
                {
                    StudentProfileId = studentProfileId,
                    Title = title,
                    Body = body,
                    Type = type,
                    DataId = dataId.ToString(),
                    IsRead = false,
                    DateCreated = DateTime.UtcNow,
                };

                _dbContext.AppNotifications.Add(appNotification);

                await _dbContext.SaveChangesAsync();
            }
            catch
            {
                return false;
            }

            return true;
        }

        public async Task SendFcmToCourseTopicAsync(CourseNameDto subject, string title, string body, NotificationType type)
        {
            var message = new Message
            {
                Topic = $"subject{subject.Id}",
                Notification = new Notification
                {
                    Title = title,
                    Body = body,
                    ImageUrl = BuildImageUrl(subject.CoursePhotoPath),
                },
                Data = BuildNotificationData(type, subject.Id),
            };

            try
            {
                await FirebaseMessaging.DefaultInstance.SendAsync(message);
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogWarning(ex, "Failed to send FCM notification to subject: {subject}", subject.Name);
            }

            var studentIds = await _dbContext.Subscriptions
                .Where(s => s.CourseId == subject.Id)
                .Where(s => s.SubscriptionStatus == SubscriptionStatus.Active)
                .Select(s => s.StudentProfileId)
                .ToListAsync();

            var notifications = studentIds.Select(id => new AppNotification
            {
                StudentProfileId = id,
                Title = title,
                Body = body,
                Type = type,
                DataId = subject.Id.ToString(),
                IsRead = false,
                DateCreated = DateTime.UtcNow,
            }).ToList();

            await _dbContext.BulkInsertAsync(notifications);
        }

        public async Task SendFcmToAllStudentsAsync(string title, string body, NotificationType type)
        {
            var message = new Message
            {
                Topic = "all",
                Notification = new Notification
                {
                    Title = title,
                    Body = body,       
                },
                Data = BuildNotificationData(type, null),
            };

            try
            {
                await FirebaseMessaging.DefaultInstance.SendAsync(message);
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogWarning(ex, "Failed to send FCM notification to all students");
            }

            var studentIds = await _dbContext.StudentProfiles
                .Select(s => s.Id)
                .ToListAsync();

            var notifications = studentIds.Select(id => new AppNotification
            {
                StudentProfileId = id,
                Title = title,
                Body = body,
                Type = type,
                DataId = null,
                IsRead = false,
                DateCreated = DateTime.UtcNow,
            }).ToList();

            try
            {
                foreach (var batch in notifications.Chunk(1000))
                {
                    await _dbContext.BulkInsertAsync(batch);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to bulk insert notifications.");
            }
        }

        public async Task<Result<AppNotificationListResultDto>> GetStudentAppNotificationsAsync(string userId, int? skipCount, int? limitCount)
        {
            if (!int.TryParse(userId, out int parsedUserId))
                return Result<AppNotificationListResultDto>.Fail(ApiResources.UserNotFound,
                  (int)HttpStatusCode.NotFound);

            int? studentProfileId = await _dbContext.StudentProfiles
                .Where(sp => sp.ApplicationUserId == parsedUserId)
                .Select(sp => sp.Id)
                .FirstOrDefaultAsync();

            if (studentProfileId == null)
                return Result<AppNotificationListResultDto>.Fail(ApiResources.UserNotFound,
                  (int)HttpStatusCode.NotFound);

            var query = _dbContext.AppNotifications
                .AsNoTracking()
                .Where(n => n.StudentProfileId == studentProfileId);

            var data = await query
                .OrderByDescending(n => n.DateCreated)
                .Skip(skipCount ?? 0)
                .Take(limitCount ?? int.MaxValue)
                .ProjectTo<AppNotificationDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            var stats = await query
                .GroupBy(n => 1)
                .Select(g => new
                    {
                        TotalCount = g.Count(),
                        UnreadCount = g.Count(n => !n.IsRead)
                    })
                .FirstOrDefaultAsync();

            var listResultDto = new AppNotificationListResultDto
            {
                TotalCount = stats?.TotalCount ?? 0,
                UnreadCount = stats?.UnreadCount ?? 0,
                AppNotifications = data
            };

            return Result<AppNotificationListResultDto>.Success(listResultDto);
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _dbContext.AppNotifications.FindAsync(notificationId);

            if (notification != null && !notification.IsRead)
            {
                notification.IsRead = true;

                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            if (!int.TryParse(userId, out int parsedUserId))
                return;

            int? studentProfileId = await _dbContext.StudentProfiles
                .Where(sp => sp.ApplicationUserId == parsedUserId)
                .Select(sp => sp.Id)
                .FirstOrDefaultAsync();

            if (studentProfileId == null)
                return;

            await _dbContext.AppNotifications
                .Where(n => n.StudentProfileId == studentProfileId && !n.IsRead)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(n => n.IsRead, true));
        }

        public async Task SubscribeStudentToAllTopicAsync(string? fcmToken)
        {
            if (string.IsNullOrWhiteSpace(fcmToken))
                return;

            try
            {
                await FirebaseMessaging.DefaultInstance.SubscribeToTopicAsync(
                    new List<string> { fcmToken },
                    "all"
                );
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogWarning(ex, "Failed to subscribe FCM token '{Token}' to topic 'all'", fcmToken);
            }
        }

        public async Task UnsubscribeStudentFromAllTopicAsync(string? fcmToken)
        {
            if (string.IsNullOrWhiteSpace(fcmToken))
                return;

            try
            {
                await FirebaseMessaging.DefaultInstance.UnsubscribeFromTopicAsync(
                    new List<string> { fcmToken },
                    "all"
                );
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogWarning(ex, "Failed to unsubscribe FCM token '{Token}' from topic 'all'", fcmToken);
            }
        }

        public async Task SubscribeStudentToCourseTopicAsync(string? fcmToken, int subjectId)
        {
            if (string.IsNullOrWhiteSpace(fcmToken))
                return;

            string topic = $"subject{subjectId}";

            try
            {
                await FirebaseMessaging.DefaultInstance.SubscribeToTopicAsync(
                    new List<string> { fcmToken },
                    topic
                );
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogWarning(ex, "Failed to subscribe FCM token '{Token}' to topic '{Topic}'", fcmToken, topic);
            }
        }

        public async Task UnsubscribeStudentFromCourseTopicAsync(string? fcmToken, int subjectId)
        {
            if (string.IsNullOrWhiteSpace(fcmToken))
                return;

            string topic = $"subject{subjectId}";

            try
            {
                await FirebaseMessaging.DefaultInstance.UnsubscribeFromTopicAsync(
                    new List<string> { fcmToken },
                    topic
                );
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogWarning(ex, "Failed to unsubscribe FCM token '{Token}' from topic '{Topic}'", fcmToken, topic);
            }
        }

        private Dictionary<string, string?> BuildNotificationData(NotificationType type, int? dataId)
            => new()
            {
                { "type", type.ToString() },
                { "dataId", dataId.ToString() }
            };

        private string? BuildImageUrl(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath))
                return null;

            return $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}{relativePath}";
        }

    }
}
