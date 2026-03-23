using Infrastructre.Dtos.StudentHome;
using Infrastructre.Dtos.Course;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.StudentHomeService
{
    public interface IStudentHomeService
    {
        public Task<Result<StudentHomeDataDto>> GetHomeDataAsync(string? userId);

        //public Task<Result<List<LightCourseDto>>> PublicFilterSearchCoursesAsync(string? userId, FilterSearchCoursesRequestDto requestDto);
        public Task<Result<object>> PublicFilterSearchCoursesAsync(string? userId, FilterSearchCoursesRequestDto requestDto);
    }
}
