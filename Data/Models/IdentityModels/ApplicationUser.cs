using Data.Enums;
using Microsoft.AspNetCore.Identity;

namespace Data.Models.IdentityModels
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string FullName { get; set; } = string.Empty;

        public Gender? Gender { get; set; }

        public string? ProfilePhotoPath { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;
        public DateTime? DateDeleted { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public int? StudentProfileId { get; set; }
        public StudentProfile? StudentProfile { get; set; }

        public int? TeacherProfileId { get; set; }
        public TeacherProfile? TeacherProfile { get; set; }
    }
}
