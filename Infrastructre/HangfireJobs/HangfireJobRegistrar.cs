using Hangfire;
using Infrastructre.Services.MvcServices.Subscriptions;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.HangfireJobs
{
    public static class HangfireJobRegistrar
    {
        public static void RegisterJobs(IServiceProvider services)
        {
            var manager = services.GetRequiredService<IRecurringJobManager>();
            manager.AddOrUpdate<ISubscriptionsService>(
                "Expire-Ended-Subscriptions",
                x => x.ExpireEndedSubscriptionsAsync(),
                Cron.Daily(0, 0) // Every day at midnight
            );
        }
    }
}
