using Infrastructre.Dtos.UserDevice;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.UserDeviceService
{
    public interface IUserDeviceService
    {
        public Task<Result<UserDeviceDto>> CreateOrUpdateAsync(
            NewUserDeviceDto newUserDeviceDto);

        public Task<Result<bool>> DeleteAsync(int id);
    }
}
