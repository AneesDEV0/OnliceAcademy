
using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.BankAccountInfo
{
    public class UpdateBankAccountInfoDto
    {
        [Display(Name = "BankName", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string BankName { get; set; }

        [Display(Name = "AccountNumber", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string AccountNumber { get; set; }

        [Display(Name = "AccountHolderName", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string AccountHolderName { get; set; }

        [Display(Name = "AccountPhoneNumber", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string AccountPhoneNumber { get; set; }

        [Display(Name = "IBAN", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string IBAN { get; set; }
        
        //[Display(Name = "EnablePayment", ResourceType = typeof(Global))]
        //[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        //public bool IsPaymentEnabled { get; set; }
    }
}
