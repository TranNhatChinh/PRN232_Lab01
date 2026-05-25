using System.Collections.Generic;
using System.Threading.Tasks;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface ISubjectRepository
    {
        Task<Subject> GetByIdAsync(int id);
        Task<(List<Subject>, int Total)> GetListAsync(string search, string sort, int page, int size);
        Task<Subject> CreateAsync(Subject entity);
        Task<Subject> UpdateAsync(Subject entity);
        Task<bool> DeleteAsync(int id);
    }
}
