using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class CourseReview : BaseModel
    {
      
        public int Rating { get; set; } // 1–5
        public string? Comment { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }

        public int StudentProfileId { get; set; }
        public StudentProfile StudentProfile { get; set; }

    }
}
