using Infrastructre.Dtos.Country;
using Infrastructre.Dtos.Place;

namespace WebApp.ViewModel.Places
{
    public class CreateEditPlaceVM
    {
        public CreateEditPlaceDto Place { get; set; }
        public List<CountryDto> Countries { get; set; }
    }
}
