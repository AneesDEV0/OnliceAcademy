using Data.Enums;
using Infrastructre.Constants;
using Infrastructre.MvcResources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructre.Dtos.ApplicationUser
{
	public class MyProfileDto
	{
		[Display(Name = "Id", ResourceType = typeof(Global))]
		[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
		public string Id { get; set; }

		[Display(Name = "Name", ResourceType = typeof(Global))]
		[StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
		[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
		public string FullName { get; set; }

		[Display(Name = "UserName", ResourceType = typeof(Global))]
		[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        [StringLength(ApplicationConstant.MaxStringName, MinimumLength = ApplicationConstant.MinStringName, ErrorMessageResourceName = "StringLengthValidation", ErrorMessageResourceType = typeof(Global))]
        public string UserName { get; set; }

		[Display(Name = "Gender", ResourceType = typeof(Global))]
		[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
		public Gender Gender { get; set; }

        [Display(Name = "Image", ResourceType = typeof(Global))]
        public string? ProfilePhotoPath { get; set; }
	}
}
