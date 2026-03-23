
namespace Data.Models
{
    public class StudentContentProgress
    {
        public int StudentProfileId { get; set; }
        public int ContentId { get; set; }

        public bool IsCompleted { get; set; }

        public StudentProfile StudentProfile { get; set; }
        public Content Content { get; set; }
    }
}
