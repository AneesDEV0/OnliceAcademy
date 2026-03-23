using Data.Enums;
using Infrastructre.Dtos.GeneralMvcDto;
using Infrastructre.Dtos.Module;

namespace Infrastructre.Dtos.Content
{
    public class ContentDto : SearchDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public string? ContentUrl { get; set; }

        public string? FilePath { get; set; }

        public int? CourseId { get; set; } // Just Filter on the Course

        public int? ModuleId { get; set; }

        public ModuleDto Module { get; set; } 

        public ContentType? ContentType { get; set; }

        public ContentReleasePhase ContentReleasePhase { get; set; }

        public bool? IsFree { get; set; }

        public bool? IsCompleted { get; set; }

        public DateTime DateCreated { get; set; }
    }
}
