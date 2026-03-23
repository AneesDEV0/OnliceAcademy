using Data.Constants;
using Data.DbContext;
using Data.Models.IdentityModels;
using Infrastructre.Dtos.StudentAccount;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Infrastructre.Services.SmsSenderService;
using Infrastructre.Shared;
using System.Net;
using Infrastructure.ApiResources;
using Infrastructre.Helpers;
using Infrastructre.Dtos.Auth;
using Infrastructre.Dtos.UserDevice;
using Infrastructre.Services.ApiServices.JwtService;
using Infrastructre.Services.ApiServices.UserDeviceService;
using Infrastructre.Services.ApiServices.StudentProfileService;
using Infrastructre.Services.ApiServices.OtpService;
using Infrastructre.Dtos.OtpCode;
using Data.Enums;
using System.Security.Claims;
using Infrastructre.Services.ApiServices.LocationService;
using Infrastructre.Dtos.Location;
using AutoMapper;
using Infrastructre.Services.FileService;
using Data.Models;
using Microsoft.AspNetCore.Http;
using Infrastructre.Services.NotificationService;
using Infrastructre.Services.ApiServices.PlatformInfoService;

namespace Infrastructre.Services.ApiServices.StudentAccountService
{
    public class StudentAccountService : IStudentAccountService
    {
        private const int SendOtpCodeExpiryTime = 10; // in minutes

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _dbContext;
        private readonly IStudentProfileService _studentProfileService;
        private readonly IUserDeviceService _userDeviceService;
        private readonly ILocationService _locationService;
        private readonly IJwtService _jwtService;
        private readonly ISmsSenderService _smsSender;
        private readonly IOtpService _otpService;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly INotificationService _notificationService;
        private readonly IPlatformInfoService _platformInfoService;

        public StudentAccountService(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext dbContext,
            IStudentProfileService studentProfileService,
            IUserDeviceService userDeviceService,
            ILocationService locationService,
            IJwtService jwtService,
            ISmsSenderService smsSender,
            IOtpService otpService,
            IMapper mapper,
            IFileService fileService,
            IHttpContextAccessor httpContextAccessor,
            INotificationService notificationService,
            IPlatformInfoService platformInfoService)
        {
            _userManager = userManager;
            _dbContext = dbContext;
            _studentProfileService = studentProfileService;
            _userDeviceService = userDeviceService;
            _locationService = locationService;
            _jwtService = jwtService;
            _smsSender = smsSender;
            _otpService = otpService;
            _mapper = mapper;
            _fileService = fileService;
            _httpContextAccessor = httpContextAccessor;
            _notificationService = notificationService;
            _platformInfoService = platformInfoService;
        }

