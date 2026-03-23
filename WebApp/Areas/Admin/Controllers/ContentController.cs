using Data.Enums;
using Data.Models;
using Infrastructre.Dtos.Content;
using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.MvcServices.Contents;
using Infrastructre.Services.PermissionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using WebApp.BackgroundServices;
using WebApp.Filters;
using WebApp.ViewModel;
using WebApp.ViewModel.Content;
using WebApp.ViewModel.Course;
using WebApp.ViewModel.Subscription;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class ContentController : BaseController
    {
        private readonly IContentsService _contentsService;
        private readonly IPermissionService _permissionService;
        private readonly IOAuthRefreshTokenStatusService _refreshTokenStatusService;

        public ContentController(
            IContentsService contentsService,
            IPermissionService permissionService,
            IOAuthRefreshTokenStatusService refreshTokenStatusService,
            ICompositeViewEngine viewEngine)
            : base(viewEngine)
        {
            _contentsService = contentsService;
            _permissionService = permissionService;
            _refreshTokenStatusService = refreshTokenStatusService;
        }

        [Authorize(Policy = Contents.View)]
        [HttpGet]
        
        public async Task<IActionResult> Index()
        {
            return View(new IndexConstantVM
            {
                Courses = await _contentsService.GetCoursesAsync(null),
                Modules = await _contentsService.GetModulesAsync()
            });
        }

        [Authorize(Policy = Contents.View)]
        [HttpPost] // display Contents DateTable
        [AjaxOnly]
        public async Task<IActionResult> GetAll()
        {
            var inputSearch = Request.Form["search[value]"].ToString().Trim();
            var obj = !string.IsNullOrEmpty(inputSearch)
                ? JsonConvert.DeserializeObject<ContentDto>(inputSearch) : new ContentDto();

            var result = await _contentsService.GetAllAsync(new PagedResultRequestDto<ContentDto>
            {
                SearchValue = obj,
                SortColumn = Request.Form[string.Concat("columns[", Request.Form["order[0][column]"], "][name]")],
                SortColumnDirection = Request.Form["order[0][dir]"],
                PageSize = int.Parse(Request.Form["length"]),
                Skip = int.Parse(Request.Form["start"])
            });

            HashSet<string> userPermissions = (await _permissionService.GetPermissionsByUserAsync(User)).ToHashSet();

            var data = result.Data.Select(content => new
            {
                content.Id,
                ModuleId = content.ModuleId, // احتفظ بـ ModuleId إذا كنت تحتاجه
                Title = content.Title,
                ContentType = content.ContentType,
                ContentUrl = content.ContentUrl,
                FilePath = content.FilePath,
                course = new { name = content.Module?.Course?.Name }, // جلب اسم المادة
                module = new { title = content.Module?.ModuleTitle },       // جلب عنوان الوحدة
                IsFree = content.IsFree,
                Actions = RenderPartialViewToString("_TableActionsPartial", new TableActionViewModel // This will generate the HTML
                {
                    Id = content.Id,
                    UserPermissions = userPermissions,
                    Actions = new List<TableActionItem>
                    {
                        new TableActionItem
                        {
                            Text = Global.Edit,
                            CssClass = "btn-active-color-warning bg-hover-light-warning",
                            IconSvg = SvgIcons.EditIcon,
                            ActionClass = "btnEdit",
                            PermissionName = Contents.Edit,
                        },
                        new TableActionItem
                        {
                            Text = Global.Delete,
                            CssClass = "btn-active-color-danger bg-hover-light-danger",
                            IconSvg = SvgIcons.DeleteIcon,
                            ActionClass = "btnDelete",
                            PermissionName = Contents.Delete,
                        }
                    }

                })
            });

            return Ok(new { recordsFiltered = result.TotalCount, result.TotalCount, data });
        }

        [Authorize(Policy = Contents.View)]
        [HttpGet]
        public async Task<IActionResult> GetModulesByCourse(int courseId)
        {
            var modules = await _contentsService.GetModulesByCourseIdAsync(courseId);
            return Json(modules);
        }

        [Authorize(Policy = Contents.View)]
        [HttpGet]
        public async Task<IActionResult> GetCoursesByCategory(int? categoryId)
        {
            var courses = await _contentsService.GetCoursesAsync(categoryId);
            return Json(courses);
        }
        
        [Authorize(Policy = Contents.Create)]
        [HttpGet] // Get Create Modal
        public async Task<IActionResult> CreateModal(int? courseId = null)
        {
            bool isCourseContext = courseId != null;

            bool isYouTubeUploadServiceOk = false;

            bool isRefreshTokenStored = await _refreshTokenStatusService.CheckStoredRefreshTokenAsync();

            if (isRefreshTokenStored)
            {
                isYouTubeUploadServiceOk = _refreshTokenStatusService.IsRefreshTokenValid;
            }

            var viewModel = new CreateEditContentVM
            {
                Content = new CreateEditContentDto
                {
                    CourseId = courseId
                },
                Categories = !isCourseContext ? await _contentsService.GetCategoriesAsync() : null,
                Modules = isCourseContext && courseId.HasValue
                    ? await _contentsService.GetModulesByCourseIdAsync(courseId.Value)
                    : null,
                IsCourseContext = isCourseContext,
                IsYouTubeUploadServiceOk = isYouTubeUploadServiceOk,
            };

            return PartialView("_CreateEditModal", viewModel);
        }

        [Authorize(Policy = Contents.Create)]
        [HttpPost] // Create New
        [AjaxOnly]
        public async Task<OperationResult> Create(CreateEditContentDto input)
        {
            if (input.ContentType is ContentType.Lecture &&
                string.IsNullOrWhiteSpace(input.ContentUrl))
            {
                ModelState.AddModelError("Link", string.Format(Global.Required, Global.Link));
            }

            if (input.ContentType is ContentType.Exam &&
                string.IsNullOrWhiteSpace(input.ContentUrl) && string.IsNullOrWhiteSpace(input.FilePath))
            {
                ModelState.AddModelError("Link", string.Format(Global.Required, Global.Link));
            }

            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _contentsService.CreateAsync(input);
        }

        [Authorize(Policy = Contents.Edit)]
        [HttpGet]
        public async Task<IActionResult> EditModal(int id, bool isCourseContext = false)
        {
            var content = await _contentsService.GetByIdOrDefaultAsync(id);

            if (content == null || content.Id == 0)
                return Json(new OperationResult(false, Global.NotFound));

            bool isYouTubeUploadServiceOk = false;

            bool isRefreshTokenStored = await _refreshTokenStatusService.CheckStoredRefreshTokenAsync();

            if (isRefreshTokenStored)
            {
                isYouTubeUploadServiceOk = _refreshTokenStatusService.IsRefreshTokenValid;
            }

            var viewModel = new CreateEditContentVM
            {
                Content = content,
                Categories = !isCourseContext ? await _contentsService.GetCategoriesAsync() : null,
                Modules = isCourseContext && content.CourseId.HasValue
                    ? await _contentsService.GetModulesByCourseIdAsync(content.CourseId.Value)
                    : null,
                IsCourseContext = isCourseContext,
                IsYouTubeUploadServiceOk = isYouTubeUploadServiceOk,
            };

            return PartialView("_CreateEditModal", viewModel);
        }


        [Authorize(Policy = Contents.Edit)]
        [HttpPost] // Edit New
        [AjaxOnly]
        public async Task<OperationResult> Edit(CreateEditContentDto input)
        {
            if (input.ContentType is ContentType.Lecture && 
                string.IsNullOrWhiteSpace(input.ContentUrl))
            {
                ModelState.AddModelError("Link", string.Format(Global.Required, Global.Link));
            }

            if (input.ContentType is ContentType.Exam &&
                string.IsNullOrWhiteSpace(input.ContentUrl) && string.IsNullOrWhiteSpace(input.FilePath))
            {
                ModelState.AddModelError("Link", string.Format(Global.Required, Global.Link));
            }

            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _contentsService.EditAsync(input);
        }

        [Authorize(Policy = Contents.Delete)]
        [HttpDelete] // delete action
        [AjaxOnly]
        public async Task<OperationResult> Delete(int id)
        {
            return await _contentsService.DeleteAsync(id);
        }
    }
}
