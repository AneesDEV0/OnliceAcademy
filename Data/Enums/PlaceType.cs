
using System.ComponentModel.DataAnnotations;

namespace Data.Enums
{
    public enum PlaceType
    {
        [Display(Name = "دولة")]
        Country = 1,

        [Display(Name = "مدينة")]
        City = 2
    }
}
