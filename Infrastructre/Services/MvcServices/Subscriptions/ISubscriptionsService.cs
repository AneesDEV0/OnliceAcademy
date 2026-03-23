using Infrastructre.Dtos.Payments;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Subscriptions;

namespace Infrastructre.Services.MvcServices.Subscriptions
{
    public interface ISubscriptionsService
    {
        Task<PagedResultDto<List<SubscriptionDto>>> GetAllAsync(PagedResultRequestDto<SubscriptionDto> input);
        Task<List<CourseNameDto>> GetCoursesAsync();
        Task<SubscriptionDto?> GetDetailsAsync(int id);
        Task<PaymentDto> GetPaymentBySubscriptionIdAsync(int id);
        Task<PaymentDto?> GetPaymentByIdAsync(int paymentId);
        Task<OperationResult> ConfirmPaymentAsync(int id);
        Task<OperationResult> RejectPaymentAsync(int id);
        Task<OperationResult> ActivateSubscription(int id);
        Task<OperationResult> CancelSubscription(int id);
        Task ExpireEndedSubscriptionsAsync();
    }
}
