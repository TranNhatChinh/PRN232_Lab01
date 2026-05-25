using System.Collections.Generic;
using System.Threading.Tasks;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface ICourseRepository
    {
        Task<Course> GetByIdAsync(int id);
        Task<(List<Course>, int Total)> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? subjectId = null,
            int? studentId = null);
        Task<Course> CreateAsync(Course entity);
        Task<Course> UpdateAsync(Course entity);
        Task<bool> DeleteAsync(int id);
    }
}
