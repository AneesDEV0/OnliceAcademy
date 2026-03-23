using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebApp.Extensions
{
    public static class ModelStateExtensions
    {
        public static List<string> ToErrorMessage(this ModelStateDictionary modelState)
        {
            return modelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e => $"{e.ErrorMessage}"))
                .ToList();
        }
    }
}
