using System.Collections.Generic;

namespace PRN232.LMS.Services.Models.ResponseModels
{
    public class StudentDetailResponse : StudentResponse
    {
        public List<EnrollmentResponse> Enrollments { get; set; }
    }
}