        public async Task<Result<RegisterStudentResponseDto>> RegisterStudentAsync(RegisterStudentDto registerStudentDto)
        {
            using var dbTransaction = await _dbContext.Database.BeginTransactionAsync();

            ApplicationUser? user = null;

            try
            {
                var normalizedPhone = PhoneNumberHelper
                    .NormalizePhoneNumber(registerStudentDto.PhoneNumber);

                if (normalizedPhone is null)
                    return Result<RegisterStudentResponseDto>.Fail(
                        ApiResources.InvalidPhoneFormat, (int)HttpStatusCode.BadRequest);

                user = await _userManager.Users
                   .IgnoreQueryFilters()
                   .Include(u => u.StudentProfile)
                       .ThenInclude(sp => sp.Subscriptions)
                   .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone);

                StudentProfileDto studentProfileDto;

                var passwordValidators = _userManager.PasswordValidators;

                if (user is not null)
                {
                    var roles = await _userManager.GetRolesAsync(user);

                    if (roles.Count != 1 || roles[0] != RoleNames.Student)
                        return Result<RegisterStudentResponseDto>.Fail(
                           ApiResources.WrongAccountTypeLogin, (int)HttpStatusCode.BadRequest);

                    // Check if the new password is valid
                    foreach (var validator in passwordValidators)
                    {
                        var result = await validator
                            .ValidateAsync(_userManager, user, registerStudentDto.Password);

                        if (!result.Succeeded)
                        {
                            var errorMessages = result.Errors.Select(e => e.Description).ToList();

                            return Result<RegisterStudentResponseDto>.Fail(
                                errorMessages, (int)HttpStatusCode.BadRequest);
                        }
                    }

                    if (user.IsDeleted)
                    {
                        user.IsActive = true;
                        user.IsDeleted = false;
                        user.DateDeleted = null;
                        user.PhoneNumberConfirmed = false;
                        user.FullName = registerStudentDto.FullName;
                        user.Gender = registerStudentDto.Gender;

                        await _userManager.UpdateSecurityStampAsync(user);

                        await _userManager.RemovePasswordAsync(user);
                        await _userManager.AddPasswordAsync(user, registerStudentDto.Password);

                        user.StudentProfile.IsDeleted = false;
                        user.StudentProfile.DateDeleted = null;
                        user.StudentProfile.SchoolName = registerStudentDto.SchoolName;
                        user.StudentProfile.SchoolAddress = registerStudentDto.SchoolAddress;
                        user.StudentProfile.BirthDate = registerStudentDto.BirthDate;
                        user.StudentProfile.CityId = registerStudentDto.CityId;

                        foreach (var sub in user.StudentProfile.Subscriptions ?? Enumerable.Empty<Subscription>())
                        {
                            sub.IsDeleted = false;
                            sub.DateDeleted = null;
                        }

                        studentProfileDto = _mapper.Map<StudentProfileDto>(user.StudentProfile);
                    }
                    else
                        return Result<RegisterStudentResponseDto>.Fail(
                        ApiResources.PhoneNumberAlreadyExists, (int)HttpStatusCode.BadRequest);
                }
                else
                {
                    user = new ApplicationUser
                    {
                        PhoneNumber = normalizedPhone,
                        UserName = normalizedPhone,
                        FullName = registerStudentDto.FullName,
                        IsActive = true,
                        EmailConfirmed = true,
                        PhoneNumberConfirmed = false
                    };

                    // Check if the password is valid
                    foreach (var validator in passwordValidators)
                    {
                        var result = await validator
                            .ValidateAsync(_userManager, user, registerStudentDto.Password);

                        if (!result.Succeeded)
                        {
                            var errorMessages = result.Errors.Select(e => e.Description).ToList();

                            return Result<RegisterStudentResponseDto>.Fail(
                                errorMessages, (int)HttpStatusCode.BadRequest);
                        }
                    }

                    var createUserResult = await _userManager.CreateAsync(
                        user, registerStudentDto.Password);

                    if (!createUserResult.Succeeded)
                        return Result<RegisterStudentResponseDto>.Fail(
                            createUserResult.Errors.First().Description, (int)HttpStatusCode.BadRequest);

                    // Add to "Student" Role
                    await _userManager.AddToRoleAsync(user, RoleNames.Student);

                    // Create StudentProfile
                    var createProfileResult = await _studentProfileService.CreateAsync(registerStudentDto, user.Id);

                    if (!createProfileResult.Succeeded)
                        return Result<RegisterStudentResponseDto>.Fail(
                            ApiResources.InternalServerError, (int)HttpStatusCode.InternalServerError);

                    studentProfileDto = createProfileResult.Data!;
                }

                var locationResult = await _locationService
                    .CreateAsync(
                      new NewLocationDto
                      {
                          StudentProfileId = studentProfileDto.Id,
                          Longitude = registerStudentDto.Longitude,
                          Latitude = registerStudentDto.Latitude,
                      });

                if (!locationResult.Succeeded)
                    return Result<RegisterStudentResponseDto>.Fail(
                       locationResult.Errors, locationResult.StatusCode);

                var userDeviceResult = await _userDeviceService
                    .CreateOrUpdateAsync(
                        new NewUserDeviceDto
                        {
                            StudentProfileId = studentProfileDto.Id,
                            DeviceGUID = registerStudentDto.DeviceGUID,
                            FCMToken = registerStudentDto.FCMToken,
                        });

                if (!userDeviceResult.Succeeded)
                    return Result<RegisterStudentResponseDto>.Fail(
                       userDeviceResult.Errors, userDeviceResult.StatusCode);

                studentProfileDto.UserDevice = userDeviceResult.Data!;

                await _notificationService
                     .SubscribeStudentToAllTopicAsync(registerStudentDto.FCMToken);

                // Send OTP code to the user
                string otp = GetRandomCode();

                var saveOtpDto = new SaveOtpCodeDto
                {
                    PhoneNumber = normalizedPhone,
                    Otp = otp,
                    OtpCodeVerifyType = OtpCodeVerifyType.VerifyPhoneNumber,
                    ExpiryTime = DateTime.UtcNow.AddMinutes(SendOtpCodeExpiryTime),
                };

                var otpCode = await _otpService.SaveOtpAsync(saveOtpDto);

                var message = $"{ApiResources.YourVerifCode}: {otp}";

                string smsSendResultMessage;

                try
                {
                    await _smsSender.SendSmsAsync(user.PhoneNumber!, message);

                    smsSendResultMessage = ApiResources.VerifyCodeSent;
                }
                catch (Exception ex)
                {
                    smsSendResultMessage = ex.Message;
                }

                var whatsAppSupportLink = (await _platformInfoService
                    .GetWhatsAppSupportAsync()).Data;

                var whatsAppSupportMessage = $"{ApiResources.InCaseNoMessageSentContactWhatsApp}: {whatsAppSupportLink}";

                SMSSendResultMessageDto smsSendResultMessageDto = new SMSSendResultMessageDto
                {
                    ResultMessage = smsSendResultMessage,
                    WhatsAppSupportMessage = whatsAppSupportMessage,
                };

                await _dbContext.SaveChangesAsync();

                await dbTransaction.CommitAsync();

                return Result<RegisterStudentResponseDto>
                    .Success(
                    new RegisterStudentResponseDto(
                    studentProfileDto, smsSendResultMessageDto));
            }
            catch
            {
                await dbTransaction.RollbackAsync();

                // Remove user if it was created
                if (user != null && user?.Id != null)
                {
                    var existingUser = await _userManager.FindByIdAsync(user.Id.ToString());
                    if (existingUser != null)
                        await _userManager.DeleteAsync(existingUser);
                }

                return Result<RegisterStudentResponseDto>.Fail(
                        ApiResources.InternalServerError, (int)HttpStatusCode.InternalServerError);
            }
        }

