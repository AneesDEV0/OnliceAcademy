using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.DbContext;
using Data.Enums;
using Data.Models;
using Infrastructre.Dtos.Categories;
using Infrastructre.Dtos.Content;
using Infrastructre.Dtos.Course;
using Infrastructre.Dtos.Module;
using Infrastructre.Extensions;
using Infrastructre.MvcResources;
using Infrastructre.Services.FileService;
using Infrastructre.Services.NotificationService;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace Infrastructre.Services.MvcServices.Contents
{
    public class ContentsService : IContentsService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly IFileService _fileService;

        public ContentsService(
            ApplicationDbContext context,
            IMapper mapper,
            INotificationService notificationService,
            IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _notificationService = notificationService;
            _fileService = fileService;
        }

        public async Task<PagedResultDto<List<ContentDto>>> GetAllAsync(PagedResultRequestDto<ContentDto> input)
        {
            var keyword = input.SearchValue.Keyword?.ToLower();

            IQueryable<Content> contents = _context.Contents
                .Include(s => s.Module)
                .ThenInclude(s => s.Course)
                .AsNoTracking()
                .WhereIf(!string.IsNullOrWhiteSpace(keyword),
                    x => x.Title.ToLower().Contains(keyword))
                .WhereIf(input.SearchValue.ContentType > 0, x => x.ContentType == input.SearchValue.ContentType)
                .WhereIf(input.SearchValue.IsFree != null, x => x.IsFree == input.SearchValue.IsFree)
                .WhereIf(input.SearchValue.ModuleId.HasValue, x => x.ModuleId == input.SearchValue.ModuleId.Value)                           // ✅ فلتر الوحدة
                .WhereIf(input.SearchValue.CourseId.HasValue, x => x.Module.CourseId == input.SearchValue.CourseId.Value);            // ✅ فلتر المادة

            input.SortColumn = input.SortColumn?.ToLower() switch
            {
                "course.name" => "Module.Course.Name",
                "module.title" => "Module.ModuleTitle",
                _ => input.SortColumn
            };

            var sortDirection = string.IsNullOrWhiteSpace(input.SortColumnDirection) ? "asc" : input.SortColumnDirection;
            contents = !string.IsNullOrWhiteSpace(input.SortColumn)
                ? contents.OrderBy($"{input.SortColumn} {sortDirection}")
                : contents.OrderBy(x => x.DateCreated);

            return new PagedResultDto<List<ContentDto>>()
            {
                Data = _mapper.Map<List<ContentDto>>(await contents.Skip(input.Skip).Take(input.PageSize).ToListAsync()),
                TotalCount = await contents.CountAsync()
            };
        }


        public async Task<List<LightCategoryDto>> GetCategoriesAsync()
        {
            var categories = await _context.Categories
                .Select(s => _mapper.Map<LightCategoryDto>(s))
                .ToListAsync();

            return categories;
        }

        public async Task<List<CourseNameDto>> GetCoursesAsync(int? categoryId)
        {
            var courses = await _context.Courses
                .Include(s => s.Category)
                .WhereIf(categoryId.HasValue, sub => sub.CategoryId == categoryId)
                .OrderBy(s => s.Category.Order)
                .Select(s => _mapper.Map<CourseNameDto>(s))
                .ToListAsync();

            return courses;
        }

        public async Task<List<LightModuleDto>> GetModulesAsync()
        {
            var modules = await _context.Modules
                .OrderBy(u => u.ModuleOrder)
                .Select(s => _mapper.Map<LightModuleDto>(s))
                .ToListAsync();

            return modules;
        }

        public async Task<List<ModuleDto>> GetModulesByCourseIdAsync(int courseId)
        {
            return await _context.Modules
                .Where(u => u.CourseId == courseId)
                .Select(u => new ModuleDto
                {
                    Id = u.Id,
                    ModuleTitle = u.ModuleTitle
                })
                .ToListAsync();
        }


        public async Task<CreateEditContentDto> GetByIdOrDefaultAsync(int id)
        {
            var content = await _context.Contents
                .AsNoTracking()
                .Include(c => c.Module)
                    .ThenInclude(u => u.Course)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (content == null)
                return new CreateEditContentDto();

            var dto = _mapper.Map<CreateEditContentDto>(content);
            dto.CourseId = content.Module?.CourseId;
            dto.Course = _mapper.Map<CourseDto>(content.Module?.Course);

            return dto;
        }

        public async Task<OperationResult> CreateAsync(CreateEditContentDto input)
        {
            var result = new OperationResult();

            try
            {
                var content = _mapper.Map<Content>(input);

                await _context.Contents.AddAsync(content);
                await _context.SaveChangesAsync();

                var course = await _context.Courses
                    .ProjectTo<CourseNameDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync(s => s.Id == input.CourseId);

                if(course == null)
                {
                    result.Success = false;
                    result.Message = Global.CourseNotFound;
                    return result;
                }

                if (input.ContentType is ContentType.Lecture)
                {
                    await _notificationService
                        .SendFcmToCourseTopicAsync(
                        course,
                        Global.Notif_NewLessonAdded,
                        string.Format(Global.Notif_NewLessonAddedToCourse, course.Name),
                        NotificationType.NewLesson);
                }

                if (input.ContentType is ContentType.Exam)
                {
                    await _notificationService
                        .SendFcmToCourseTopicAsync(
                        course,
                        Global.Notif_NewExamAdded,
                        string.Format(Global.Notif_NewExamAddedToCourse, course.Name),
                        NotificationType.NewExam);
                }

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Success = false;
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> EditAsync(CreateEditContentDto input)
        {
            var result = new OperationResult();

            try
            {
                var existingContent = await _context.Contents.FindAsync(input.Id);

                if (existingContent == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                _mapper.Map(input, existingContent);


                _context.Contents.Update(existingContent);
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
                var content = await _context.Contents.FindAsync(id);

                if (content == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                content.IsDeleted = true;

                if (content.FilePath != null)
                {
                    _fileService.DeleteFile(content.FilePath);

                    content.FilePath = null;
                }

                _context.Contents.Update(content);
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
