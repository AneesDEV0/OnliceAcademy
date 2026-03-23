using Data.Constants;
using Infrastructre.Dtos.Banners;
using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.MvcServices.Banners;
using Infrastructre.Services.PermissionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using WebApp.ViewModel;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = RoleNames.Admin)]
    public class BannerController : BaseController
    {
        private readonly IBannersService _bannersService;
        private readonly IPermissionService _permissionService;

        public BannerController(
            IBannersService bannersService,
            IPermissionService permissionService,
            ICompositeViewEngine viewEngine)
            : base(viewEngine)
        {
            _bannersService = bannersService;
            _permissionService = permissionService;
        }

        [Authorize(Policy = Banners.View)]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = Banners.View)]
        [HttpPost] // display Banners DateTable
        public async Task<IActionResult> GetAll()
        {
            var inputSearch = Request.Form["search[value]"].ToString().Trim();
            var obj = !string.IsNullOrEmpty(inputSearch)
                ? JsonConvert.DeserializeObject<BannerDto>(inputSearch) : new BannerDto();

            var result = await _bannersService.GetAllAsync(new PagedResultRequestDto<BannerDto>
            {
                SearchValue = obj,
                SortColumn = Request.Form[string.Concat("columns[", Request.Form["order[0][column]"], "][name]")],
                SortColumnDirection = Request.Form["order[0][dir]"],
                PageSize = int.Parse(Request.Form["length"]),
                Skip = int.Parse(Request.Form["start"])
            });

            HashSet<string> userPermissions = (await _permissionService.GetPermissionsByUserAsync(User)).ToHashSet();

            var data = result.Data.Select(banner => new {
                banner.Id,
                banner.Title,
                banner.Description,
                banner.OptionalLink,
                banner.IsActive,
                Actions = RenderPartialViewToString("_TableActionsPartial", new TableActionViewModel
                {
                    Id = banner.Id,
                    UserPermissions = userPermissions,
                    Actions = new List<TableActionItem>
                    {
                        new TableActionItem
                        {
                            Text = Global.Edit,
                            CssClass = "btn-active-color-warning bg-hover-light-warning",
                            IconSvg = SvgIcons.EditIcon,
                            ActionClass = "btnEdit",
                            PermissionName = Banners.Edit,
                        },
                        new TableActionItem {
                            Text = (bool)banner.IsActive ? Global.Deactivate : Global.Activate,
                            CssClass = (bool)banner.IsActive ? "btn-active-color-warning bg-hover-light-warning" : "btn-active-color-success bg-hover-light-success",
                            IconSvg = SvgIcons.ActivationIcon,
                            ActionClass = "btnToggleActivation",
                            PermissionName = Banners.Edit,
                        },
                        new TableActionItem
                        {
                            Text = Global.Delete,
                            CssClass = "btn-active-color-danger bg-hover-light-danger",
                            IconSvg = SvgIcons.DeleteIcon,
                            ActionClass = "btnDelete",
                            PermissionName = Banners.Delete,
                        }
                    }
                })
            });

            return Ok(new { recordsFiltered = result.TotalCount, result.TotalCount, data });
        }

        [Authorize(Policy = Banners.Create)]
        [HttpGet] // Get Create Modal
        public async Task<IActionResult> CreateModal()
        {
            return PartialView("_CreateEditModal", new CreateEditBannerDto());
        }

        [Authorize(Policy = Banners.Create)]
        [HttpPost] // Create New
        public async Task<OperationResult> Create(CreateEditBannerDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _bannersService.CreateAsync(input);
        }

        [Authorize(Policy = Banners.Edit)]
        [HttpGet] // Get Edit Modal
        public async Task<IActionResult> EditModal(int id)
        {
            var banner = await _bannersService.GetByIdOrDefaultAsync(id);

            if (banner == null || banner.Id == 0)
                return Json(new OperationResult(false, Global.NotFound));

            return PartialView("_CreateEditModal", banner);
        }

        [Authorize(Policy = Banners.Edit)]
        [HttpPost] // Edit New
        public async Task<OperationResult> Edit(CreateEditBannerDto input)
        {
            ModelState.Remove("BannerImage");
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _bannersService.EditAsync(input);
        }

        [Authorize(Policy = Banners.Edit)]
        [HttpPost] // Toggle Activation
        public async Task<OperationResult> ToggleActivation(int id)
        {
            return await _bannersService.ToggleActivationAsync(id);
        }

        [Authorize(Policy = Banners.Delete)]
        [HttpDelete] // delete action
        public async Task<OperationResult> Delete(int id)
        {
            return await _bannersService.DeleteAsync(id);
        } 
    }
}
