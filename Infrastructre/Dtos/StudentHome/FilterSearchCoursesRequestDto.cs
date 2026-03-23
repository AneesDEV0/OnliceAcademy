
using Data.Enums;

namespace Infrastructre.Dtos.StudentHome
{
    public class FilterSearchCoursesRequestDto
    {
        public string? SearchKeyword { get; set; }

        public int? CategoryId { get; set; }

        public int? SkipCount { get; set; }

        public int? LimitCount { get; set; }
    }
}
