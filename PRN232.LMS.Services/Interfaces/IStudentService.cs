using System.Threading.Tasks;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IStudentService
    {
        Task<StudentDetailResponse> GetByIdAsync(int id);
        Task<PagedResponse<StudentResponse>> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? courseId = null,
            int? subjectId = null);
        Task<StudentResponse> CreateAsync(StudentRequest request);
        Task<StudentResponse> UpdateAsync(int id, StudentRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
