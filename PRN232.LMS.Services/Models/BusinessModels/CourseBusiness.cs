namespace PRN232.LMS.Services.Models.BusinessModels
{
    public class CourseBusiness
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int SemesterId { get; set; }
        public string SemesterName { get; set; }
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public int EnrollmentCount { get; set; }
    }
}
