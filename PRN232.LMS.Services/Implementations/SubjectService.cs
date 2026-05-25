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
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _repo;
        public SubjectService(ISubjectRepository repo) => _repo = repo;

        public async Task<SubjectDetailResponse> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            var response = MapToDetailResponse(MapToBusiness(entity));
            response.Courses = entity.Courses?
                .Select(MapCourseToResponse)
                .ToList() ?? new();
            return response;
        }

        public async Task<PagedResponse<SubjectResponse>> GetListAsync(string search, string sort, int page, int size)
        {
            var (items, total) = await _repo.GetListAsync(search, sort, page, size);
            return new PagedResponse<SubjectResponse>
            {
                Items = items.Select(e => MapToResponse(MapToBusiness(e))).ToList(),
                Pagination = new PaginationMeta { Page = page, PageSize = size, TotalItems = total }
            };
        }

        public async Task<SubjectResponse> CreateAsync(SubjectRequest request)
        {
            var entity = new Subject
            {
                SubjectCode = request.SubjectCode,
                SubjectName = request.SubjectName,
                Credit      = request.Credit
            };
            var created = await _repo.CreateAsync(entity);
            return MapToResponse(MapToBusiness(created));
        }

        public async Task<SubjectResponse> UpdateAsync(int id, SubjectRequest request)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return null;
            entity.SubjectCode = request.SubjectCode;
            entity.SubjectName = request.SubjectName;
            entity.Credit      = request.Credit;
            var updated = await _repo.UpdateAsync(entity);
            return MapToResponse(MapToBusiness(updated));
        }

        public async Task<bool> DeleteAsync(int id)
            => await _repo.DeleteAsync(id);

        private SubjectBusiness MapToBusiness(Subject e) => new()
        {
            SubjectId   = e.SubjectId,
            SubjectCode = e.SubjectCode,
            SubjectName = e.SubjectName,
            Credit      = e.Credit
        };

        private SubjectResponse MapToResponse(SubjectBusiness b) => new()
        {
            SubjectId   = b.SubjectId,
            SubjectCode = b.SubjectCode,
            SubjectName = b.SubjectName,
            Credit      = b.Credit
        };

        private SubjectDetailResponse MapToDetailResponse(SubjectBusiness b) => new()
        {
            SubjectId   = b.SubjectId,
            SubjectCode = b.SubjectCode,
            SubjectName = b.SubjectName,
            Credit      = b.Credit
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
