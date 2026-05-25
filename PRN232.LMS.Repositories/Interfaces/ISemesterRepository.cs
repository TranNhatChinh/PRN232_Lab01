using System.Collections.Generic;
using System.Threading.Tasks;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface ISemesterRepository
    {
        Task<Semester> GetByIdAsync(int id);
        Task<(List<Semester>, int Total)> GetListAsync(string search, string sort, int page, int size, int? studentId = null);
        Task<Semester> CreateAsync(Semester entity);
        Task<Semester> UpdateAsync(Semester entity);
        Task<bool> DeleteAsync(int id);
    }
}
