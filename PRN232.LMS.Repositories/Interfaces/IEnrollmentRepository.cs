using System.Collections.Generic;
using System.Threading.Tasks;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<Enrollment> GetByIdAsync(int id);
        Task<(List<Enrollment>, int Total)> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? courseId = null,
            int? studentId = null,
            int? subjectId = null,
            string status = null);
        Task<Enrollment> CreateAsync(Enrollment entity);
        Task<Enrollment> UpdateAsync(Enrollment entity);
        Task<bool> DeleteAsync(int id);
    }
}
