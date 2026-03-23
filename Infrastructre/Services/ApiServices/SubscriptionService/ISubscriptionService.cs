using Infrastructre.Dtos.Subscriptions;
using Infrastructre.Shared;
using Microsoft.AspNetCore.Http;

namespace Infrastructre.Services.ApiServices.SubscriptionService
{
    public interface ISubscriptionService
    {
        public Task<Result<string>> PayWithCardAsync(string userId, int courseId);

        public Task<Result<bool>> ConfirmSuccessfulCardPaymentAsync(string userId, int courseId, string lahzaReference);

        public Task<Result<string>> PayWithUploadPaymentProofAsync(string userId, int courseId, IFormFile file);

        public Task<Result<bool>> CheckHasAccessToThisCourse(string userId, int courseId);

        //public Task<Result<List<LightSubscriptionDto>>> GetStudentSubscriptionsAsync(string userId, string? searchKeyword);
        public Task<Result<object>> GetStudentSubscriptionsAsync(string userId, string? searchKeyword);
        public Task<Result<bool>> MarkContentAsCompletedAsync(string userId, int contentId);
    }
}
