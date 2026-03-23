using Infrastructre.Dtos.StudentHome;
using Infrastructre.Services.ApiServices.CategoryService;
using Infrastructre.Services.ApiServices.StageService;
using Infrastructre.Services.ApiServices.StudentHomeService;
using Infrastructre.Services.ApiServices.CourseService;
using Infrastructre.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;
using WebApp.Extensions;

namespace WebApp.ApiControllers
{
    [Route("api/[controller]/[action]")]
    public class HomeController : BaseApiController
    {
        private readonly IStudentHomeService _homeService;
        private readonly ICategoryService _categoryService;
        private readonly ICourseService _courseService;

        public HomeController(
            IStudentHomeService homeService,
            ICategoryService categoryService,
            ICourseService courseService)
        {
            _homeService = homeService;
            _categoryService = categoryService;
            _courseService = courseService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetHomeData()
        {
            string? userId = User?.Identity?.IsAuthenticated == true
                ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;

            var result = await _homeService.GetHomeDataAsync(userId);

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetStages()
        {
            var result = await _categoryService.GetCategoriesAsync();

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> FilterSearchCourses([FromQuery] FilterSearchCoursesRequestDto requestDto)
        {
            if (!ModelState.IsValid)
            {
                var badResult = Result<object>
                    .Fail(ModelState.ToErrorMessage(), (int)HttpStatusCode.BadRequest);

                return ApiResult(badResult);
            }

            string? userId = User?.Identity?.IsAuthenticated == true
                ? User.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;

            var result = await _homeService
                .PublicFilterSearchCoursesAsync(userId, requestDto);

            return ApiResult(result);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> PublicGetCourse([FromRoute] int id)
        {
            var result = await _courseService.PublicGetByIdAsync(id);

            return ApiResult(result);
        }
    }
}
