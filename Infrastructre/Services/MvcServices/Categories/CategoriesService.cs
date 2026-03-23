using AutoMapper;
using Data.DbContext;
using Data.Models;
using Infrastructre.Dtos.Categories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using Infrastructre.MvcResources;

namespace Infrastructre.Services.MvcServices.Categories
{
    public class CategoriesService : ICategoriesService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CategoriesService(ApplicationDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResultDto<List<CategoryDto>>> GetAllAsync(PagedResultRequestDto<CategoryDto> input)
        {
            IQueryable<Category> categories = _context.Categories
                .AsNoTracking()
                .Where(x => string.IsNullOrEmpty(input.SearchValue.Keyword)
                ? true : x.Name.ToLower().Contains(input.SearchValue.Keyword.ToLower()));
            
            if (input.SearchValue.IsActive != null)
                categories = categories.Where(x => x.IsActive == input.SearchValue.IsActive);

            // تطبيق الفرز حسب الطلب أو الافتراضي على ترتيب المرحلة
            if (!string.IsNullOrWhiteSpace(input.SortColumn))
            {
                var sortDirection = string.IsNullOrWhiteSpace(input.SortColumnDirection) ? "asc" : input.SortColumnDirection;
                categories = categories.OrderBy($"{input.SortColumn} {sortDirection}");
            }
            else
            {
                categories = categories.OrderBy(x => x.Order); // ترتيب افتراضي
            }

            return new PagedResultDto<List<CategoryDto>>()
            {
                Data = _mapper.Map<List<CategoryDto>>(await categories.Skip(input.Skip).Take(input.PageSize).ToListAsync()),
                TotalCount = await categories.CountAsync()
            };
        }

        public async Task<CreateEditCategoryDto> GetByIdOrDefaultAsync(int id)
        {
            var stage = await _context.Categories.FindAsync(id);
                
            if (stage == null)
                return new CreateEditCategoryDto();

            return _mapper.Map<CreateEditCategoryDto>(stage);
        }

        public async Task<OperationResult> CreateAsync(CreateEditCategoryDto input)
        {
            var result = new OperationResult();

            try
            {
                if (input.Order.HasValue)
                {
                    if (await IsOrderUsedAsync(input.Order.Value))
                    {
                        result.Message = Global.OrderAlreadyUsed;
                        return result;
                    }
                }
                else
                {
                    input.Order = await GetNextOrderAsync();
                }

                var stage = _mapper.Map<Category>(input);
                await _context.Categories.AddAsync(stage);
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


        public async Task<OperationResult> EditAsync(CreateEditCategoryDto input)
        {
            var result = new OperationResult();

            try
            {
                var existingStage = await _context.Categories.FindAsync(input.Id);

                if (existingStage == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                if (input.Order.HasValue && input.Order != existingStage.Order)
                {
                    if (await IsOrderUsedAsync(input.Order.Value, input.Id))
                    {
                        result.Message = Global.OrderAlreadyUsed;
                        return result;
                    }
                }

                _mapper.Map(input, existingStage);
                _context.Categories.Update(existingStage);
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

        public async Task<OperationResult> ToggleActivationAsync(int id)
        {
            var stage = await _context.Categories.FindAsync(id);
            if (stage == null)
                return OperationResult.NotFound();

            stage.IsActive = !stage.IsActive;
            await _context.SaveChangesAsync();

            return new OperationResult
            {
                Success = true,
                Message = stage.IsActive ? Global.ActivatedSuccessfully : Global.DeactivatedSuccessfully
            };
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var result = new OperationResult();

            try
            {
                var stage = await _context.Categories
                    .Include(s => s.Courses)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (stage == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                if (stage.Courses.Any())
                {
                    result.Message = Global.CannotDeleteCategoryWithCourses;
                    return result;
                }

                stage.IsDeleted = true;
                stage.IsActive = false;

                _context.Categories.Update(stage);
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

        private async Task<int> GetNextOrderAsync()
        {
            var maxOrder = await _context.Categories.MaxAsync(s => (int?)s.Order) ?? 0;
            return maxOrder + 1;
        }

        private async Task<bool> IsOrderUsedAsync(int order, int? excludeId = null)
        {
            return await _context.Categories
                .AnyAsync(s => s.Order == order && (!excludeId.HasValue || s.Id != excludeId.Value));
        }

    }
}
