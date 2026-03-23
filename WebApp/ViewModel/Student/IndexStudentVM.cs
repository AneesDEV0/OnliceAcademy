using Infrastructre.Dtos.City;
using Infrastructre.Dtos.Country;

namespace WebApp.ViewModel.Student
{
    public class IndexStudentVM
    {
        public List<CountryDto> Countries { get; set; }
        public List<CityDto> Cities { get; set; }
        public string? IsActive { get; set; }
    }
}
