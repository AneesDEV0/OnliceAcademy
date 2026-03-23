
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.DbContext;
using Infrastructre.Dtos.City;
using Infrastructre.Dtos.Country;
using Infrastructre.Extensions;
using Infrastructre.Shared;
using Microsoft.EntityFrameworkCore;

namespace Infrastructre.Services.ApiServices.ApiPlacesService
{
    public class ApiPlacesService : IApiPlacesService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public ApiPlacesService(
            ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Result<List<CountryDto>>> GetCountriesAsync()
        {
            List<CountryDto> countryDtos = await _dbContext.Countries
                .AsNoTracking()
                .ProjectTo<CountryDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return Result<List<CountryDto>>.Success(countryDtos);
        }

        public async Task<Result<List<CityDto>>> GetCitiesAsync(int? countryId = null)
        {
            List<CityDto> cityDtos = await _dbContext.Cities
                .WhereIf(countryId.HasValue, c => c.CountryId == countryId)
                .AsNoTracking()
                .ProjectTo<CityDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return Result<List<CityDto>>.Success(cityDtos);
        }
    }
}