        public async Task<Result<SMSSendResultMessageDto>> SendOtpToVerifyPhoneAsync(SendOtpRequestDto sendOtpRequestDto)
        {
            return await SendOtp(sendOtpRequestDto.PhoneNumber,
                OtpCodeVerifyType.VerifyPhoneNumber);
        }

        public async Task<Result<SMSSendResultMessageDto>> ForgotPasswordAsync(SendOtpRequestDto sendOtpRequestDto)
        {
            return await SendOtp(sendOtpRequestDto.PhoneNumber,
                OtpCodeVerifyType.VerifyResetPassword);
        }

        private async Task<Result<SMSSendResultMessageDto>> SendOtp(string phoneNumber, OtpCodeVerifyType verifyType)
        {
            var normalizedPhone = PhoneNumberHelper
              .NormalizePhoneNumber(phoneNumber);

            if (normalizedPhone is null)
                return Result<SMSSendResultMessageDto>.Fail(
                    ApiResources.InputError, (int)HttpStatusCode.BadRequest);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone);

            if (user == null || user.IsDeleted)
                return Result<SMSSendResultMessageDto>.Fail(
                    ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            if (!user.IsActive)
                return Result<SMSSendResultMessageDto>.Fail(
                    ApiResources.UserDisabled, (int)HttpStatusCode.Unauthorized);

            var existentOtp = await _otpService
                .GetExistentOtpAsync(normalizedPhone, verifyType);

            if (existentOtp != null)
            {
                if (existentOtp.OtpCodeVerifyType is
                    OtpCodeVerifyType.VerifyPhoneNumber
                    && user.PhoneNumberConfirmed)
                    return Result<SMSSendResultMessageDto>.Fail(
                        ApiResources.PhoneAlreadyConfirmed, (int)HttpStatusCode.BadRequest);

                if (existentOtp.IsVerifyComplete)
                    return Result<SMSSendResultMessageDto>.Fail(
                        ApiResources.VerifyAlreadyDone, (int)HttpStatusCode.BadRequest);

                if (existentOtp.ExpiryTime > DateTime.UtcNow)
                    return Result<SMSSendResultMessageDto>.Fail(
                        ApiResources.VerifCodeNotExpired, (int)HttpStatusCode.BadRequest);
            }

            // Delete all previous expired OTP codes
            await _otpService.RemoveExpiredOtpCodes(normalizedPhone, verifyType);

            string otp = GetRandomCode();

            var saveOtpDto = new SaveOtpCodeDto
            {
                PhoneNumber = normalizedPhone,
                Otp = otp,
                OtpCodeVerifyType = verifyType,
                ExpiryTime = DateTime.UtcNow.AddMinutes(SendOtpCodeExpiryTime),
            };

            var otpCode = await _otpService.SaveOtpAsync(saveOtpDto);

            var message = $"{ApiResources.YourVerifCode}: {otp}";

            string smsSendResultMessage = "";

            try
            {
                await _smsSender.SendSmsAsync(user.PhoneNumber!, message);

                smsSendResultMessage = ApiResources.VerifyCodeSent;
            }
            catch (Exception ex)
            {
                smsSendResultMessage = ex.Message;
            }

            var whatsAppSupportLink = (await _platformInfoService
                .GetWhatsAppSupportAsync()).Data;

            var whatsAppSupportMessage = $"{ApiResources.InCaseNoMessageSentContactWhatsApp}: {whatsAppSupportLink}";

            SMSSendResultMessageDto smsSendResultMessageDto = new SMSSendResultMessageDto
            {
                ResultMessage = smsSendResultMessage,
                WhatsAppSupportMessage = whatsAppSupportMessage,
            };

            return Result<SMSSendResultMessageDto>.Success(smsSendResultMessageDto);
        }

