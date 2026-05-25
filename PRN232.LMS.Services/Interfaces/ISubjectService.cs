using System.Threading.Tasks;
using PRN232.LMS.Services.Models.RequestModels;
using PRN232.LMS.Services.Models.ResponseModels;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ISubjectService
    {
        Task<SubjectDetailResponse> GetByIdAsync(int id);
        Task<PagedResponse<SubjectResponse>> GetListAsync(string search, string sort, int page, int size);
        Task<SubjectResponse> CreateAsync(SubjectRequest request);
        Task<SubjectResponse> UpdateAsync(int id, SubjectRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
