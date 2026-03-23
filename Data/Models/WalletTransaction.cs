using Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class WalletTransaction : BaseModel
    {

        public int WalletId { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime Date { get; set; } = DateTime.UtcNow;

        public WalletTransactionType Type { get; set; } // Deposit, Withdrawal

        public WalletTransactionStatus Status { get; set; } // Pending, Completed, Rejected

        public virtual Wallet Wallet { get; set; }
    }
}
