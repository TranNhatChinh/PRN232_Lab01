using System;
using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.Models.RequestModels
{
    public class SemesterRequest
    {
        [Required(ErrorMessage = "SemesterName is required")]
        [MaxLength(100)]
        public string SemesterName { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
    }
}
