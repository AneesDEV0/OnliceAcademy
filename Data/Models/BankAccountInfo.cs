
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Data.Models
{
    public class BankAccountInfo
    {
        [Key, Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        public string BankName { get; set; }

        public string AccountNumber { get; set; }

        public string AccountHolderName { get; set; }

        public string AccountPhoneNumber { get; set; }

        public string IBAN { get; set; }
        public bool IsPaymentEnabled { get; set; }
    }
}