        public async Task<Result<string>> VerifyOtpRequestAsync(VerifyOtpRequestDto verifyOtpRequestDto)
        {
            var normalizedPhone = PhoneNumberHelper
                .NormalizePhoneNumber(verifyOtpRequestDto.PhoneNumber);

            if (normalizedPhone is null)
                return Result<string>.Fail(
                    ApiResources.InputError, (int)HttpStatusCode.BadRequest);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone);

            if (user == null || user.IsDeleted)
                return Result<string>.Fail(
                    ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            if (!user.IsActive)
                return Result<string>.Fail(
                    ApiResources.UserDisabled, (int)HttpStatusCode.Unauthorized);

            if (verifyOtpRequestDto.VerifyType is OtpCodeVerifyType.VerifyPhoneNumber
                && user.PhoneNumberConfirmed)
                return Result<string>.Fail(
                    ApiResources.VerifyAlreadyDone, (int)HttpStatusCode.BadRequest);

            var validateOtpResult = await _otpService
                    .ValidateOtpAsync(normalizedPhone,
                    verifyOtpRequestDto.OtpCode,
                    verifyOtpRequestDto.VerifyType);

            if (!validateOtpResult.Succeeded)
                return Result<string>.Fail(
                   validateOtpResult.Errors, (int)HttpStatusCode.BadRequest);

            string verifyMessage = ApiResources.VerifySuccess;

            if (validateOtpResult.Data!.OtpCodeVerifyType is
                OtpCodeVerifyType.VerifyPhoneNumber)
            {
                user.PhoneNumberConfirmed = true;
                await _userManager.UpdateAsync(user);

                verifyMessage = ApiResources.PhoneVerifySuccess;

                await _otpService.RemoveById(validateOtpResult.Data.Id);
            }

            return Result<string>.Success(verifyMessage);
        }

