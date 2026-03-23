using Infrastructre.Dtos.Banners;
using Infrastructre.Dtos.Categories;

namespace Infrastructre.Dtos.StudentHome
{
    public class StudentHomeDataDto
    {
        public StudentHomeProfileDto? StudentData { get; set; }

        public IEnumerable<BannerDto> Banners { get; set; }

        public IEnumerable<CategoryDto> Stages { get; set; }
    }
}
