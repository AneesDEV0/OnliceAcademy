using Infrastructre.Dtos.Auth;
using Infrastructre.Dtos.OtpCode;
using Infrastructre.Dtos.StudentAccount;
using Infrastructre.Shared;
using Microsoft.AspNetCore.Http;

namespace Infrastructre.Services.ApiServices.StudentAccountService
{
    public interface IStudentAccountService
    {
        public Task<Result<RegisterStudentResponseDto>> RegisterStudentAsync(RegisterStudentDto registerStudentDto);

        public Task<Result<SMSSendResultMessageDto>> SendOtpToVerifyPhoneAsync(SendOtpRequestDto sendOtpCodeDto);

        public Task<Result<SMSSendResultMessageDto>> ForgotPasswordAsync(SendOtpRequestDto sendOtpCodeDto);

        public Task<Result<string>> VerifyOtpRequestAsync(VerifyOtpRequestDto verifyOtpRequestDto);

        public Task<Result<string>> ResetPasswordAsync(ResetPasswordRequestDto resetPasswordDto);

        public Task<Result<StudentAccountResultDto>> LoginStudentAsync(LoginStudentDto loginStudentDto);

        public Task<Result<string>> LogoutAsync(string userId);

        public Task<Result<TokenResponseDto>> RefreshAccessTokenAsync(TokenRequestDto tokenRequestDto);

        public Task<Result<StudentProfileDto>> GetStudentAccountByUserIdAsync(string userId);

        public Task<Result<StudentProfileDto>> UpdateStudentProfileAsync(UpdateStudentProfileDto updateProfileDto, string userId);

        public Task<Result<string>> UpdateProfilePhotoAsync(string userId, IFormFile file);

        public Task<Result<string>> DeleteAccountAsync(string userId);

        public Task<Result<TokenResponseDto>> ChangePasswordAsync(string userId, ChangePasswordRequestDto changePasswordDto);
    }
}
