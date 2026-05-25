using System;

namespace PRN232.LMS.Services.Models.BusinessModels
{
    public class SemesterBusiness
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CourseCount { get; set; }
    }
}
