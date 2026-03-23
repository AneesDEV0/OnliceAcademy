using Infrastructre.Dtos.City;
using Infrastructre.Dtos.Country;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.ApiPlacesService
{
    public interface IApiPlacesService
    {
        public Task<Result<List<CountryDto>>> GetCountriesAsync();

        public Task<Result<List<CityDto>>> GetCitiesAsync(int? countryId = null);
    }
}
