using Data.Enums;
using Infrastructre.Constants;
using Infrastructre.MvcResources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Dtos.Place
{
    public class CreateEditPlaceDto
    {
        [Display(Name = "Id", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int Id { get; set; }

        [Display(Name = "Name", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
        public string Name { get; set; }
        
        [Display(Name = "AddressType", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public PlaceType? Type { get; set; }
        public int? CountryId { get; set; }
    }

}
