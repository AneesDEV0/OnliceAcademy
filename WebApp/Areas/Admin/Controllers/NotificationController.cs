using AutoMapper;
using Data.Constants;
using Data.DbContext;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Notifications;
using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.NotificationService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Filters;
using WebApp.ViewModel.Notification;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = RoleNames.Admin)]
    public class NotificationController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;

        public NotificationController(ApplicationDbContext dbContext,
            IMapper mapper, INotificationService notificationService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _notificationService = notificationService;
        }

        [Authorize(Policy = Notifications.View)]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var courses = await _dbContext.Courses
                .Include(s => s.Category)
                .OrderBy(s => s.Category.Order)
                .Select(s => _mapper.Map<CourseNameDto>(s))
                .ToListAsync();

            return View(new CreateNotificationVM
            {
                Notification = new CreateNotificationDto(),
                Courses = courses,
            });
        }

        [Authorize(Policy = Notifications.Send)]
        [HttpPost]
        [AjaxOnly]
        public async Task<OperationResult> Create(CreateNotificationDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            if (input.SendTo == 1)
            {
                await _notificationService
                    .SendFcmToAllStudentsAsync(
                    input.Title,
                    input.Body,
                    Data.Enums.NotificationType.AdminMessage);
            }
            else if (input.SendTo == 2)
            {
                if (input.CourseId == null)
                {
                    ModelState.AddModelError("CourseId", Global.CourseIsRequiredForSendTo);

                    return new OperationResult(false, GetModelErrors());
                }

                var course = await _dbContext.Courses
                       .Include(s => s.Category)
                       .Where(s => s.Id == input.CourseId)
                       .Select(s => _mapper.Map<CourseNameDto>(s))
                       .FirstAsync();

                await _notificationService
                    .SendFcmToCourseTopicAsync(
                    course,
                    input.Title,
                    input.Body,
                    Data.Enums.NotificationType.AdminMessage);
            }

            return new OperationResult(true, Global.NotificationSentSuccessfully);
        }

        protected string GetModelErrors()
        {
            return string.Join("<br>", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage));
        }
    }
}
