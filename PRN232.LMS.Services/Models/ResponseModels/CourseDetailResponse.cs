using System.Collections.Generic;

namespace PRN232.LMS.Services.Models.ResponseModels
{
    public class CourseDetailResponse : CourseResponse
    {
        public List<EnrollmentResponse> Enrollments { get; set; }
    }
}
