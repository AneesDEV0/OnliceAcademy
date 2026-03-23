
namespace Data.Models
{
    public class Category : BaseModel
    {
        public string Name { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}
