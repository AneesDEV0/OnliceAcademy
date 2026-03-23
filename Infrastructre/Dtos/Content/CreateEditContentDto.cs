using Data.Enums;
using Infrastructre.Dtos.Course;
using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Content
{
	public class CreateEditContentDto
	{
		[Display(Name = "Id", ResourceType = typeof(Global))]
		[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
		public int Id { get; set; }

		[Display(Name = "Title", ResourceType = typeof(Global))]
		[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
		public string Title { get; set; }

        [Display(Name = "IsFreeContent", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public bool IsFree { get; set; }

        [Display(Name = "Link", ResourceType = typeof(Global))]
		public string? ContentUrl { get; set; }

		[Display(Name = "File", ResourceType = typeof(Global))]
		public string? FilePath { get; set; }

		[Display(Name = "Module", ResourceType = typeof(Global))]
		[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
		public int? ModuleId { get; set; }

		[Display(Name = "ContentType", ResourceType = typeof(Global))]
		[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
		public ContentType? ContentType { get; set; }

		[Display(Name = "Course", ResourceType = typeof(Global))]
		[Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
		public int? CourseId { get; set; }
		public CourseDto? Course { get; set; }


    }
}
