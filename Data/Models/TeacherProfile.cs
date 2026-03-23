using Data.Models.IdentityModels;

namespace Data.Models
{
    public class TeacherProfile : BaseModel
    {
        public int ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public string? Bio { get; set; }          
        public string? Qualification { get; set; }       
        public string? Specialization { get; set; }      
        public string? ExperienceYears { get; set; }     
        public string? SchoolName { get; set; }        
        public string? WhatsAppLink { get; set; }        
        public string? PhotoPath { get; set; }      
        public string? ResumeFilePath { get; set; }

        // هل المعلم موثق؟
        public bool IsVerified { get; set; } = false;

        // تاريخ التوثيق
        public DateTime? VerifiedAt { get; set; }
        public int? CityId { get; set; }          
        public City? City { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();

        public ICollection<AppNotification> AppNotifications { get; set; } = new List<AppNotification>();
        public Wallet? Wallet { get; set; }
         public ICollection<WithdrawalRequest> WithdrawalRequests { get; set; } = new List<WithdrawalRequest>();
    }
}