        public async Task<Result<string>> ResetPasswordAsync(ResetPasswordRequestDto resetPasswordDto)
        {
            var normalizedPhone = PhoneNumberHelper
               .NormalizePhoneNumber(resetPasswordDto.PhoneNumber);

            if (normalizedPhone is null)
                return Result<string>.Fail(
                    ApiResources.InputError, (int)HttpStatusCode.BadRequest);

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone);

            if (user == null || user.IsDeleted)
                return Result<string>.Fail(
                    ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            if (!user.IsActive)
                return Result<string>.Fail(
                    ApiResources.UserDisabled, (int)HttpStatusCode.Unauthorized);

            // Check if the new password is valid
            var passwordValidators = _userManager.PasswordValidators;

            foreach (var validator in passwordValidators)
            {
                var result = await validator
                    .ValidateAsync(_userManager, user, resetPasswordDto.NewPassword);

                if (!result.Succeeded)
                {
                    var errorMessages = result.Errors.Select(e => e.Description).ToList();

                    return Result<string>.Fail(
                        errorMessages, (int)HttpStatusCode.BadRequest);
                }
            }

            var existentOtp = await _otpService
                .GetExistentOtpAsync(normalizedPhone, OtpCodeVerifyType.VerifyResetPassword);

            if (existentOtp == null)
                return Result<string>.Fail(
                    ApiResources.VerifyNotComplete, (int)HttpStatusCode.BadRequest);

            if (!existentOtp.IsVerifyComplete)
                return Result<string>.Fail(
                    ApiResources.VerifyNotComplete, (int)HttpStatusCode.BadRequest);

            // remove the OTP code after verification
            await _otpService.RemoveById(existentOtp.Id);

            var removeResult = await _userManager.RemovePasswordAsync(user);

            if (!removeResult.Succeeded)
                return Result<string>.Fail(
                 ApiResources.InternalServerError, (int)HttpStatusCode.InternalServerError);

            var addResult = await _userManager.AddPasswordAsync(user, resetPasswordDto.NewPassword);

            if (!addResult.Succeeded)
                return Result<string>.Fail(
                 ApiResources.InternalServerError, (int)HttpStatusCode.InternalServerError);

            return Result<string>.Success(ApiResources.OperationSuccess);
        }

        public async Task<Result<StudentAccountResultDto>> LoginStudentAsync(LoginStudentDto loginStudentDto)
        {
            try
            {
                var normalizedPhone = PhoneNumberHelper
                .NormalizePhoneNumber(loginStudentDto.PhoneNumber);

                if (normalizedPhone is null)
                    return Result<StudentAccountResultDto>.Fail(
                        ApiResources.InputError, (int)HttpStatusCode.BadRequest);

                var user = await _userManager.Users
                    .Include(u => u.StudentProfile)
                        .ThenInclude(s => s.UserDevice)
                    .Include(u => u.StudentProfile)
                        .ThenInclude(s => s.City)
                        .ThenInclude(c => c.Country)
                    .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone);

                if (user == null || user.IsDeleted)
                    return Result<StudentAccountResultDto>.Fail(
                            ApiResources.InvalidUserOrPass, (int)HttpStatusCode.BadRequest);

                bool isCorrectPassword = await _userManager.CheckPasswordAsync(user, loginStudentDto.Password);

                if (!isCorrectPassword)
                    return Result<StudentAccountResultDto>.Fail(
                        ApiResources.InvalidUserOrPass, (int)HttpStatusCode.BadRequest);

                if (!user.IsActive)
                    return Result<StudentAccountResultDto>.Fail(
                        ApiResources.UserDisabled, (int)HttpStatusCode.Unauthorized);

                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Count != 1 || roles[0] != RoleNames.Student)
                    return Result<StudentAccountResultDto>.Fail(
                       ApiResources.WrongAccountTypeLogin, (int)HttpStatusCode.BadRequest);

                var studentProfile = user.StudentProfile;

