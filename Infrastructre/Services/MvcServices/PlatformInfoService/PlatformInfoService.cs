
using AutoMapper;
using Data.DbContext;
using Infrastructre.Dtos.PlatformInfo;
using Infrastructre.MvcResources;

namespace Infrastructre.Services.MvcServices.PlatformInfoService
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

        public async Task<PlatformInfoDto> GetPlatformInfoAsync()
        {
            // There should be a single record for platform info with id=1
            var platformInfo = await _dbContext.PlatformInfo.FindAsync(1);

            if (platformInfo == null)
                return new PlatformInfoDto();

            return _mapper.Map<PlatformInfoDto>(platformInfo);
        }

        public async Task<OperationResult> UpdateTermsAndConditionsAsync(string input)
        {
            var result = new OperationResult();

            try
            {
                var existingInfo = await _dbContext
                    .PlatformInfo.FindAsync(1);

                if (existingInfo == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                existingInfo.TermsAndConditions = input;
                existingInfo.LastUpdated = DateTime.UtcNow;

                _dbContext.PlatformInfo.Update(existingInfo);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> UpdateAboutUsAsync(string input)
        {
            var result = new OperationResult();

            try
            {
                var existingInfo = await _dbContext
                    .PlatformInfo.FindAsync(1);

                if (existingInfo == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                existingInfo.AboutUs = input;
                existingInfo.LastUpdated = DateTime.UtcNow;

                _dbContext.PlatformInfo.Update(existingInfo);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> UpdateContactUsAsync(string input)
        {
            var result = new OperationResult();

            try
            {
                var existingInfo = await _dbContext
                    .PlatformInfo.FindAsync(1);

                if (existingInfo == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                existingInfo.ContactUs = input;
                existingInfo.LastUpdated = DateTime.UtcNow;

                _dbContext.PlatformInfo.Update(existingInfo);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> UpdateWhatsAppSupportAsync(string input)
        {
            var result = new OperationResult();

            try
            {
                var existingInfo = await _dbContext
                    .PlatformInfo.FindAsync(1);

                if (existingInfo == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                existingInfo.WhatsAppSupport = input;
                existingInfo.LastUpdated = DateTime.UtcNow;

                _dbContext.PlatformInfo.Update(existingInfo);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> UpdateFacebookLinkAsync(string input)
        {
            var result = new OperationResult();

            try
            {
                var existingInfo = await _dbContext
                    .PlatformInfo.FindAsync(1);

                if (existingInfo == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                existingInfo.FacebookLink = input;
                existingInfo.LastUpdated = DateTime.UtcNow;

                _dbContext.PlatformInfo.Update(existingInfo);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> UpdateInstagramLinkAsync(string input)
        {
            var result = new OperationResult();

            try
            {
                var existingInfo = await _dbContext
                    .PlatformInfo.FindAsync(1);

                if (existingInfo == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                existingInfo.InstagramLink = input;
                existingInfo.LastUpdated = DateTime.UtcNow;

                _dbContext.PlatformInfo.Update(existingInfo);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> UpdateTelegramLinkAsync(string input)
        {
            var result = new OperationResult();

            try
            {
                var existingInfo = await _dbContext
                    .PlatformInfo.FindAsync(1);

                if (existingInfo == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                existingInfo.TelegramLink = input;
                existingInfo.LastUpdated = DateTime.UtcNow;

                _dbContext.PlatformInfo.Update(existingInfo);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }

        public async Task<OperationResult> UpdateYouTubeChannelLinkAsync(string input)
        {
            var result = new OperationResult();

            try
            {
                var existingInfo = await _dbContext
                    .PlatformInfo.FindAsync(1);

                if (existingInfo == null)
                {
                    result.Message = Global.NotFound;
                    return result;
                }

                existingInfo.YouTubeChannelLink = input;
                existingInfo.LastUpdated = DateTime.UtcNow;

                _dbContext.PlatformInfo.Update(existingInfo);
                await _dbContext.SaveChangesAsync();

                result.Success = true;
                result.Message = Global.OperationSuccess;
            }
            catch (Exception)
            {
                result.Message = Global.Failed;
            }

            return result;
        }
    }
}
