using Data.Enums;
using Data.Models;
using Infrastructre.Dtos.Content;
using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Module;
using System.Linq.Expressions;

namespace Infrastructre.Projections
{
    public static class CourseProjections
    {
        public static Expression<Func<Course, CourseDto>> FullCourseProjection(bool includePremiumUrls, SubscriptionStatus? subscriptionStatus = null,int ? studentProfileId = null) => course => new CourseDto
        {
            Id = course.Id,
            Name = course.Name,
            Description = course.Description,
            CoursePhotoPath = course.CoursePhotoPath,
            TeacherName = course.TeacherProfile.ApplicationUser.FullName,
            TeacherPhotoPath = course.TeacherProfile.PhotoPath,
            Price = course.Price,
            SubscriptionStatus = subscriptionStatus,
            WhatsAppLink = course.TeacherProfile.WhatsAppLink,

            VideoCount = course.Modules
                    .SelectMany(u => u.Contents)
                    .Count(c => c.ContentType == ContentType.Lecture),

            ExamCount = course.Modules
                    .SelectMany(u => u.Contents)
                    .Count(c => c.ContentType == ContentType.Exam),

            CompletionPercentage = studentProfileId != null ?
                course.Modules
                    .SelectMany(u => u.Contents)
                    .Any()
                        ? (int)(
                            course.Modules.SelectMany(u => u.Contents)
                            .Where(c => c.StudentContentProgresses
                                        .Where(p => p.StudentProfileId == studentProfileId.Value)
                                        .Any(p => p.IsCompleted))
                            .Count() * 100.0
                            /
                            course.Modules
                                .SelectMany(u => u.Contents)
                                .Count()
                        )
                        : 0
                : null,

            CategoryId = course.CategoryId,
            Category = new LightCategoryDto
            {
                Id = course.Category.Id,
                Name = course.Category.Name,
                Order = course.Category.Order
            },
            DateCreated = course.DateCreated,
            Modules = course.Modules.Where(u => u.IsActive).OrderBy(u => u.ModuleOrder).Select(u => new ModuleDto
            {
                Id = u.Id,
                ModuleTitle = u.ModuleTitle,
                ModuleOrder = u.ModuleOrder,
                IsActive = u.IsActive,
                CourseId = u.CourseId,
                Course = null,
                DateCreated = u.DateCreated,
                Contents = u.Contents.Select(c => new ContentDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ContentUrl = includePremiumUrls || c.IsFree ? c.ContentUrl : null,
                    FilePath = includePremiumUrls || c.IsFree ? c.FilePath : null,
                    ContentType = c.ContentType,
                    ContentReleasePhase = c.ContentReleasePhase,
                    IsFree = c.IsFree,
                    DateCreated = c.DateCreated,
                    IsCompleted = studentProfileId != null
                        ? c.StudentContentProgresses
                            .Where(p => p.StudentProfileId == studentProfileId)
                            .Any(p => p.IsCompleted)
                        : null,
                })
            })
        };

        public static Expression<Func<Course, LightCourseDto>> LightCourseProjection(int? studentProfileId) => course => new LightCourseDto
        {
            Id = course.Id,
            Name = course.Name,
            Description = course.Description,
            CoursePhotoPath = course.CoursePhotoPath,
            TeacherName = course.TeacherProfile.ApplicationUser.FullName,
            TeacherPhotoPath = course.TeacherProfile.PhotoPath,
            Price = course.Price,
            WhatsAppLink = course.TeacherProfile.WhatsAppLink,

            HasActiveSubscription = studentProfileId != null
                    ? course.Subscriptions.Any(s =>
                        s.StudentProfileId == studentProfileId
                        && s.SubscriptionStatus == SubscriptionStatus.Active
                        && (!s.ExpiryDate.HasValue || s.ExpiryDate > DateTime.UtcNow))
                    : false,

            VideoCount = course.Modules
                    .SelectMany(u => u.Contents)
                    .Count(c => c.ContentType == ContentType.Lecture),

            ExamCount = course.Modules
                    .SelectMany(u => u.Contents)
                    .Count(c => c.ContentType == ContentType.Exam),

            CompletionPercentage = studentProfileId != null ?
                course.Modules
                    .SelectMany(u => u.Contents)
                    .Any()
                        ? (int)(
                            course.Modules.SelectMany(u => u.Contents)
                            .Where(c => c.StudentContentProgresses
                                        .Where(p => p.StudentProfileId == studentProfileId.Value)
                                        .Any(p => p.IsCompleted))
                            .Count() * 100.0
                            /
                            course.Modules
                                .SelectMany(u => u.Contents)
                                .Count()
                        )
                        : 0
                : null,
        };
    }
}
