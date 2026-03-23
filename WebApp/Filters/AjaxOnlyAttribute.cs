using Infrastructre.MvcResources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApp.Filters
{
    public class AjaxOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var isAjax = context.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!isAjax)
            {
                var referer = context.HttpContext.Request.Headers["Referer"].ToString();

                // إذا كان الهيدر فارغًا، نعيد المستخدم للصفحة الرئيسية
                if (string.IsNullOrEmpty(referer))
                {
                    referer = "/";
                }

                var controller = context.Controller as Controller;
                if (controller != null)
                {
                    controller.TempData["ErrorMessage"] = Global.RequestFailedCheckConnection;
                }

                context.Result = new RedirectResult(referer);

            }
        }
    }
}
