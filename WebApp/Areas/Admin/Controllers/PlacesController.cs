using Data.Enums;
using Infrastructre.Dtos.Place;
using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.MvcServices.Places;
using Infrastructre.Services.PermissionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using WebApp.ViewModel;
using WebApp.ViewModel.Places;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class PlacesController : BaseController
    {
        private readonly IPlacesService _placesService;
        private readonly IPermissionService _permissionService;

        public PlacesController(
            IPlacesService placesService,
            IPermissionService permissionService,
            ICompositeViewEngine viewEngine)
            : base(viewEngine)
        {
            _placesService = placesService;
            _permissionService = permissionService;
        }

        [Authorize(Policy = Places.View)]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(new IndexPlacesVM 
            {
                Countries = await _placesService.GetCountriesAsync()
            });
        }

        [Authorize(Policy = Places.View)]
        [HttpPost]
        public async Task<IActionResult> GetAll()
        {
            var inputSearch = Request.Form["search[value]"].ToString().Trim();
            var obj = !string.IsNullOrEmpty(inputSearch)
                ? JsonConvert.DeserializeObject<PlaceDto>(inputSearch) : new PlaceDto();

            var result = await _placesService.GetAllAsync(new PagedResultRequestDto<PlaceDto>
            {
                SearchValue = obj,
                SortColumn = Request.Form[$"columns[{Request.Form["order[0][column]"]}][name]"],
                SortColumnDirection = Request.Form["order[0][dir]"],
                PageSize = int.Parse(Request.Form["length"]),
                Skip = int.Parse(Request.Form["start"])
            });

            var userPermissions = (await _permissionService.GetPermissionsByUserAsync(User)).ToHashSet();

            var data = result.Data.Select(place => new
            {
                place.Id,
                place.Name,
                place.Type,
                CountryName = place.Type == PlaceType.City ? place.CountryName : null,
                Actions = RenderPartialViewToString("_TableActionsPartial", new TableActionViewModel
                {
                    Id = place.Id,
                    UserPermissions = userPermissions,
                    Actions = new List<TableActionItem>
                {
                    new TableActionItem
                    {
                        Text = Global.Edit,
                        CssClass = "btn-active-color-warning bg-hover-light-warning",
                        IconSvg = SvgIcons.EditIcon,
                        ActionClass = "btnEdit",
                        PermissionName = Places.Edit,
                        ExtraAttributes = $"place-type=\"{(int)place.Type}\""
                    },
                    new TableActionItem
                    {
                        Text = Global.Delete,
                        CssClass = "btn-active-color-danger bg-hover-light-danger",
                        IconSvg = SvgIcons.DeleteIcon,
                        ActionClass = "btnDelete",
                        PermissionName = Places.Delete,
                        ExtraAttributes = $"place-type=\"{(int)place.Type}\""
                    }
                }
                })
            });

            return Ok(new { result.TotalCount, recordsFiltered = result.TotalCount, data });
        }

        [Authorize(Policy = Places.Create)]
        [HttpGet]
        public async Task<IActionResult> CreateModal()
        {
            return PartialView("_CreateEditModal", new CreateEditPlaceVM
            {
                Place = new CreateEditPlaceDto(),
                Countries = await _placesService.GetCountriesAsync()
            });
        }

        [Authorize(Policy = Places.Create)]
        [HttpPost]
        public async Task<OperationResult> Create(CreateEditPlaceDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _placesService.CreateAsync(input);
        }

        [Authorize(Policy = Places.Edit)]
        [HttpGet]
        public async Task<IActionResult> EditModal(int id, PlaceType type)
        {
            var place = await _placesService.GetByIdOrDefaultAsync(id, type);
            if (place == null)
                return Json(new OperationResult(false, Global.NotFound));

            return PartialView("_CreateEditModal", new CreateEditPlaceVM
            {
                Place = place,
                Countries = await _placesService.GetCountriesAsync()
            });
        }

        [Authorize(Policy = Places.Edit)]
        [HttpPost]
        public async Task<OperationResult> Edit(CreateEditPlaceDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _placesService.EditAsync(input);
        }

        [Authorize(Policy = Places.Delete)]
        [HttpDelete]
        public async Task<OperationResult> Delete(int id, PlaceType type)
        {
            return await _placesService.DeleteAsync(id, type);
        }
    }
}
