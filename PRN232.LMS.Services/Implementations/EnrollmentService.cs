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
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repo;
        public EnrollmentService(IEnrollmentRepository repo) => _repo = repo;

        public async Task<EnrollmentResponse> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            return MapToResponse(MapToBusiness(entity));
        }

        public async Task<PagedResponse<EnrollmentResponse>> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? courseId = null,
            int? studentId = null,
            int? subjectId = null,
            string status = null)
        {
            var (items, total) = await _repo.GetListAsync(search, sort, page, size, semesterId, courseId, studentId, subjectId, status);
            return new PagedResponse<EnrollmentResponse>
            {
                Items = items.Select(e => MapToResponse(MapToBusiness(e))).ToList(),
                Pagination = new PaginationMeta { Page = page, PageSize = size, TotalItems = total }
            };
        }

        public async Task<EnrollmentResponse> CreateAsync(EnrollmentRequest request)
        {
            var entity = new Enrollment
            {
                StudentId  = request.StudentId,
                CourseId   = request.CourseId,
                EnrollDate = request.EnrollDate,
                Status     = request.Status
            };
            var created = await _repo.CreateAsync(entity);
            return MapToResponse(MapToBusiness(created));
        }

        public async Task<EnrollmentResponse> UpdateAsync(int id, EnrollmentRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            entity.StudentId  = request.StudentId;
            entity.CourseId   = request.CourseId;
            entity.EnrollDate = request.EnrollDate;
            entity.Status     = request.Status;
            var updated = await _repo.UpdateAsync(entity);
            return MapToResponse(MapToBusiness(updated));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repo.DeleteAsync(id);

        private EnrollmentBusiness MapToBusiness(Enrollment e) => new()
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
            EnrollDate   = e.EnrollDate,
            Status       = e.Status
        };

        private EnrollmentResponse MapToResponse(EnrollmentBusiness b) => new()
        {
            EnrollmentId = b.EnrollmentId,
            StudentId    = b.StudentId,
            StudentName  = b.StudentName,
            CourseId     = b.CourseId,
            CourseName   = b.CourseName,
            SemesterId   = b.SemesterId,
            SemesterName = b.SemesterName,
            SubjectId    = b.SubjectId,
            SubjectCode  = b.SubjectCode,
            SubjectName  = b.SubjectName,
            EnrollDate   = b.EnrollDate.ToString("dd/MM/yyyy"),
            Status       = b.Status
        };
    }
}
