using System;
using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.Models.RequestModels
{
    public class StudentRequest
    {
        [Required(ErrorMessage = "FullName is required")]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }
    }
}
