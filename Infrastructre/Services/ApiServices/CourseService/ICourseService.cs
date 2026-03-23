using Infrastructre.Dtos.Course;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.CourseService
{
    public interface ICourseService
    {
        public Task<Result<CourseDto>> PublicGetByIdAsync(int subjectId);
        
        public Task<Result<CourseDto>> GetByIdWithSubscriptionCheckAsync(int subjectId, string userId);
    }
}
