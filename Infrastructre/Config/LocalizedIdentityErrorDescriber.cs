
using Infrastructure.ApiResources;
using Microsoft.AspNetCore.Identity;

namespace Infrastructre.Config
{
    public class LocalizedIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DefaultError() => new()
        {
            Code = nameof(DefaultError),
            Description = ApiResources.Identity_DefaultError
        };

        public override IdentityError ConcurrencyFailure() => new()
        {
            Code = nameof(ConcurrencyFailure),
            Description = ApiResources.Identity_ConcurrencyFailure
        };

        public override IdentityError PasswordMismatch() => new()
        {
            Code = nameof(PasswordMismatch),
            Description = ApiResources.Identity_PasswordMismatch
        };

        public override IdentityError InvalidToken() => new()
        {
            Code = nameof(InvalidToken),
            Description = ApiResources.Identity_InvalidToken
        };

        public override IdentityError RecoveryCodeRedemptionFailed() => new()
        {
            Code = nameof(RecoveryCodeRedemptionFailed),
            Description = ApiResources.Identity_RecoveryCodeRedemptionFailed
        };

        public override IdentityError LoginAlreadyAssociated() => new()
        {
            Code = nameof(LoginAlreadyAssociated),
            Description = ApiResources.Identity_LoginAlreadyAssociated
        };

        public override IdentityError InvalidUserName(string? userName) => new()
        {
            Code = nameof(InvalidUserName),
            Description = string.Format(ApiResources.Identity_InvalidUserName, userName)
        };

        public override IdentityError InvalidEmail(string? email) => new()
        {
            Code = nameof(InvalidEmail),
            Description = string.Format(ApiResources.Identity_InvalidEmail, email)
        };

        public override IdentityError DuplicateUserName(string userName) => new()
        {
            Code = nameof(DuplicateUserName),
            Description = string.Format(ApiResources.Identity_DuplicateUserName, userName)
        };

        public override IdentityError DuplicateEmail(string email) => new()
        {
            Code = nameof(DuplicateEmail),
            Description = string.Format(ApiResources.Identity_DuplicateEmail, email)
        };

        public override IdentityError InvalidRoleName(string? role) => new()
        {
            Code = nameof(InvalidRoleName),
            Description = string.Format(ApiResources.Identity_InvalidRoleName, role)
        };

        public override IdentityError DuplicateRoleName(string role) => new()
        {
            Code = nameof(DuplicateRoleName),
            Description = string.Format(ApiResources.Identity_DuplicateRoleName, role)
        };

        public override IdentityError UserAlreadyHasPassword() => new()
        {
            Code = nameof(UserAlreadyHasPassword),
            Description = ApiResources.Identity_UserAlreadyHasPassword
        };

        public override IdentityError UserLockoutNotEnabled() => new()
        {
            Code = nameof(UserLockoutNotEnabled),
            Description = ApiResources.Identity_UserLockoutNotEnabled
        };

        public override IdentityError UserAlreadyInRole(string role) => new()
        {
            Code = nameof(UserAlreadyInRole),
            Description = string.Format(ApiResources.Identity_UserAlreadyInRole, role)
        };

        public override IdentityError UserNotInRole(string role) => new()
        {
            Code = nameof(UserNotInRole),
            Description = string.Format(ApiResources.Identity_UserNotInRole, role)
        };

        public override IdentityError PasswordTooShort(int length) => new()
        {
            Code = nameof(PasswordTooShort),
            Description = string.Format(ApiResources.Identity_PasswordTooShort, length)
        };

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => new()
        {
            Code = nameof(PasswordRequiresUniqueChars),
            Description = string.Format(ApiResources.Identity_PasswordRequiresUniqueChars, uniqueChars)
        };

        public override IdentityError PasswordRequiresNonAlphanumeric() => new()
        {
            Code = nameof(PasswordRequiresNonAlphanumeric),
            Description = ApiResources.Identity_PasswordRequiresNonAlphanumeric
        };

        public override IdentityError PasswordRequiresDigit() => new()
        {
            Code = nameof(PasswordRequiresDigit),
            Description = ApiResources.Identity_PasswordRequiresDigit
        };

        public override IdentityError PasswordRequiresLower() => new()
        {
            Code = nameof(PasswordRequiresLower),
            Description = ApiResources.Identity_PasswordRequiresLower
        };

        public override IdentityError PasswordRequiresUpper() => new()
        {
            Code = nameof(PasswordRequiresUpper),
            Description = ApiResources.Identity_PasswordRequiresUpper
        };
    }
}
