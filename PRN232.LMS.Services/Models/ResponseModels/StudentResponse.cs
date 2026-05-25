namespace PRN232.LMS.Services.Models.ResponseModels
{
    public class StudentResponse
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string DateOfBirth { get; set; }
        public int Age { get; set; }
        public int EnrollmentCount { get; set; }
    }
}
