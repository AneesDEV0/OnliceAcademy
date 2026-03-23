using Data.Constants;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Module;
using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.MvcServices.Courses;
using Infrastructre.Services.MvcServices.Modules;
using Infrastructre.Services.PermissionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using WebApp.Filters;
using WebApp.ViewModel;
using WebApp.ViewModel.Course;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Admin)]
    public class CourseController : BaseController
    {
        private readonly ICoursesService _coursesService;
        private readonly IModulesService _modulesService;
        private readonly IPermissionService _permissionService;

        public CourseController(ICoursesService coursesService,
            IModulesService modulesService,
            IPermissionService permissionService,
            ICompositeViewEngine viewEngine)
            : base(viewEngine)
        {
            _coursesService = coursesService;
            _modulesService = modulesService;
            _permissionService = permissionService;
        }

        [Authorize(Policy = Courses.View)]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(new IndexCourseVM
            {
                Categories = await _coursesService.GetCategoriesAsync()
            });
        }

        [Authorize(Policy = Courses.View)]
        [HttpPost] // display Courses DateTable
        [AjaxOnly]
        public async Task<IActionResult> GetAll()
        {
            var inputSearch = Request.Form["search[value]"].ToString().Trim();
            var obj = !string.IsNullOrEmpty(inputSearch)
                ? JsonConvert.DeserializeObject<CourseDto>(inputSearch) : new CourseDto();

            var result = await _coursesService.GetAllAsync(new PagedResultRequestDto<CourseDto>
            {
                SearchValue = obj,
                SortColumn = Request.Form[string.Concat("columns[", Request.Form["order[0][column]"], "][name]")],
                SortColumnDirection = Request.Form["order[0][dir]"],
                PageSize = int.Parse(Request.Form["length"]),
                Skip = int.Parse(Request.Form["start"])
            });

            HashSet<string> userPermissions = (await _permissionService.GetPermissionsByUserAsync(User)).ToHashSet();

            var data = result.Data.Select(course => new
            {
                course.Id,
                course.Name,
                course.TeacherName,
                course.Price,
                course.Category,
                course.WhatsAppLink,
                Actions = RenderPartialViewToString("_TableActionsPartial", new TableActionViewModel // This will generate the HTML
                {
                    Id = course.Id,
                    UserPermissions = userPermissions,
                    Actions = new List<TableActionItem>
                    {
                        new TableActionItem
                        {
                            Text = Global.SubscriptionsDetails,
                            CssClass = "btn-active-color-primary bg-hover-light-primary",
                            IconSvg = SvgIcons.DetailsIcon,
                            ActionClass = "btnDetails",
                            PermissionName = Subscriptions.View,
                        },
                        new TableActionItem{
                            Text = Global.Edit,
                            CssClass = "btn-active-color-warning bg-hover-light-warning",
                            IconSvg = SvgIcons.EditIcon,
                            ActionClass = "btnEdit",
                            PermissionName = Courses.Edit,
                        },
                        new TableActionItem
                        {
                            Text = Global.Delete,
                            CssClass = "btn-active-color-danger bg-hover-light-danger",
                            IconSvg = SvgIcons.DeleteIcon,
                            ActionClass = "btnDelete",
                             PermissionName = Courses.Delete,
                        }
                    }
                })
            });

            return Ok(new { recordsFiltered = result.TotalCount, result.TotalCount, data });
        }

        [Authorize(Policy = Subscriptions.View)]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var course = await _coursesService.GetCourseDetailsAsync(id);
            if (course == null)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    // حالة الطلب من (Ajax)
                    return Json(new OperationResult(false, Global.NotFound));
                }

                // حالة الطلب العادي (فتح بالرابط) => عرض توستر وتوجيه إلى Index
                TempData["ErrorMessage"] = Global.CourseNotFound;
                return RedirectToAction("Index");
            }

            return View(course);
        }

        [Authorize(Policy = Courses.Create)]
        [HttpGet] // Get Create 
        public async Task<IActionResult> Create()
        {
            return View("CreateEdit", new CreateEditCourseVM()
            {
                Course = new CreateEditCourseDto(),
                Categories = await _coursesService.GetCategoriesAsync()
            });
        }
                
        [Authorize(Policy = Courses.Create)]
        [HttpPost] // Create New
        [AjaxOnly]
        public async Task<OperationResult> Create(CreateEditCourseDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _coursesService.CreateAsync(input);
        }

        [Authorize(Policy = Courses.Edit)]
        [HttpGet] // Get Edit
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _coursesService.GetByIdOrDefaultAsync(id);

            if (course == null || course.Id == 0)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    // حالة الطلب من مودال (Ajax)
                    return Json(new OperationResult(false, Global.NotFound));
                }

                // حالة الطلب العادي (فتح بالرابط) => عرض توستر وتوجيه إلى Index
                TempData["ErrorMessage"] = Global.CourseNotFound;
                return RedirectToAction("Index");
            }

            return View("CreateEdit", new CreateEditCourseVM()
            {
                Course = course,
                Categories = await _coursesService.GetCategoriesAsync(),
                Modules = await _coursesService.GetModulesByCourseIdAsync(id)
            });
        }

        [Authorize(Policy = Courses.Edit)]
        [HttpPost] // Edit New
        [AjaxOnly]
        public async Task<OperationResult> Edit(CreateEditCourseDto input)
        {
            ModelState.Remove("CoursePhoto");
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _coursesService.EditAsync(input);
        }

        [Authorize(Policy = Courses.Delete)]
        [HttpDelete] // delete action
        [AjaxOnly]
        public async Task<OperationResult> Delete(int id)
        {
            return await _coursesService.DeleteAsync(id);
        }

        #region Module Actions

        [Authorize(Policy = Courses.Edit)]
        [HttpPost] // Display Module  DataTable
        [AjaxOnly]
        public async Task<IActionResult> GetAllModules(int courseId)
        {
            var inputSearch = Request.Form["search[value]"];
            var obj = !string.IsNullOrEmpty(inputSearch)
                ? JsonConvert.DeserializeObject<ModuleDto>(inputSearch) : new ModuleDto();
            obj.CourseId = courseId;

            var result = await _modulesService.GetAllByCourseIdAsync(new PagedResultRequestDto<ModuleDto>
            {
                SearchValue = obj,
                SortColumn = Request.Form[string.Concat("columns[", Request.Form["order[0][column]"], "][name]")],
                SortColumnDirection = Request.Form["order[0][dir]"],
                PageSize = int.Parse(Request.Form["length"]),
                Skip = int.Parse(Request.Form["start"])
            });

            HashSet<string> userPermissions = (await _permissionService.GetPermissionsByUserAsync(User)).ToHashSet();

            var data = result.Data.Select(module => new
            {
                module.Id,
                module.ModuleTitle,
                module.ModuleOrder,
                module.IsActive,
                Actions = RenderPartialViewToString("_TableActionsPartial", new TableActionViewModel // This will generate the HTML
                {
                    Id = module.Id,
                    UserPermissions = userPermissions,
                    Actions = new List<TableActionItem>
                    {
                        new TableActionItem
                        {
                            Text = Global.Edit,
                            CssClass = "btn-active-color-warning bg-hover-light-warning",
                            IconSvg = SvgIcons.EditIcon,
                            ActionClass = "btnModuleEdit",
                             PermissionName = Courses.Edit,
                        },
                        new TableActionItem {
                            Text = (bool)module.IsActive ? Global.Deactivate : Global.Activate,
                            CssClass = (bool)module.IsActive ? "btn-active-color-warning bg-hover-light-warning" : "btn-active-color-success bg-hover-light-success",
                            IconSvg = SvgIcons.ActivationIcon,
                            ActionClass = "btnToggleActivation",
                             PermissionName = Courses.Edit,
                        },
                        new TableActionItem
                        {
                            Text = Global.Delete,
                            CssClass = "btn-active-color-danger bg-hover-light-danger",
                            IconSvg = SvgIcons.DeleteIcon,
                            ActionClass = "btnModuleDelete",
                             PermissionName = Courses.Delete,
                        }
                    }
                })
            });

            return Ok(new { recordsFiltered = result.TotalCount, result.TotalCount, data });
        }

        [Authorize(Policy = Courses.Edit)]
        [HttpGet] // Get Create Module Modal
        public IActionResult CreateModuleModal(int id)
        {
            if (id <= 0)
                return Json(new OperationResult(false, Global.CourseNotSelected));

            return PartialView("_CreateEditModuleModal", new CreateEditModuleDto
            {
                CourseId = id
            });
        }

        [Authorize(Policy = Courses.Edit)]
        [HttpPost] // Create New Module
        [AjaxOnly]
        public async Task<OperationResult> CreateModule(CreateEditModuleDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _modulesService.CreateAsync(input);
        }

        [Authorize(Policy = Courses.Edit)]
        [HttpGet] // Get Edit Module Modal
        public async Task<IActionResult> EditModuleModal(int id)
        {
            var module = await _modulesService.GetByIdOrDefaultAsync(id);

            if (module == null || module.Id == 0)
                return Json(new OperationResult(false, Global.NotFound));

            return PartialView("_CreateEditModuleModal", module);
        }

        [Authorize(Policy = Courses.Edit)]
        [HttpPost] // Edit Module 
        [AjaxOnly]
        public async Task<OperationResult> EditModule(CreateEditModuleDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _modulesService.EditAsync(input);
        }

        [Authorize(Policy = Courses.Edit)]
        [HttpPost] // Toggle Activation
        [AjaxOnly]
        public async Task<OperationResult> ToggleActivationModule(int id)
        {
            return await _modulesService.ToggleActivationAsync(id);
        }

        [Authorize(Policy = Courses.Edit)]
        [HttpDelete] // delete Module action
        [AjaxOnly]
        public async Task<OperationResult> DeleteModule(int id)
        {
            return await _modulesService.DeleteAsync(id);
        }

        #endregion

    }
}
