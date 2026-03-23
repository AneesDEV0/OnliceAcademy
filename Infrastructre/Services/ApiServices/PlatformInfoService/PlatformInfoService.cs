
using AutoMapper;
using Data.DbContext;
using Infrastructre.Dtos.PlatformInfo;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using System.Net;

namespace Infrastructre.Services.ApiServices.PlatformInfoService
{
    public class PlatformInfoService : IPlatformInfoService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;

        public PlatformInfoService(
            ApplicationDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<Result<PlatformInfoDto>> GetPlatformInfoAsync()
        {
            // There should be a single record for platform info with id=1
            var platformInfo = await _dbContext.PlatformInfo.FindAsync(1);

            if (platformInfo == null)
                return Result<PlatformInfoDto>.Fail(
                    ApiResources.NotFound, (int)HttpStatusCode.NotFound);

            PlatformInfoDto platformInfoDto = _mapper.Map<PlatformInfoDto>(platformInfo);

            if (!string.IsNullOrWhiteSpace(platformInfo?.WhatsAppSupport))
            {
                platformInfoDto.WhatsAppSupport = $"https://wa.me/{platformInfo?.WhatsAppSupport}";
            }

            return Result<PlatformInfoDto>.Success(platformInfoDto);
        }

        public async Task<Result<string?>> GetWhatsAppSupportAsync()
        {
            // There should be a single record for platform info with id=1
            var platformInfo = await _dbContext.PlatformInfo.FindAsync(1);

            string? result = platformInfo?.WhatsAppSupport;

            if (!string.IsNullOrWhiteSpace(platformInfo?.WhatsAppSupport))
            {
                result = $"https://wa.me/{platformInfo?.WhatsAppSupport}";
            }

            return Result<string?>.Success(result);
        }
    }
}
