
using System.ComponentModel.DataAnnotations;

namespace Data.Enums
{
    public enum ContentType
    {
        [Display(Name = "درس")]
        Lecture = 1,

        [Display(Name = "امتحان")]
        Exam = 2,
    }
}
