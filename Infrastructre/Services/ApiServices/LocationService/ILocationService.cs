
using Infrastructre.Dtos.Location;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.LocationService
{
    public interface ILocationService
    {
        public Task<Result<LocationDto>> CreateAsync(
            NewLocationDto newLocationDto);

        public Task<Result<LocationDto>> AddNewLocationAsync(
            UpdateLocationRequestDto locationRequestDto, string userId);
    }
}
