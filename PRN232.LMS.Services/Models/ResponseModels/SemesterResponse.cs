namespace PRN232.LMS.Services.Models.ResponseModels
{
    public class SemesterResponse
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int CourseCount { get; set; }
    }
}
