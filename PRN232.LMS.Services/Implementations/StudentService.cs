using System.Linq;
using System.Threading.Tasks;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.BusinessModels;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        public StudentService(IStudentRepository repo) => _repo = repo;

        public async Task<StudentDetailResponse> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            var response = MapToDetailResponse(MapToBusiness(entity));
            response.Enrollments = entity.Enrollments?
                .Select(MapEnrollmentToResponse)
                .ToList() ?? new();
            return response;
        }

        public async Task<PagedResponse<StudentResponse>> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? courseId = null,
            int? subjectId = null)
        {
            var (items, total) = await _repo.GetListAsync(search, sort, page, size, semesterId, courseId, subjectId);
            return new PagedResponse<StudentResponse>
            {
                Items = items.Select(e => MapToResponse(MapToBusiness(e))).ToList(),
                Pagination = new PaginationMeta { Page = page, PageSize = size, TotalItems = total }
            };
        }

        public async Task<StudentResponse> CreateAsync(StudentRequest request)
        {
            var entity = new Student
            {
                FullName    = request.FullName,
                Email       = request.Email,
                DateOfBirth = request.DateOfBirth
            };
            var created = await _repo.CreateAsync(entity);
            return MapToResponse(MapToBusiness(created));
        }

        public async Task<StudentResponse> UpdateAsync(int id, StudentRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            entity.FullName    = request.FullName;
            entity.Email       = request.Email;
            entity.DateOfBirth = request.DateOfBirth;
            var updated = await _repo.UpdateAsync(entity);
            return MapToResponse(MapToBusiness(updated));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repo.DeleteAsync(id);

        private StudentBusiness MapToBusiness(Student e) => new()
        {
            StudentId       = e.StudentId,
            FullName        = e.FullName,
            Email           = e.Email,
            DateOfBirth     = e.DateOfBirth,
            EnrollmentCount = e.Enrollments?.Count ?? 0
        };

        private StudentResponse MapToResponse(StudentBusiness b) => new()
        {
            StudentId       = b.StudentId,
            FullName        = b.FullName,
            Email           = b.Email,
            DateOfBirth     = b.DateOfBirth.ToString("dd/MM/yyyy"),
            Age             = b.Age,
            EnrollmentCount = b.EnrollmentCount
        };

        private StudentDetailResponse MapToDetailResponse(StudentBusiness b) => new()
        {
            StudentId       = b.StudentId,
            FullName        = b.FullName,
            Email           = b.Email,
            DateOfBirth     = b.DateOfBirth.ToString("dd/MM/yyyy"),
            Age             = b.Age,
            EnrollmentCount = b.EnrollmentCount
        };

        private EnrollmentResponse MapEnrollmentToResponse(Enrollment e) => new()
        {
            EnrollmentId = e.EnrollmentId,
            StudentId    = e.StudentId,
            StudentName  = e.Student?.FullName,
            CourseId     = e.CourseId,
            CourseName   = e.Course?.CourseName,
            SemesterId   = e.Course?.SemesterId ?? 0,
            SemesterName = e.Course?.Semester?.SemesterName,
            SubjectId    = e.Course?.SubjectId ?? 0,
            SubjectCode  = e.Course?.Subject?.SubjectCode,
            SubjectName  = e.Course?.Subject?.SubjectName,
            EnrollDate   = e.EnrollDate.ToString("dd/MM/yyyy"),
            Status       = e.Status
        };
    }
}
