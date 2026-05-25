using System.Collections.Generic;

namespace PRN232.LMS.Services.Models.ResponseModels
{
    public class SubjectDetailResponse : SubjectResponse
    {
        public List<CourseResponse> Courses { get; set; }
    }
}
