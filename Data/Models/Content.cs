
using Data.Enums;

namespace Data.Models
{
    public class Content : BaseModel
    {
        public string Title { get; set; }

        public string? Description { get; set; }

        public string? ContentUrl { get; set; }

        public string? FilePath { get; set; }

        public int ModuleId { get; set; }
        public Module Module { get; set; }

        public ContentType ContentType { get; set; }

        public ContentReleasePhase ContentReleasePhase { get; set; }

        public bool IsFree { get; set; } = false;

        public ICollection<StudentContentProgress> StudentContentProgresses { get; set; }
    }
}
