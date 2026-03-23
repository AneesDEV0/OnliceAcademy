using Data.Constants;
using Infrastructre.Dtos.BankAccountInfo;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.MvcServices.BankAccountInfoService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Filters;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = RoleNames.Admin)]
    public class BankAccountInfoController : Controller
    {
        private readonly IBankAccountInfoService _bankAccountInfoService;

        public BankAccountInfoController(IBankAccountInfoService bankAccountInfoService)
        {
            _bankAccountInfoService = bankAccountInfoService;
        }

        [Authorize(Policy = BankAccountInfo.View)]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var bankAccountInfo = await _bankAccountInfoService.GetBankAccountInfoAsync();

            return View(bankAccountInfo);
        }

        [Authorize(Policy = BankAccountInfo.Edit)]
        [HttpGet] // Get Edit Modal
        public async Task<IActionResult> UpdateModal()
        {
            var bankAccountInfo = await _bankAccountInfoService.GetBankAccountInfoAsync();

            var updateDto = new UpdateBankAccountInfoDto
            {
                BankName = bankAccountInfo.BankName,
                AccountNumber = bankAccountInfo.AccountNumber,
                AccountHolderName = bankAccountInfo.AccountHolderName,
                AccountPhoneNumber = bankAccountInfo.AccountPhoneNumber,
                IBAN = bankAccountInfo.IBAN,
            };

            return PartialView("_UpdateModal", updateDto);
        }

        [Authorize(Policy = BankAccountInfo.Edit)]
        [HttpPost]
        [AjaxOnly]
        public async Task<OperationResult> Update(UpdateBankAccountInfoDto input)
        {
            if (!ModelState.IsValid)
                return new OperationResult(false, GetModelErrors());

            return await _bankAccountInfoService.UpdateAsync(input);
        }

        protected string GetModelErrors()
        {
            return string.Join("<br>", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage));
        }
    }
}
