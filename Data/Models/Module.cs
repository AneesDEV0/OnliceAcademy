
namespace Data.Models
{
    public class Module : BaseModel
    {
        public string ModuleTitle { get; set; }

        public int ModuleOrder { get; set; }

        public bool IsActive { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public ICollection<Content> Contents { get; set; }
    }
}
