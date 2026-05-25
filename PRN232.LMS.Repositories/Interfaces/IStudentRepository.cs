using System.Collections.Generic;
using System.Threading.Tasks;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        Task<Student> GetByIdAsync(int id);
        Task<(List<Student>, int Total)> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? courseId = null,
            int? subjectId = null);
        Task<Student> CreateAsync(Student entity);
        Task<Student> UpdateAsync(Student entity);
        Task<bool> DeleteAsync(int id);
    }
}
