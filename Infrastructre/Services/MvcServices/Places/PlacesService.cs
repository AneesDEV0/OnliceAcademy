using AutoMapper;
using Data.DbContext;
using Data.Enums;
using Data.Models;
using Infrastructre.Dtos.Country;
using Infrastructre.Dtos.Place;
using Infrastructre.Extensions;
using Infrastructre.MvcResources;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Services.MvcServices.Places
{
    public class PlacesService : IPlacesService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public PlacesService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedResultDto<List<PlaceDto>>> GetAllAsync(PagedResultRequestDto<PlaceDto> input)
        {
            // Get Countries
            var countriesQuery = _context.Countries
                .AsNoTracking()
                .Select(c => new PlaceDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Type = PlaceType.Country,
                    CountryId = null,
                    CountryName = null
                });

            // Get Cities
            var citiesQuery = _context.Cities
                .AsNoTracking()
                .Include(c => c.Country)
                .Select(c => new PlaceDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Type = PlaceType.City,
                    CountryId = c.CountryId,
                    CountryName = c.Country.Name
                });

            // Merge the two queries
            IQueryable<PlaceDto> places = countriesQuery.Concat(citiesQuery);

            // Search and filter
            places = places
                .WhereIf(!string.IsNullOrWhiteSpace(input.SearchValue.Keyword),
                    p => p.Name.ToLower().Contains(input.SearchValue.Keyword)
                        || (p.CountryName != null && p.CountryName.ToLower().Contains(input.SearchValue.Keyword)))
                .WhereIf(input.SearchValue.CountryId.HasValue,
                    p => p.Type == PlaceType.City && p.CountryId == input.SearchValue.CountryId)
                .WhereIf(input.SearchValue.Type >= 0,
                    p => p.Type == input.SearchValue.Type);

            // Sorting
            if (!string.IsNullOrWhiteSpace(input.SortColumn))
            {
                var sortDirection = string.IsNullOrWhiteSpace(input.SortColumnDirection) ? "asc" : input.SortColumnDirection;
                places = places.OrderBy($"{input.SortColumn} {sortDirection}");
            }
            else
            {
                places = places.OrderBy(x => x.Type).ThenBy(x => x.CountryName).ThenBy(x => x.Name);
            }

            return new PagedResultDto<List<PlaceDto>>
            {
                Data = await places.Skip(input.Skip).Take(input.PageSize).ToListAsync(),
                TotalCount = await places.CountAsync()
            };
        }

        public async Task<List<CountryDto>> GetCountriesAsync()
        {
            var countries = await _context.Countries
                .OrderBy(c => c.Name)
                .ToListAsync();

            return _mapper.Map<List<CountryDto>>(countries);
        }

        public async Task<CreateEditPlaceDto> GetByIdOrDefaultAsync(int id, PlaceType type)
        {
            if (type == PlaceType.Country)
            {
                var country = await _context.Countries
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (country == null)
                    return new CreateEditPlaceDto();

                return new CreateEditPlaceDto
                {
                    Id = country.Id,
                    Name = country.Name,
                    Type = PlaceType.Country
                };
            }
            else if (type == PlaceType.City)
            {
                var city = await _context.Cities
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (city == null)
                    return new CreateEditPlaceDto();

                return new CreateEditPlaceDto
                {
                    Id = city.Id,
                    Name = city.Name,
                    Type = PlaceType.City,
                    CountryId = city.CountryId
                };
            }

            return new CreateEditPlaceDto();
        }

        public async Task<OperationResult> CreateAsync(CreateEditPlaceDto input)
        {
            try
            {
                if (input.Type == PlaceType.Country)
                {
                    var country = new Country
                    {
                        Name = input.Name
                    };

                    await _context.Countries.AddAsync(country);
                }
                else if (input.Type == PlaceType.City)
                {
                    if (input.CountryId == null)
                        return OperationResult.Failure(Global.YouMustSelectCountry);

                    var city = new City
                    {
                        Name = input.Name,
                        CountryId = input.CountryId.Value
                    };

                    await _context.Cities.AddAsync(city);
                }

                await _context.SaveChangesAsync();

                return OperationResult.Succeeded();
            }
            catch (Exception)
            {
                return OperationResult.Failure(Global.Failed);
            }
        }

        public async Task<OperationResult> EditAsync(CreateEditPlaceDto input)
        {
            try
            {
                if (input.Type == PlaceType.Country)
                {
                    var country = await _context.Countries.FindAsync(input.Id);
                    if (country == null)
                        return OperationResult.NotFound();

                    country.Name = input.Name;
                    _context.Countries.Update(country);
                }
                else if (input.Type == PlaceType.City)
                {
                    if (input.CountryId == null)
                        return OperationResult.Failure(Global.YouMustSelectCountry);

                    var city = await _context.Cities.FindAsync(input.Id);
                    if (city == null)
                        return OperationResult.NotFound();

                    city.Name = input.Name;
                    city.CountryId = input.CountryId.Value;
                    _context.Cities.Update(city);
                }

                await _context.SaveChangesAsync();
                return OperationResult.Succeeded();
            }
            catch (Exception)
            {
                return OperationResult.Failure(Global.Failed);
            }
        }

        public async Task<OperationResult> DeleteAsync(int id, PlaceType type)
        {
            try
            {
                if (type == PlaceType.Country)
                {
                    var country = await _context.Countries.FindAsync(id);
                    if (country == null)
                        return OperationResult.NotFound();

                    _context.Countries.Remove(country);
                }
                else if (type == PlaceType.City)
                {
                    var city = await _context.Cities.FindAsync(id);
                    if (city == null)
                        return OperationResult.NotFound();

                    _context.Cities.Remove(city);
                }

                await _context.SaveChangesAsync();

                return OperationResult.Succeeded();
            }
            catch (Exception)
            {
                return OperationResult.Failure(Global.Failed);
            }
        }

    }
}
