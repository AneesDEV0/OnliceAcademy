using Data.Constants;
using Infrastructre.Dtos.Categories;
using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.MvcServices.Categories;
using Infrastructre.Services.PermissionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using System.Data;
using WebApp.Filters;
using WebApp.ViewModel;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = RoleNames.Admin)]
    public class CategoryController : BaseController
    {
        private readonly ICategoriesService _categoriesService;
        private readonly IPermissionService _permissionService;

        public CategoryController(
            ICategoriesService categoriesService,
            IPermissionService permissionService,
            ICompositeViewEngine viewEngine)
            : base(viewEngine)
        {
            _categoriesService = categoriesService;
            _permissionService = permissionService;
        }

        [Authorize(Policy = Categories.View)]
        [HttpGet] // Get Category Index View
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = Categories.View)]
        [HttpPost] // display Categories DateTable
        [AjaxOnly]
        public async Task<IActionResult> GetAll()
        {
            var inputSearch = Request.Form["search[value]"].ToString().Trim();
            var obj = !string.IsNullOrEmpty(inputSearch)
                ? JsonConvert.DeserializeObject<CategoryDto>(inputSearch) : new CategoryDto();

            var result = await _categoriesService.GetAllAsync(new PagedResultRequestDto<CategoryDto>
            {
                SearchValue = obj,
                SortColumn = Request.Form[string.Concat("columns[", Request.Form["order[0][column]"], "][name]")],
                SortColumnDirection = Request.Form["order[0][dir]"],
                PageSize = int.Parse(Request.Form["length"]),
                Skip = int.Parse(Request.Form["start"])
            });

            HashSet<string> userPermissions = (await _permissionService.GetPermissionsByUserAsync(User)).ToHashSet();

            var data = result.Data.Select(stage => new
            {
                stage.Id,
                stage.Name,
                stage.Order,
                stage.IsActive,
                Actions = RenderPartialViewToString("_TableActionsPartial", new TableActionViewModel
                {
                    Id = stage.Id,
                    UserPermissions = userPermissions,
                    Actions = new List<TableActionItem>
                    {
                        new TableActionItem
                        {
                            Text = Global.Edit,
                            CssClass = "btn-active-color-warning bg-hover-light-warning",
                            IconSvg = SvgIcons.EditIcon,
                            ActionClass = "btnEdit",
                            PermissionName = Categories.Edit,
                        },
                        new TableActionItem {
                            Text = (bool)stage.IsActive ? Global.Deactivate : Global.Activate,
                            CssClass = (bool)stage.IsActive ? "btn-active-color-warning bg-hover-light-warning" : "btn-active-color-success bg-hover-light-success",
                            IconSvg = SvgIcons.ActivationIcon,
                            ActionClass = "btnToggleActivation",
                            PermissionName = Categories.Edit,
                        },
                        new TableActionItem
                        {
                            Text = Global.Delete,
                            CssClass = "btn-active-color-danger bg-hover-light-danger",
                            IconSvg = SvgIcons.DeleteIcon,
                            ActionClass = "btnDelete",
                            PermissionName = Categories.Delete,
                        }
                    }
                })
            });

            return Ok(new { recordsFiltered = result.TotalCount, result.TotalCount, data });
        }

        [Authorize(Policy = Categories.Create)]
        [HttpGet] // Get Create Modal
        public IActionResult CreateModal()
        {
            return PartialView("_CreateEditModal", new CreateEditCategoryDto());
        }

        [Authorize(Policy = Categories.Create)]
        [HttpPost] // Create New
        [AjaxOnly]
        public async Task<OperationResult> Create(CreateEditCategoryDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _categoriesService.CreateAsync(input);
        }

        [Authorize(Policy = Categories.Edit)]
        [HttpGet] // Get Edit Modal
        public async Task<IActionResult> EditModal(int id)
        {
            var stage = await _categoriesService.GetByIdOrDefaultAsync(id);

            if (stage == null || stage.Id == 0)
                return Json(new OperationResult(false, Global.NotFound));

            return PartialView("_CreateEditModal", stage);
        }

        [Authorize(Policy = Categories.Edit)]
        [HttpPost] // Edit New
        [AjaxOnly]
        public async Task<OperationResult> Edit(CreateEditCategoryDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _categoriesService.EditAsync(input);
        }

        [Authorize(Policy = Categories.Edit)]
        [HttpPost] // Toggle Activation
        [AjaxOnly]
        public async Task<OperationResult> ToggleActivation(int id)
        {
            return await _categoriesService.ToggleActivationAsync(id);
        }

        [Authorize(Policy = Categories.Delete)]
        [HttpDelete] // delete action
        [AjaxOnly]
        public async Task<OperationResult> Delete(int id)
        {
            return await _categoriesService.DeleteAsync(id);
        }

    }
}
