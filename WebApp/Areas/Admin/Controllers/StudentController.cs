using Data.Constants;
using Data.Enums;
using Infrastructre.Dtos.Banners;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.MvcServices.Students;
using Infrastructre.Services.PermissionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using WebApp.Filters;
using WebApp.ViewModel;
using WebApp.ViewModel.Student;
using WebApp.ViewModel.Subscription;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = RoleNames.Admin)]
    public class StudentController : BaseController
    {
        private readonly IStudentsService _studentsService;
        private readonly IPermissionService _permissionService;

        public StudentController(
              IPermissionService permissionService,
            ICompositeViewEngine viewEngine,
            IStudentsService studentsService) : base(viewEngine)
        {
            _permissionService = permissionService;
            _studentsService = studentsService;
        }

        [Authorize(Policy = Students.View)]
        [HttpGet] // Get Student Index View
        public async Task<IActionResult> Index(string isActive)
        {
            return View(new IndexStudentVM
            {
                Countries = await _studentsService.GetCountriesAsync(),
                Cities = await _studentsService.GetCitiesAsync(),
                IsActive = isActive
            });
        }

        [Authorize(Policy = Students.View)]
        [HttpPost] // display Student DateTable
        [AjaxOnly]
        public async Task<IActionResult> GetAll()
        {
            var inputSearch = Request.Form["search[value]"].ToString().Trim();
            var obj = !string.IsNullOrEmpty(inputSearch)
                ? JsonConvert.DeserializeObject<StudentProfileDto>(inputSearch) : new StudentProfileDto();

            var result = await _studentsService.GetAllStudentsAsync(new PagedResultRequestDto<StudentProfileDto>
            {
                SearchValue = obj,
                SortColumn = Request.Form[string.Concat("columns[", Request.Form["order[0][column]"], "][name]")],
                SortColumnDirection = Request.Form["order[0][dir]"],
                PageSize = int.Parse(Request.Form["length"]),
                Skip = int.Parse(Request.Form["start"])
            });

            HashSet<string> userPermissions = (await _permissionService.GetPermissionsByUserAsync(User)).ToHashSet();

            var data = result.Data.Select(student => new
            {
                student.Id,
                student.FullName,
                student.PhoneNumber,
                student.PhoneNumberConfirmed,
                student.SchoolName,
                student.City,
                student.Gender,
                student.ProfilePhotoPath,
                student.IsActive,
                Actions = RenderPartialViewToString("_TableActionsPartial", new TableActionViewModel
                {
                    Id = student.Id,
                    UserPermissions = userPermissions,
                    MenuWidth = "w-175px",
                    Actions = new List<TableActionItem>
                    {
                        new TableActionItem
                        {
                            Text = Global.Details,
                            CssClass = "btn-active-color-primary bg-hover-light-primary",
                            IconSvg = SvgIcons.DetailsIcon,
                            ActionClass = "btnDetails",
                            PermissionName = Students.View,
                        },
                        new TableActionItem {
                            Text = (bool)student.PhoneNumberConfirmed ? Global.UnconfirmPhoneNumber : Global.ConfirmPhoneNumber,
                            CssClass = (bool)student.PhoneNumberConfirmed ? "btn-active-color-warning bg-hover-light-warning" : "btn-active-color-success bg-hover-light-success",
                            IconSvg = SvgIcons.ActivationIcon,
                            ActionClass = "btnToggleConfirmation",
                            PermissionName = Students.TogglePhoneConfirmation,
                        },
                        new TableActionItem {
                            Text = (bool)student.IsActive ? Global.Deactivate : Global.Activate,
                            CssClass = (bool)student.IsActive ? "btn-active-color-warning bg-hover-light-warning" : "btn-active-color-success bg-hover-light-success",
                            IconSvg = SvgIcons.ActivationIcon,
                            ActionClass = "btnToggleActivation",
                            PermissionName = Students.ToggleActivation,
                        },
                        new TableActionItem
                        {
                            Text = Global.Delete,
                            CssClass = "btn-active-color-danger bg-hover-light-danger",
                            IconSvg = SvgIcons.DeleteIcon,
                            ActionClass = "btnDelete",
                            PermissionName = Students.Delete,
                        }
                    }
                })
            });

            return Ok(new { recordsFiltered = result.TotalCount, result.TotalCount, data });
        }

        [Authorize(Policy = Students.View)]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentsService.GetStudentDetailsAsync(id);
            if (student == null)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    // حالة الطلب من (Ajax)
                    return Json(new OperationResult(false, Global.NotFound));
                }

                // حالة الطلب العادي (فتح بالرابط) => عرض توستر وتوجيه إلى Index
                TempData["ErrorMessage"] = Global.StudentNotFound;
                return RedirectToAction("Index");
            }

            return View(student);
        }

        [Authorize(Policy = Students.ToggleActivation)]
        [HttpPost] // Toggle Activation
        [AjaxOnly]
        public async Task<OperationResult> ToggleActivation(int id)
        {
            return await _studentsService.ToggleActivationAsync(id);
        }

        [Authorize(Policy = Students.TogglePhoneConfirmation)]
        [HttpPost]// Toggle Phone Number Confirmation
        [AjaxOnly]
        public async Task<OperationResult> TogglePhoneConfirmation(int id)
        {
            return await _studentsService.TogglePhoneConfirmationAsync(id);
        }

        [Authorize(Policy = Students.Delete)]
        [HttpDelete] // delete Student
        [AjaxOnly]
        public async Task<OperationResult> Delete(int id)
        {
            return await _studentsService.DeleteAsync(id);
        }

        [Authorize(Policy = Subscriptions.Add)]
        [HttpGet] // Get Assign Subscription Modal
        public async Task<IActionResult> AssignSubscriptionModal(int studentId)
        {
            var student = await _studentsService.GetStudentDetailsAsync(studentId);
            if (student == null)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new OperationResult(false, Global.StudentNotFound));
            }

            return PartialView("_AssignSubscriptionModal", new AssignSubscriptionVM
            {
                StudentId = studentId,
                Courses = await _studentsService.GetAvailableCoursesForStudentAsync(studentId)
            });
        }

        [Authorize(Policy = Subscriptions.Add)]
        [HttpPost]
        [AjaxOnly] // Assign Subscription to Student
        public async Task<OperationResult> AssignSubscription(AssignSubscriptionVM input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _studentsService.AssignSubscriptionAsync((int)input.StudentId, (int)input.CourseId);
        }
        
    }
}
