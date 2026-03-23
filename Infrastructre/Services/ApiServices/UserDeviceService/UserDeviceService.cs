
using AutoMapper;
using Data.DbContext;
using Data.Models;
using Infrastructre.Dtos.UserDevice;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Infrastructre.Services.ApiServices.UserDeviceService
{
    public class UserDeviceService : IUserDeviceService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public UserDeviceService(ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }


        public async Task<Result<UserDeviceDto>> CreateOrUpdateAsync(
            NewUserDeviceDto newUserDeviceDto)
        {
            var storedUserDevice = await _dbContext.UserDevices
                .FirstOrDefaultAsync(d =>
                d.StudentProfileId == newUserDeviceDto.StudentProfileId);

            if (storedUserDevice is null)
            {
                storedUserDevice = new UserDevice
                {
                    StudentProfileId = newUserDeviceDto.StudentProfileId,
                    DeviceGUID = newUserDeviceDto.DeviceGUID,
                    FCMToken = newUserDeviceDto.FCMToken,
                    LastLogin = DateTime.UtcNow,
                };

                await _dbContext.UserDevices.AddAsync(storedUserDevice);
            }
            else
            {
                //if (storedUserDevice.DeviceGUID == createOrUpdateDto.DeviceGUID)
                //{
                //    storedUserDevice.FCMToken = createOrUpdateDto.FCMToken;
                //    storedUserDevice.LastLogin = DateTime.UtcNow;
                //}
                //else
                //    return Result<UserDeviceDto>.Fail(
                //    ApiResources.LoginFromDifferentDevice,
                //    (int)HttpStatusCode.Unauthorized);

                storedUserDevice.DeviceGUID = newUserDeviceDto.DeviceGUID;
                storedUserDevice.FCMToken = newUserDeviceDto.FCMToken;
                storedUserDevice.LastLogin = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync();

            var userDeviceDto = _mapper.Map<UserDeviceDto>(storedUserDevice);

            return Result<UserDeviceDto>.Success(userDeviceDto);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var userDevice = await _dbContext.UserDevices.FindAsync(id);

            if (userDevice is null)
                return Result<bool>.Fail(
                    ApiResources.NotFound, (int)HttpStatusCode.NotFound);

            _dbContext.UserDevices.Remove(userDevice);

            await _dbContext.SaveChangesAsync();

            return Result<bool>.Success(true);
        }
    }
}
