using System.Threading.Tasks;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<EnrollmentResponse> GetByIdAsync(int id);
        Task<PagedResponse<EnrollmentResponse>> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? courseId = null,
            int? studentId = null,
            int? subjectId = null,
            string status = null);
        Task<EnrollmentResponse> CreateAsync(EnrollmentRequest request);
        Task<EnrollmentResponse> UpdateAsync(int id, EnrollmentRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
