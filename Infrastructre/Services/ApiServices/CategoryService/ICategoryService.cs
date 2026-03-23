using Infrastructre.Dtos.Categories;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.CategoryService
{
    public interface ICategoryService
    {
        public Task<Result<List<LightCategoryDto>>> GetCategoriesAsync();
    }
}
