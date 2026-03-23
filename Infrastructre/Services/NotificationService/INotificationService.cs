using Data.Enums;
using Infrastructre.Dtos.Notifications;
using Infrastructre.Dtos.Course;
using Infrastructre.Shared;

namespace Infrastructre.Services.NotificationService
{
    public interface INotificationService
    {
        public Task<bool> SendFcmToStudentAsync(int studentProfileId, string title, string body, NotificationType type, int? dataId = null, string? imageRelativePath = null);

        public Task SendFcmToCourseTopicAsync(CourseNameDto course, string title, string body, NotificationType type);

        public Task SendFcmToAllStudentsAsync(string title, string body, NotificationType type);

        public Task<Result<AppNotificationListResultDto>> GetStudentAppNotificationsAsync(string userId, int? skipCount, int? limitCount);

        public Task MarkAsReadAsync(int notificationId);

        public Task MarkAllAsReadAsync(string userId);

        public Task SubscribeStudentToAllTopicAsync(string? fcmToken);

        public Task UnsubscribeStudentFromAllTopicAsync(string? fcmToken);

        public Task SubscribeStudentToCourseTopicAsync(string? fcmToken, int courseId);

        public Task UnsubscribeStudentFromCourseTopicAsync(string? fcmToken, int courseId);

    }
}
