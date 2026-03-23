
using Data.Enums;
using Data.Models;
using Infrastructre.Dtos.OtpCode;
using Infrastructre.Shared;

namespace Infrastructre.Services.ApiServices.OtpService
{
    public interface IOtpService
    {
        public Task<OtpCode?> GetExistentOtpAsync(string phoneNumber,
            OtpCodeVerifyType verifyType);

        public Task<OtpCode> SaveOtpAsync(SaveOtpCodeDto saveOtpCodeDto);

        public Task<Result<OtpCode>> ValidateOtpAsync(string phoneNumber,
            string otpCode, OtpCodeVerifyType verifyType);

        public Task<Result<bool>> RemoveById(int id);

        public Task<Result<bool>> RemoveExpiredOtpCodes(string phoneNumber,
            OtpCodeVerifyType verifyType);

        public string GenerateOtpCode();
    }
}
