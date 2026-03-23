
using System.ComponentModel.DataAnnotations;

namespace Data.Enums
{
    public enum Gender
    {
        [Display(Name = "ذكر")]
        Male = 0,

        [Display(Name = "أنثى")]
        Female = 1
    }
}
