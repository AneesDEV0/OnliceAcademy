
namespace Infrastructre.Dtos.BankAccountInfo
{
    public class BankAccountInfoDto
    {
        public string BankName { get; set; }

        public string AccountNumber { get; set; }

        public string AccountHolderName { get; set; }

        public string AccountPhoneNumber { get; set; }

        public string IBAN { get; set; }
        public bool IsPaymentEnabled { get; set; }
    }
}
