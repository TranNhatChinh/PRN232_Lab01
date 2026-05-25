using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.Models.RequestModels
{
    public class CourseRequest
    {
        [Required(ErrorMessage = "CourseName is required")]
        [MaxLength(200)]
        public string CourseName { get; set; }

        [Required]
        public int SemesterId { get; set; }

        [Required]
        public int SubjectId { get; set; }
    }
}
