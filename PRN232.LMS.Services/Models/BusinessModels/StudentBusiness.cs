using System;

namespace PRN232.LMS.Services.Models.BusinessModels
{
    public class StudentBusiness
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int EnrollmentCount { get; set; }

        public int Age => DateTime.Now.Year - DateOfBirth.Year;
        public bool IsEligible => EnrollmentCount < 10;
    }
}
