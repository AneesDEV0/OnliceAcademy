using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.DbContext;
using Infrastructre.Dtos.Categories;
using Infrastructre.Services.ApiServices.CategoryService;
using Infrastructre.Shared;
using Microsoft.EntityFrameworkCore;

namespace Infrastructre.Services.ApiServices.StageService
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public CategoryService(ApplicationDbContext dbContext,
            IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Result<List<LightCategoryDto>>> GetCategoriesAsync()
        {
            List<LightCategoryDto> categories = await _dbContext.Categories
                .AsNoTracking()
                .Where(st => st.IsActive)
                .ProjectTo<LightCategoryDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return Result<List<LightCategoryDto>>.Success(categories);
        }
    }
}
