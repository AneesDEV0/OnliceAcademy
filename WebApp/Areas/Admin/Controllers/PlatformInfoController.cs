using Data.Constants;
using Infrastructre.Dtos.PlatformInfo;
using Infrastructre.MvcResources;
using Infrastructre.Services.MvcServices;
using Infrastructre.Services.MvcServices.PlatformInfoService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Text.RegularExpressions;
using WebApp.Enums;
using WebApp.Filters;
using WebApp.ViewModel.PlatformInfo;
using static Data.Constants.PermissionNames;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = RoleNames.Admin)]
    public class PlatformInfoController : BaseController
    {
        private readonly IPlatformInfoService _platformInfoService;

        public PlatformInfoController(
            IPlatformInfoService platformInfoService,
            ICompositeViewEngine viewEngine)
            : base(viewEngine)
        {
            _platformInfoService = platformInfoService;
        }

        [Authorize(Policy = AcademyInformation.View)]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var platformInfo = await _platformInfoService.GetPlatformInfoAsync();

            return View(platformInfo);
        }

        [Authorize(Policy = AcademyInformation.Edit)]
        [HttpGet]
        public async Task<IActionResult> ShowUpdateInfoModal(PlatformInfoSection section)
        {
            var platformInfo = await _platformInfoService.GetPlatformInfoAsync();
            var model = new PlatformInfoVM
            {
                Section = section,
                Content = GetSectionContent(new PlatformInfoVM { Section = section }, platformInfo)
            };

            return PartialView("_UpdateInfoModal", model);
        }

        [Authorize(Policy = AcademyInformation.Edit)]
        [HttpPost]
        [AjaxOnly]
        public async Task<OperationResult> Edit(PlatformInfoVM model)
        {
            if (string.IsNullOrWhiteSpace(model.Content))
            {
                ModelState.AddModelError("Content", Global.EmptyInput);
                return new OperationResult(false, GetModelErrors());
            }

            return await UpdateSectionAsync(model);
        }

        [Authorize(Policy = AcademyInformation.Edit)]
        [HttpPost]
        [AjaxOnly]
        public async Task<OperationResult> EditWhatsAppSupport(string? WhatsAppSupport)
        {
            if (string.IsNullOrWhiteSpace(WhatsAppSupport))
            {
                ModelState.AddModelError("WhatsAppSupport", Global.EmptyInput);
            }
            else if (!Regex.IsMatch(WhatsAppSupport.Trim(), @"^\d{9,15}$"))
            {
                ModelState.AddModelError("WhatsAppSupport", Global.InvalidPhoneNumberFormat);
            }

            if (!ModelState.IsValid)
            {
                return new OperationResult(false, GetModelErrors());
            }

            return await _platformInfoService.UpdateWhatsAppSupportAsync(WhatsAppSupport);
        }

        [Authorize(Policy = AcademyInformation.Edit)]
        [HttpPost]
        [AjaxOnly]
        public async Task<OperationResult> EditFacebookLink(string? FacebookLink)
        {
            return await _platformInfoService.UpdateFacebookLinkAsync(FacebookLink ?? "");
        }

        [Authorize(Policy = AcademyInformation.Edit)]
        [HttpPost]
        [AjaxOnly]
        public async Task<OperationResult> EditInstagramLink(string? InstagramLink)
        {
            return await _platformInfoService.UpdateInstagramLinkAsync(InstagramLink ?? "");
        }

        [Authorize(Policy = AcademyInformation.Edit)]
        [HttpPost]
        [AjaxOnly]
        public async Task<OperationResult> EditTelegramLink(string? TelegramLink)
        {
            return await _platformInfoService.UpdateTelegramLinkAsync(TelegramLink ?? "");
        }

        [Authorize(Policy = AcademyInformation.Edit)]
        [HttpPost]
        [AjaxOnly]
        public async Task<OperationResult> EditYouTubeChannelLink(string? YouTubeChannelLink)
        {
            return await _platformInfoService.UpdateYouTubeChannelLinkAsync(YouTubeChannelLink ?? "");
        }

        private string GetSectionContent(PlatformInfoVM model, PlatformInfoDto platformInfo)
        {
            return model.Section switch
            {
                PlatformInfoSection.TermsAndConditions => platformInfo.TermsAndConditions,
                PlatformInfoSection.AboutUs => platformInfo.AboutUs,
                PlatformInfoSection.ContactUs => platformInfo.ContactUs,
                _ => string.Empty
            };
        }

        private async Task<OperationResult> UpdateSectionAsync(PlatformInfoVM model)
        {
            return model.Section switch
            {
                PlatformInfoSection.TermsAndConditions => await _platformInfoService.UpdateTermsAndConditionsAsync(model.Content),
                PlatformInfoSection.AboutUs => await _platformInfoService.UpdateAboutUsAsync(model.Content),
                PlatformInfoSection.ContactUs => await _platformInfoService.UpdateContactUsAsync(model.Content),
                _ => new OperationResult(false, "Unknown section")
            };
        }
    }
}
