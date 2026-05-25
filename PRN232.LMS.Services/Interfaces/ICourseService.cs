using System.Threading.Tasks;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ICourseService
    {
        Task<CourseDetailResponse> GetByIdAsync(int id);
        Task<PagedResponse<CourseResponse>> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? subjectId = null,
            int? studentId = null);
        Task<CourseResponse> CreateAsync(CourseRequest request);
        Task<CourseResponse> UpdateAsync(int id, CourseRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
