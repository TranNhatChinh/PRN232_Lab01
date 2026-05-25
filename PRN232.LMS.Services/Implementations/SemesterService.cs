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
    public class SemesterService : ISemesterService
    {
        private readonly ISemesterRepository _repo;
        public SemesterService(ISemesterRepository repo) => _repo = repo;

        public async Task<SemesterDetailResponse> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            var response = MapToDetailResponse(MapToBusiness(entity));
            response.Courses = entity.Courses?
                .Select(MapCourseToResponse)
                .ToList() ?? new();
            return response;
        }

        public async Task<PagedResponse<SemesterResponse>> GetListAsync(string search, string sort, int page, int size, int? studentId = null)
        {
            var (items, total) = await _repo.GetListAsync(search, sort, page, size, studentId);
            return new PagedResponse<SemesterResponse>
            {
                Items = items.Select(e => MapToResponse(MapToBusiness(e))).ToList(),
                Pagination = new PaginationMeta { Page = page, PageSize = size, TotalItems = total }
            };
        }

        public async Task<SemesterResponse> CreateAsync(SemesterRequest request)
        {
            var entity = new Semester
            {
                SemesterName = request.SemesterName,
                StartDate    = request.StartDate,
                EndDate      = request.EndDate
            };
            var created = await _repo.CreateAsync(entity);
            return MapToResponse(MapToBusiness(created));
        }

        public async Task<SemesterResponse> UpdateAsync(int id, SemesterRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            entity.SemesterName = request.SemesterName;
            entity.StartDate    = request.StartDate;
            entity.EndDate      = request.EndDate;
            var updated = await _repo.UpdateAsync(entity);
            return MapToResponse(MapToBusiness(updated));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repo.DeleteAsync(id);

        private SemesterBusiness MapToBusiness(Semester e) => new()
        {
            SemesterId   = e.SemesterId,
            SemesterName = e.SemesterName,
            StartDate    = e.StartDate,
            EndDate      = e.EndDate,
            CourseCount  = e.Courses?.Count ?? 0
        };

        private SemesterResponse MapToResponse(SemesterBusiness b) => new()
        {
            SemesterId   = b.SemesterId,
            SemesterName = b.SemesterName,
            StartDate    = b.StartDate.ToString("dd/MM/yyyy"),
            EndDate      = b.EndDate.ToString("dd/MM/yyyy"),
            CourseCount  = b.CourseCount
        };

        private SemesterDetailResponse MapToDetailResponse(SemesterBusiness b) => new()
        {
            SemesterId   = b.SemesterId,
            SemesterName = b.SemesterName,
            StartDate    = b.StartDate.ToString("dd/MM/yyyy"),
            EndDate      = b.EndDate.ToString("dd/MM/yyyy"),
            CourseCount  = b.CourseCount
        };

        private CourseResponse MapCourseToResponse(Course e) => new()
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
    }
}
