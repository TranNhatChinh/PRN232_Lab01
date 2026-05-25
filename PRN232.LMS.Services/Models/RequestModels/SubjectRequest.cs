using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.Services.Models.RequestModels
{
    public class SubjectRequest
    {
        [Required(ErrorMessage = "SubjectCode is required")]
        [MaxLength(20)]
        public string SubjectCode { get; set; }

        [Required(ErrorMessage = "SubjectName is required")]
        [MaxLength(200)]
        public string SubjectName { get; set; }

        [Required]
        [Range(1, 10)]
        public int Credit { get; set; }
    }
}
