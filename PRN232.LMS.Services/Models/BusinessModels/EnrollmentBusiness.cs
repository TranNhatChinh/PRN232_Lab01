using System;

namespace PRN232.LMS.Services.Models.BusinessModels
{
    public class EnrollmentBusiness
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int SemesterId { get; set; }
        public string SemesterName { get; set; }
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public DateTime EnrollDate { get; set; }
        public string Status { get; set; }
    }
}
