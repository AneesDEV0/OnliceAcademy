using Data.Enums;
using Data.Models;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Subscriptions;
using System.Linq.Expressions;

namespace Infrastructre.Projections
{
    public static class SubscriptionProjections
    {
        public static Expression<Func<Subscription, LightSubscriptionDto>> LightSubscriptionProjection(int? studentProfileId) => subscription => new LightSubscriptionDto
        {
            Id = subscription.Id,
            StudentProfileId = subscription.StudentProfileId,
            ActivateSubscriptionDate = subscription.ActivateSubscriptionDate,
            ExpiryDate = subscription.ExpiryDate,
            SubscriptionStatus = subscription.SubscriptionStatus,
            DateCreated = subscription.DateCreated,
           
            Course = new LightCourseDto
            {
                Id = subscription.Course.Id,
                Name = subscription.Course.Name,
                Description = subscription.Course.Description,
                CoursePhotoPath = subscription.Course.CoursePhotoPath,
                TeacherName = subscription.Course.TeacherProfile.ApplicationUser.FullName,
                TeacherPhotoPath = subscription.Course.TeacherProfile.PhotoPath,
                Price = subscription.Course.Price,
                WhatsAppLink = subscription.Course.TeacherProfile.WhatsAppLink,

                HasActiveSubscription = subscription.SubscriptionStatus == SubscriptionStatus.Active
                    && (!subscription.ExpiryDate.HasValue || subscription.ExpiryDate > DateTime.UtcNow),

                VideoCount = subscription.Course.Modules
                .SelectMany(u => u.Contents)
                .Count(c => c.ContentType == ContentType.Lecture),

                ExamCount = subscription.Course.Modules
                .SelectMany(u => u.Contents)
                .Count(c => c.ContentType == ContentType.Exam),

                CompletionPercentage = studentProfileId != null ?
                subscription.Course.Modules
                    .SelectMany(u => u.Contents)
                    .Any()
                        ? (int)(
                            subscription.Course.Modules.SelectMany(u => u.Contents)
                            .Where(c => c.StudentContentProgresses
                                        .Where(p => p.StudentProfileId == studentProfileId.Value)
                                        .Any(p => p.IsCompleted))
                            .Count() * 100.0
                            /
                            subscription.Course.Modules
                                .SelectMany(u => u.Contents)
                                .Count()
                        )
                        : 0
                : null,
            }
        };
    }
}
