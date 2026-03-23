using Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class WithdrawalRequest : BaseModel
    {
        public int TeacherProfileId { get; set; }
        public TeacherProfile TeacherProfile { get; set; }

        public decimal Amount { get; set; }
        public WalletTransactionStatus Status { get; set; } = WalletTransactionStatus.Pending;

        public string? AdminNote { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedDate { get; set; }
    }
}
