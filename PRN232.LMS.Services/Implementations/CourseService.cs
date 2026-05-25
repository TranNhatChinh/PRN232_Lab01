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
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;
        public CourseService(ICourseRepository repo) => _repo = repo;

        public async Task<CourseDetailResponse> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            var response = MapToDetailResponse(MapToBusiness(entity));
            response.Enrollments = entity.Enrollments?
                .Select(MapEnrollmentToResponse)
                .ToList() ?? new();
            return response;
        }

        public async Task<PagedResponse<CourseResponse>> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? subjectId = null,
            int? studentId = null)
        {
            var (items, total) = await _repo.GetListAsync(search, sort, page, size, semesterId, subjectId, studentId);
            return new PagedResponse<CourseResponse>
            {
                Items = items.Select(e => MapToResponse(MapToBusiness(e))).ToList(),
                Pagination = new PaginationMeta { Page = page, PageSize = size, TotalItems = total }
            };
        }

        public async Task<CourseResponse> CreateAsync(CourseRequest request)
        {
            var entity = new Course
            {
                CourseName = request.CourseName,
                SemesterId = request.SemesterId,
                SubjectId = request.SubjectId
            };
            var created = await _repo.CreateAsync(entity);
            return MapToResponse(MapToBusiness(created));
        }

        public async Task<CourseResponse> UpdateAsync(int id, CourseRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            entity.CourseName = request.CourseName;
            entity.SemesterId = request.SemesterId;
            entity.SubjectId = request.SubjectId;
            var updated = await _repo.UpdateAsync(entity);
            return MapToResponse(MapToBusiness(updated));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repo.DeleteAsync(id);

        private CourseBusiness MapToBusiness(Course e) => new()
        {
            CourseId        = e.CourseId,
            CourseName      = e.CourseName,
            SemesterId      = e.SemesterId,
            SemesterName    = e.Semester?.SemesterName,
            SubjectId       = e.SubjectId,
            SubjectCode     = e.Subject?.SubjectCode,
            SubjectName     = e.Subject?.SubjectName,
            EnrollmentCount = e.Enrollments?.Count ?? 0
        };

        private CourseResponse MapToResponse(CourseBusiness b) => new()
        {
            CourseId        = b.CourseId,
            CourseName      = b.CourseName,
            SemesterId      = b.SemesterId,
            SemesterName    = b.SemesterName,
            SubjectId       = b.SubjectId,
            SubjectCode     = b.SubjectCode,
            SubjectName     = b.SubjectName,
            EnrollmentCount = b.EnrollmentCount
        };

        private CourseDetailResponse MapToDetailResponse(CourseBusiness b) => new()
        {
            CourseId        = b.CourseId,
            CourseName      = b.CourseName,
            SemesterId      = b.SemesterId,
            SemesterName    = b.SemesterName,
            SubjectId       = b.SubjectId,
            SubjectCode     = b.SubjectCode,
            SubjectName     = b.SubjectName,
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
