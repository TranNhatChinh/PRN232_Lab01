using System;
using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.Models.RequestModels
{
    public class EnrollmentRequest
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; }

        [Required]
        [RegularExpression("^(active|inactive|pending)$", ErrorMessage = "Status must be active, inactive, or pending")]
        public string Status { get; set; }
    }
}
