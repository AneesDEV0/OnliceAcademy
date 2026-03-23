using Data.Constants;
using Infrastructre.Dtos.Subscriptions;
using Infrastructre.Extensions;
using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.MvcServices.Subscriptions;
using Infrastructre.Services.PermissionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using WebApp.Filters;
using WebApp.ViewModel.Subscription;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = RoleNames.Admin)]
    public class SubscriptionController : BaseController
    {
        private readonly ISubscriptionsService _subscriptionsService;
        private readonly IPermissionService _permissionService;

        public SubscriptionController(
            ICompositeViewEngine viewEngine,
            ISubscriptionsService subscriptionsService,
            IPermissionService permissionService) : base(viewEngine)
        {
            _subscriptionsService = subscriptionsService;
            _permissionService = permissionService;
        }

        [Authorize(Policy = Subscriptions.View)]
        [HttpGet]
        public async Task<IActionResult> Index(string status)
        {
            return View(new IndexSubscriptionVM
            {
                Courses = await _subscriptionsService.GetCoursesAsync(),
                Status = status
            });
        }


        [Authorize(Policy = Subscriptions.View)]
        [HttpPost] // display Subscription DateTable
        [AjaxOnly]
        public async Task<IActionResult> GetAll()
        {
            var inputSearch = Request.Form["search[value]"].ToString().Trim();
            var obj = !string.IsNullOrEmpty(inputSearch)
                ? JsonConvert.DeserializeObject<SubscriptionDto>(inputSearch) : new SubscriptionDto();

            var result = await _subscriptionsService.GetAllAsync(new PagedResultRequestDto<SubscriptionDto>
            {
                SearchValue = obj,
                SortColumn = Request.Form[string.Concat("columns[", Request.Form["order[0][column]"], "][name]")],
                SortColumnDirection = Request.Form["order[0][dir]"],
                PageSize = int.Parse(Request.Form["length"]),
                Skip = int.Parse(Request.Form["start"])
            });

            HashSet<string> userPermissions = (await _permissionService.GetPermissionsByUserAsync(User)).ToHashSet();

            var data = result.Data.Select(subscription =>
            {
                var actionModel = new SubscriptionActionVM
                {
                    Subscription = subscription,
                    UserPermissions = userPermissions
                };

                return new
                {
                    subscription.Id,
                    subscription.StudentProfileId,
                    subscription.StudentProfile.FullName,
                    subscription.StudentProfile.PhoneNumber,
                    subscription.CourseId,
                    subscription.Course.Name,
                    subscription.Course.TeacherName,
                    subscription.Course.Category,
                    ActivateSubscriptionDate = subscription.ActivateSubscriptionDate?.ToPalestineTime(),
                    ExpiryDate = subscription.ExpiryDate?.ToPalestineTime(),
                    subscription.SubscriptionStatus,
                    MainPaymentMethod = subscription.MainPaymentMethod?.ToString(),
                    MainPaymentStatus = subscription.MainPaymentStatus?.ToString(),
                    Actions = RenderPartialViewToString("_SubscriptionActionsPartial", actionModel)
                };
            });

            return Ok(new { recordsFiltered = result.TotalCount, result.TotalCount, data });
        }

        [Authorize(Policy = Subscriptions.View)]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var Subscription = await _subscriptionsService.GetDetailsAsync(id);
            if (Subscription == null)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    // حالة الطلب من (Ajax)
                    return Json(new OperationResult(false, Global.NotFound));
                }

                // حالة الطلب العادي (فتح بالرابط) => عرض توستر وتوجيه إلى Index
                TempData["ErrorMessage"] = Global.SubscriptionNotFound;
                return RedirectToAction("Index");
            }

            return View(Subscription);
        }

        [Authorize(Policy = Subscriptions.ConfirmOrRejectTransferProof)]
        [HttpGet] // view payment proof modal to display payment details
        public async Task<IActionResult> GetPayment(int id)
        {
            var payment = await _subscriptionsService.GetPaymentByIdAsync(id);

            if (payment == null || payment.Id == 0)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new OperationResult(false, Global.NotFound));

                TempData["ErrorMessage"] = Global.NotFound;
                return RedirectToAction("Index");
            }

            return PartialView("_ViewPaymentProofModal", payment);
        }

        [Authorize(Policy = Subscriptions.ConfirmOrRejectTransferProof)]
        [HttpPost] // Confirm the payment
        [AjaxOnly]
        public async Task<OperationResult> ConfirmPayment(int id)
        {
            return await _subscriptionsService.ConfirmPaymentAsync(id);
        }

        [Authorize(Policy = Subscriptions.ConfirmOrRejectTransferProof)]
        [HttpPost] // Reject the payment
        [AjaxOnly]
        public async Task<OperationResult> RejectPayment(int id)
        {
            return await _subscriptionsService.RejectPaymentAsync(id);
        }

        [Authorize(Policy = Subscriptions.Activate)]
        [HttpPost] // Activate the Subscription
        [AjaxOnly]
        public async Task<OperationResult> Activate(int id)
        {
            return await _subscriptionsService.ActivateSubscription(id);
        }

        [Authorize(Policy = Subscriptions.Cancel)]
        [HttpPost] // Cancel the Subscription 
        [AjaxOnly]
        public async Task<OperationResult> Cancel(int id)
        {
            return await _subscriptionsService.CancelSubscription(id);
        }

    }
}
