using Infrastructre.Dtos.Subscriptions;

namespace WebApp.ViewModel.Subscription
{
    public class SubscriptionActionVM
    {
        public SubscriptionDto Subscription { get; set; } = default!;
        public HashSet<string> UserPermissions { get; set; } = new();
    }
}
