
using Infrastructre.Constants;
using Infrastructre.MvcResources;
using System.ComponentModel.DataAnnotations;

namespace Infrastructre.Dtos.Banners
{
    public class CreateEditBannerDto
    {
        [Display(Name = "Id", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public int Id { get; set; }

        [Display(Name = "Title", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string Title { get; set; }

        [Display(Name = "Description", ResourceType = typeof(Global))]
        public string? Description { get; set; }

        [Display(Name = "BannerImage", ResourceType = typeof(Global))]
        [Required(ErrorMessageResourceName = "Required", ErrorMessageResourceType = typeof(Global))]
        public string BannerImage { get; set; }

        [Display(Name = "Link", ResourceType = typeof(Global))]
        public string? OptionalLink { get; set; }

        public bool IsActive { get; set; }
    }
}