                if (studentProfile == null)
                    return Result<StudentAccountResultDto>.Fail(
                        ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                var newLocation = new Location
                {
                    StudentProfileId = studentProfile.Id,
                    Longitude = loginStudentDto.Longitude,
                    Latitude = loginStudentDto.Latitude,
                };

                await _dbContext.Locations.AddAsync(newLocation);

                if (studentProfile.UserDevice is null)
                {
                    studentProfile.UserDevice = new UserDevice
                    {
                        StudentProfileId = studentProfile.Id,
                        DeviceGUID = loginStudentDto.DeviceGUID,
                        FCMToken = loginStudentDto.FCMToken,
                        LastLogin = DateTime.UtcNow,
                    };
                }
                else
                {
                    studentProfile.UserDevice.DeviceGUID = loginStudentDto.DeviceGUID;
                    studentProfile.UserDevice.FCMToken = loginStudentDto.FCMToken;
                    studentProfile.UserDevice.LastLogin = DateTime.UtcNow;
                }

                var studentProfileDto = _mapper.Map<StudentProfileDto>(studentProfile);

                await _notificationService
                     .SubscribeStudentToAllTopicAsync(loginStudentDto.FCMToken);

                await _userManager.UpdateSecurityStampAsync(user);

                var accessTokenDto = await _jwtService.GenerateAccessToken(user);

                var refreshTokenDto = _jwtService.GenerateRefreshToken();

                user.RefreshToken = refreshTokenDto.RefreshToken;
                user.RefreshTokenExpiryTime = refreshTokenDto.Expires;

                await _dbContext.SaveChangesAsync();

                return Result<StudentAccountResultDto>.Success(
                      new StudentAccountResultDto(
                          studentProfileDto,
                          accessTokenDto,
                          refreshTokenDto,
                          user.PhoneNumberConfirmed),
                      statusCode: user.PhoneNumberConfirmed ?
                      (int)HttpStatusCode.OK :
                      (int)HttpStatusCode.Forbidden);
            }
            catch
            {
                return Result<StudentAccountResultDto>.Fail(
                        ApiResources.InternalServerError, (int)HttpStatusCode.InternalServerError);
            }
        }

        public async Task<Result<string>> LogoutAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return Result<string>.Fail(
                        ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            var studentProfileResult = await _studentProfileService.GetByUserIdAsync(user.Id);

            if (!studentProfileResult.Succeeded)
                return Result<string>.Fail(
                    ApiResources.InternalServerError, (int)HttpStatusCode.InternalServerError);

            if (studentProfileResult.Data!.UserDevice is not null)
            {
                var deleteUserDeviceResult = await _userDeviceService
                    .DeleteAsync(studentProfileResult.Data.UserDevice.Id);

                if (!deleteUserDeviceResult.Succeeded)
                    return Result<string>.Fail(
                        deleteUserDeviceResult.Errors, deleteUserDeviceResult.StatusCode);
            }

            await _userManager.UpdateSecurityStampAsync(user);

            return Result<string>.Success(ApiResources.OperationSuccess);
        }

        public async Task<Result<TokenResponseDto>> RefreshAccessTokenAsync(TokenRequestDto tokenRequestDto)
        {

            var principal = _jwtService.GetPrincipalFromExpiredToken(tokenRequestDto.AccessToken);

            var userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Result<TokenResponseDto>.Fail(
                     ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            var user = await _dbContext.Users
                .Include(u => u.StudentProfile)
                .ThenInclude(sp => sp.UserDevice)
                .FirstOrDefaultAsync(u => u.Id == int.Parse(userId));

            if (user == null || user.IsDeleted)
                return Result<TokenResponseDto>.Fail(
                    ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            if (!user.IsActive)
                return Result<TokenResponseDto>.Fail(
                    ApiResources.UserDisabled, (int)HttpStatusCode.Unauthorized);


            if (user.RefreshToken != tokenRequestDto.RefreshToken
                || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return Result<TokenResponseDto>.Fail(
                  ApiResources.InvalidRefreshToken, (int)HttpStatusCode.Unauthorized);
            }

            await _userManager.UpdateSecurityStampAsync(user);

            var newAccessToken = await _jwtService.GenerateAccessToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken.RefreshToken;
            user.RefreshTokenExpiryTime = newRefreshToken.Expires;

            await _userManager.UpdateAsync(user);

            return Result<TokenResponseDto>.Success(
                new TokenResponseDto(newAccessToken, newRefreshToken));
        }

        public async Task<Result<StudentProfileDto>> GetStudentAccountByUserIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || user.IsDeleted)
                return Result<StudentProfileDto>.Fail(
                        ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            if (!user.IsActive)
                return Result<StudentProfileDto>.Fail(
                    ApiResources.UserDisabled, (int)HttpStatusCode.Unauthorized);

            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Contains(RoleNames.Student))
                return Result<StudentProfileDto>.Fail(
                   ApiResources.WrongAccountTypeLogin, (int)HttpStatusCode.BadRequest);

            if (!user.PhoneNumberConfirmed)
                return Result<StudentProfileDto>.Fail(
                   ApiResources.ConfirmPhoneFirst, (int)HttpStatusCode.BadRequest);

            var studentProfileResult = await _studentProfileService.GetByUserIdAsync(user.Id);

            if (!studentProfileResult.Succeeded)
                return Result<StudentProfileDto>.Fail(
                    ApiResources.InternalServerError, (int)HttpStatusCode.InternalServerError);

            return Result<StudentProfileDto>.Success(studentProfileResult.Data!);
        }

        public async Task<Result<StudentProfileDto>> UpdateStudentProfileAsync(UpdateStudentProfileDto updateProfileDto, string userId)
        {
            using var transaction = _dbContext.Database.BeginTransaction();

            try
            {
                int parsedUserId = int.Parse(userId);

                var user = await _userManager.Users
                    .Include(u => u.StudentProfile)
                        .ThenInclude(s => s.City)
                        .ThenInclude(c => c.Country)
                    .FirstOrDefaultAsync(u => u.Id == parsedUserId);

                if (user == null || user.IsDeleted || user.StudentProfile == null)
                    return Result<StudentProfileDto>.Fail(
                        ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                if (!user.IsActive)
                    return Result<StudentProfileDto>.Fail(
                        ApiResources.UserDisabled, (int)HttpStatusCode.Unauthorized);

                if (updateProfileDto.FullName != null)
                {
                    user.FullName = updateProfileDto.FullName;
                }

                if (updateProfileDto.Gender != null)
                {
                    user.Gender = (Gender)updateProfileDto.Gender;
                }

                _mapper.Map(updateProfileDto, user.StudentProfile);

                City? city = updateProfileDto.CityId != null
                    ? await _dbContext.Cities.FindAsync(updateProfileDto.CityId.Value)
                    : null;

                user.StudentProfile.CityId = city?.Id;

                _dbContext.StudentProfiles.Update(user.StudentProfile);

                await _userManager.UpdateAsync(user);
                await _dbContext.SaveChangesAsync();

                var studentProfileDto = _mapper.Map<StudentProfileDto>(user.StudentProfile);

                studentProfileDto.PhoneNumber = user.PhoneNumber!;
                studentProfileDto.PhoneNumberConfirmed = user.PhoneNumberConfirmed;
                studentProfileDto.FullName = user.FullName;
                studentProfileDto.Gender = user.Gender;
                studentProfileDto.ProfilePhotoPath = user.ProfilePhotoPath;

                await transaction.CommitAsync();

                return Result<StudentProfileDto>.Success(studentProfileDto);
            }
            catch
            {
                await transaction.RollbackAsync();

                return Result<StudentProfileDto>.Fail(
                        ApiResources.InternalServerError, (int)HttpStatusCode.InternalServerError);
            }
        }

        public async Task<Result<string>> UpdateProfilePhotoAsync(string userId, IFormFile file)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || user.IsDeleted)
                return Result<string>.Fail(
                    ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            if (!user.IsActive)
                return Result<string>.Fail(
                    ApiResources.UserDisabled, (int)HttpStatusCode.Unauthorized);

            string relativePath = await _fileService
                .SaveFileAsync(file, "user_profile_photos", userId);

            if (user.ProfilePhotoPath != null)
            {
                _fileService.DeleteFile(user.ProfilePhotoPath);
            }

            user.ProfilePhotoPath = relativePath;

            await _userManager.UpdateAsync(user);

            return Result<string>.Success(relativePath);
        }

        public async Task<Result<string>> DeleteAccountAsync(string userId)
        {
            try
            {
                int parsedUserId = int.Parse(userId);

                var user = await _userManager.Users
                    .IgnoreQueryFilters()
                    .Include(u => u.StudentProfile)
                        .ThenInclude(sp => sp.UserDevice)
                    .Include(u => u.StudentProfile)
                        .ThenInclude(sp => sp.Locations)
                    .Include(u => u.StudentProfile)
                        .ThenInclude(sp => sp.Subscriptions)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(u => u.Id == parsedUserId);

                if (user == null || user.IsDeleted)
                    return Result<string>.Fail(
                        ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

                user.IsActive = false;
                user.IsDeleted = true;
                user.DateDeleted = DateTime.UtcNow;
                user.PhoneNumberConfirmed = false;

                if (user.ProfilePhotoPath != null)
                {
                    _fileService.DeleteFile(user.ProfilePhotoPath);

                    user.ProfilePhotoPath = null;
                }

                if (user.StudentProfile != null)
                {
                    user.StudentProfile.IsDeleted = true;
                    user.StudentProfile.DateDeleted = DateTime.UtcNow;

                    if (user.StudentProfile.UserDevice != null)
                    {
                        _dbContext.UserDevices.Remove(user.StudentProfile.UserDevice);
                    }

                    _dbContext.Locations.RemoveRange(user.StudentProfile.Locations ?? []);

                    // Soft delete student subscriptions
                    foreach (var sub in user.StudentProfile.Subscriptions ?? Enumerable.Empty<Subscription>())
                    {
                        sub.IsDeleted = true;
                        sub.DateDeleted = DateTime.UtcNow;

                        sub.ExpiryDate = DateTime.UtcNow;
                        sub.SubscriptionStatus = SubscriptionStatus.Expired;
                    }
                }

                await _userManager.UpdateSecurityStampAsync(user);

                await _dbContext.SaveChangesAsync();

                return Result<string>.Success(ApiResources.YourAccountDeleted);
            }
            catch
            {
                return Result<string>.Fail(
                        ApiResources.InternalServerError, (int)HttpStatusCode.InternalServerError);
            }
        }

        public async Task<Result<TokenResponseDto>> ChangePasswordAsync(string userId, ChangePasswordRequestDto changePasswordDto)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || user.IsDeleted)
                return Result<TokenResponseDto>.Fail(
                    ApiResources.UserNotFound, (int)HttpStatusCode.NotFound);

            if (!user.IsActive)
                return Result<TokenResponseDto>.Fail(
                    ApiResources.UserDisabled, (int)HttpStatusCode.Unauthorized);

            // Check if the new password is valid
            var passwordValidators = _userManager.PasswordValidators;

            foreach (var validator in passwordValidators)
            {
                var result = await validator
                    .ValidateAsync(_userManager, user, changePasswordDto.NewPassword);

                if (!result.Succeeded)
                {
                    var errorMessages = result.Errors.Select(e => e.Description).ToList();

                    return Result<TokenResponseDto>.Fail(
                        errorMessages, (int)HttpStatusCode.BadRequest);
                }
            }

            var changePasswordResult = await _userManager.ChangePasswordAsync(
                    user,
                    changePasswordDto.CurrentPassword,
                    changePasswordDto.NewPassword);

            if (!changePasswordResult.Succeeded)
            {
                var errorMessages = changePasswordResult
                    .Errors.Select(e => e.Description).ToList();

                return Result<TokenResponseDto>.Fail(errorMessages,
                    (int)HttpStatusCode.BadRequest);
            }

            await _userManager.UpdateSecurityStampAsync(user);

            var newAccessToken = await _jwtService.GenerateAccessToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken.RefreshToken;
            user.RefreshTokenExpiryTime = newRefreshToken.Expires;

            await _userManager.UpdateAsync(user);

            return Result<TokenResponseDto>.Success(
                new TokenResponseDto(newAccessToken, newRefreshToken));
        }

        private string GetRandomCode()
        {
            return _otpService.GenerateOtpCode();
        }
    }
}
