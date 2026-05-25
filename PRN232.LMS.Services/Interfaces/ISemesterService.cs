using System.Threading.Tasks;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ISemesterService
    {
        Task<SemesterDetailResponse> GetByIdAsync(int id);
        Task<PagedResponse<SemesterResponse>> GetListAsync(string search, string sort, int page, int size, int? studentId = null);
        Task<SemesterResponse> CreateAsync(SemesterRequest request);
        Task<SemesterResponse> UpdateAsync(int id, SemesterRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
