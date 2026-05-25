using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

namespace PRN232.LMS.Repositories.Implementations
{
    public class StudentRepository : IStudentRepository
    {
        private readonly LmsDbContext _db;
        public StudentRepository(LmsDbContext db) => _db = db;

        public async Task<Student> GetByIdAsync(int id)
            => await _db.Students
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                        .ThenInclude(c => c.Semester)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                        .ThenInclude(c => c.Subject)
                .FirstOrDefaultAsync(s => s.StudentId == id);

        public async Task<(List<Student>, int)> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? courseId = null,
            int? subjectId = null)
        {
            var query = _db.Students
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.FullName.Contains(search) || s.Email.Contains(search));

            if (semesterId.HasValue)
                query = query.Where(s => s.Enrollments.Any(e => e.Course.SemesterId == semesterId.Value));

            if (courseId.HasValue)
                query = query.Where(s => s.Enrollments.Any(e => e.CourseId == courseId.Value));

            if (subjectId.HasValue)
                query = query.Where(s => s.Enrollments.Any(e => e.Course.SubjectId == subjectId.Value));

            query = ApplySort(query, sort);

            int total = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
            return (items, total);
        }

        private static IQueryable<Student> ApplySort(IQueryable<Student> query, string sort)
        {
            IOrderedQueryable<Student> ordered = null;
            foreach (var rawField in (sort ?? "studentId").Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries))
            {
                bool desc = rawField.StartsWith("-");
                string field = rawField.TrimStart('-').ToLower();
                ordered = field switch
                {
                    "fullname" => ApplyOrder(query, ordered, s => s.FullName, desc),
                    "email" => ApplyOrder(query, ordered, s => s.Email, desc),
                    "dateofbirth" => ApplyOrder(query, ordered, s => s.DateOfBirth, desc),
                    _ => ApplyOrder(query, ordered, s => s.StudentId, desc)
                };
            }

            return ordered ?? query.OrderBy(s => s.StudentId);
        }

        private static IOrderedQueryable<Student> ApplyOrder<TKey>(
            IQueryable<Student> query,
            IOrderedQueryable<Student> ordered,
            System.Linq.Expressions.Expression<System.Func<Student, TKey>> selector,
            bool desc)
            => ordered == null
                ? (desc ? query.OrderByDescending(selector) : query.OrderBy(selector))
                : (desc ? ordered.ThenByDescending(selector) : ordered.ThenBy(selector));

        public async Task<Student> CreateAsync(Student entity)
        {
            _db.Students.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<Student> UpdateAsync(Student entity)
        {
            _db.Students.Update(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Students.FindAsync(id);
            if (entity == null) return false;
            _db.Students.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
