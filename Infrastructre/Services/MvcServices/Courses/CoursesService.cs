using AutoMapper;
using Data.DbContext;
using Data.Models;
using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Module;
using Infrastructre.Extensions;
using Infrastructre.MvcResources;
using Infrastructre.Services.FileService;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Infrastructre.Services.MvcServices.Courses
{
    public class CoursesService : ICoursesService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        public CoursesService(
            ApplicationDbContext context,
            IMapper mapper,
            IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<PagedResultDto<List<CourseDto>>> GetAllAsync(PagedResultRequestDto<CourseDto> input)
        {
            var keyword = input.SearchValue.Keyword?.ToLower();

            IQueryable<Course> courses = _context.Courses
                .Include(s => s.Category)
                .AsNoTracking()
                .WhereIf(!string.IsNullOrWhiteSpace(keyword),
                    x => x.Name.ToLower().Contains(keyword) ||
                         x.TeacherProfile.ApplicationUser.FullName.ToLower().Contains(keyword) ||
                         x.Price.ToString().Contains(keyword))
                .WhereIf(input.SearchValue.CategoryId > 0, x => x.CategoryId == input.SearchValue.CategoryId);

            var sortDirection = string.IsNullOrWhiteSpace(input.SortColumnDirection) ? "asc" : input.SortColumnDirection;
            courses = !string.IsNullOrWhiteSpace(input.SortColumn)
                ? courses.OrderBy($"{input.SortColumn} {sortDirection}")
                : courses.OrderBy(x => x.DateCreated);

            return new PagedResultDto<List<CourseDto>>()
            {
                Data = _mapper.Map<List<CourseDto>>(await courses.Skip(input.Skip).Take(input.PageSize).ToListAsync()),
                TotalCount = await courses.CountAsync()
            };
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            return _mapper.Map<List<CategoryDto>>(await _context.Categories.ToListAsync());
        }

        public async Task<CreateEditCourseDto> GetByIdOrDefaultAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return new CreateEditCourseDto();

            return _mapper.Map<CreateEditCourseDto>(course);
        }

        public async Task<List<LightModuleDto>> GetModulesByCourseIdAsync(int courseId)
        {
            var modules = await _context.Modules
                .Where(u => u.CourseId == courseId)
                .OrderBy(u => u.ModuleOrder)
                .Select(s => _mapper.Map<LightModuleDto>(s))
                .ToListAsync();

            return modules;
        }

        public async Task<CourseDto?> GetCourseDetailsAsync(int id)
        {
            var course = await _context.Courses
                .Include(s => s.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (course == null)
                return null;

            return _mapper.Map<CourseDto>(course);
        }

        public async Task<OperationResult> CreateAsync(CreateEditCourseDto input)
        {
            var result = new OperationResult();

            try
            {
                var course = _mapper.Map<Course>(input);

                await _context.Courses.AddAsync(course);
                await _context.SaveChangesAsync();

                result.ReturnId = course.Id;
                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> EditAsync(CreateEditCourseDto input)
        {
            var result = new OperationResult();

            try
            {
                var existingCourse = await _context.Courses.FindAsync(input.Id);

                if (existingCourse == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                var oldImagePath = existingCourse.CoursePhotoPath;

                _mapper.Map(input, existingCourse);

                if (string.IsNullOrWhiteSpace(input.CoursePhotoPath))
                    existingCourse.CoursePhotoPath = oldImagePath;

                _context.Courses.Update(existingCourse);
                await _context.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var result = new OperationResult();

            try
            {
                var course = await _context.Courses
                    .Include(s => s.Subscriptions)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (course == null)
                {
                    result.Message = Global.CourseNotFound;
                    return result;
                }

                if (course.Subscriptions.Any())
                {
                    result.Message = Global.CannotDeleteCourseWithSubscriptions;
                    return result;
                }

                // جلب جميع الوحدات المرتبطة بالمادة
                var modules = await _context.Modules
                    .Where(u => u.CourseId == id && !u.IsDeleted)
                    .ToListAsync();

                // Soft delete للوحدات
                foreach (var module in modules)
                {
                    module.IsDeleted = true;

                    // يمكنك أيضًا حذف المحتويات (Contents) إن وجدت
                    var contents = await _context.Contents
                        .Where(c => c.ModuleId == module.Id && !c.IsDeleted)
                        .ToListAsync();

                    foreach (var content in contents)
                    {
                        content.IsDeleted = true;
                    }
                }

                course.IsDeleted = true;
                course.DateDeleted = DateTime.UtcNow;

                if (course.CoursePhotoPath != null)
                {
                    _fileService.DeleteFile(course.CoursePhotoPath);

                    course.CoursePhotoPath = null;
                }

                if (course.TeacherProfile.PhotoPath != null)
                {
                    _fileService.DeleteFile(course.TeacherProfile.PhotoPath);

                    course.TeacherProfile.PhotoPath = null;
                }

                _context.Courses.Update(course);
                await _context.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }
        
    }
}
