using AutoMapper;
using Data.DbContext;
using Data.Models;
using Infrastructre.Dtos.Location;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Infrastructre.Services.ApiServices.LocationService
{
    public class LocationService : ILocationService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public LocationService(ApplicationDbContext dbContext,
            IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Result<LocationDto>> CreateAsync(
            NewLocationDto newLocationDto)
        {
            var newLocation = new Location
            {
                StudentProfileId = newLocationDto.StudentProfileId,
                Longitude = newLocationDto.Longitude,
                Latitude = newLocationDto.Latitude,
            };

            await _dbContext.Locations.AddAsync(newLocation);

            await _dbContext.SaveChangesAsync();

            var locationDto = _mapper.Map<LocationDto>(newLocation);

            return Result<LocationDto>.Success(locationDto);
        }

        public async Task<Result<LocationDto>> AddNewLocationAsync(
            UpdateLocationRequestDto locationRequestDto, string userId)
        {
            int studentUserId = int.Parse(userId);

            var studentProfile = await _dbContext.StudentProfiles
                .FirstOrDefaultAsync(sp =>
                sp.ApplicationUserId == studentUserId);

            if (studentProfile == null)
                return Result<LocationDto>.Fail(
                    ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            var newLocation = new Location
            {
                StudentProfileId = studentProfile.Id,
                Longitude = locationRequestDto.Longitude,
                Latitude = locationRequestDto.Latitude,
            };

            await _dbContext.Locations.AddAsync(newLocation);

            await _dbContext.SaveChangesAsync();

            var locationDto = _mapper.Map<LocationDto>(newLocation);

            return Result<LocationDto>.Success(locationDto);
        }
    }
}
