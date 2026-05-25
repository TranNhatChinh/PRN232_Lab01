using System.Collections.Generic;

namespace PRN232.LMS.Services.Models.ResponseModels
{
    public class SemesterDetailResponse : SemesterResponse
    {
        public List<CourseResponse> Courses { get; set; }
    }
}
