
namespace Infrastructre.Dtos.Module
{
    public class LightModuleDto
    {
        public int Id { get; set; }

        public string ModuleTitle { get; set; }

        public int ModuleOrder { get; set; }

        public bool IsActive { get; set; }
        public int? CourseId { get; set; }
    }
}
