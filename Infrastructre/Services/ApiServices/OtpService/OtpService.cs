using Data.DbContext;
using Data.Enums;
using Data.Models;
using Infrastructre.Dtos.OtpCode;
using Infrastructre.Extensions;
using Infrastructre.Shared;
using Infrastructure.ApiResources;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Cryptography;

namespace Infrastructre.Services.ApiServices.OtpService
{
    public class OtpService : IOtpService
    {
        private readonly ApplicationDbContext _dbContext;

        public OtpService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OtpCode?> GetExistentOtpAsync(string phoneNumber,
             OtpCodeVerifyType verifyType)
        {
            return await _dbContext.OtpCodes
                .Where(x => x.PhoneNumber == phoneNumber
                && x.OtpCodeVerifyType == verifyType)
                .FirstOrDefaultAsync();
        }

        public async Task<OtpCode> SaveOtpAsync(SaveOtpCodeDto saveOtpCodeDto)
        {
            var otpCode = new OtpCode
            {
                PhoneNumber = saveOtpCodeDto.PhoneNumber,
                Otp = saveOtpCodeDto.Otp,
                ExpiryTime = saveOtpCodeDto.ExpiryTime,
                OtpCodeVerifyType = saveOtpCodeDto.OtpCodeVerifyType,
            };

            await _dbContext.OtpCodes.AddAsync(otpCode);

            await _dbContext.SaveChangesAsync();

            return otpCode;
        }

        public async Task<Result<OtpCode>> ValidateOtpAsync(
            string phoneNumber, string otpCode, OtpCodeVerifyType verifyType)
        {
            var savedOtp = await _dbContext.OtpCodes
                .Where(x => x.PhoneNumber == phoneNumber
                && x.OtpCodeVerifyType == verifyType)
                .FirstOrDefaultAsync();

            if (savedOtp == null)
                return Result<OtpCode>.Fail(
                    ApiResources.WrongVerifCode, (int)HttpStatusCode.BadRequest);

            if (savedOtp.IsVerifyComplete)
                return Result<OtpCode>.Fail(
                    ApiResources.VerifyAlreadyDone, (int)HttpStatusCode.BadRequest);

            if (savedOtp.ExpiryTime < DateTime.UtcNow)
            {
                // Remove expired otp code
                _dbContext.OtpCodes.Remove(savedOtp);

                await _dbContext.SaveChangesAsync();

                return Result<OtpCode>.Fail(
                    ApiResources.VerifCodeExpired, (int)HttpStatusCode.BadRequest);
            }

            if (savedOtp.Otp != otpCode)
                return Result<OtpCode>.Fail(
                    ApiResources.WrongVerifCode, (int)HttpStatusCode.BadRequest);

            savedOtp.IsVerifyComplete = true;

            await _dbContext.SaveChangesAsync();

            return Result<OtpCode>.Success(savedOtp);
        }

        public async Task<Result<bool>> RemoveById(int id)
        {
            var otpCode = await _dbContext.OtpCodes.FindAsync(id);

            if (otpCode == null)
                return Result<bool>.Fail(
                    ApiResources.NotFound, (int)HttpStatusCode.NotFound);

            _dbContext.OtpCodes.Remove(otpCode);

            _dbContext.SaveChanges();

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> RemoveExpiredOtpCodes(string phoneNumber,
            OtpCodeVerifyType verifyType)
        {
            var expiredOtpCodes = _dbContext.OtpCodes
                .Where(x => x.PhoneNumber == phoneNumber
                && x.OtpCodeVerifyType == verifyType
                && x.ExpiryTime < DateTime.UtcNow);

            if (await expiredOtpCodes.AnyAsync())
            {
                _dbContext.OtpCodes.RemoveRange(expiredOtpCodes);

                await _dbContext.SaveChangesAsync();
            }

            return Result<bool>.Success(true);
        }

        public string GenerateOtpCode()
        {
            return RandomNumberGenerator.GetInt32(1000, 10000).ToString();
        }
    }
}
