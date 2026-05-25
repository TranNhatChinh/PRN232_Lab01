using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

namespace PRN232.LMS.Repositories.Implementations
{
    public class CourseRepository : ICourseRepository
    {
        private readonly LmsDbContext _db;
        public CourseRepository(LmsDbContext db) => _db = db;

        public async Task<Course> GetByIdAsync(int id)
            => await _db.Courses
                .Include(c => c.Semester)
                .Include(c => c.Subject)
                .Include(c => c.Enrollments)
                    .ThenInclude(e => e.Student)
                .FirstOrDefaultAsync(c => c.CourseId == id);

        public async Task<(List<Course>, int)> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? subjectId = null,
            int? studentId = null)
        {
            var query = _db.Courses
                .Include(c => c.Semester)
                .Include(c => c.Subject)
                .Include(c => c.Enrollments)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(c =>
                    c.CourseName.Contains(search) ||
                    c.Semester.SemesterName.Contains(search) ||
                    c.Subject.SubjectCode.Contains(search) ||
                    c.Subject.SubjectName.Contains(search));

            if (semesterId.HasValue)
                query = query.Where(c => c.SemesterId == semesterId.Value);

            if (subjectId.HasValue)
                query = query.Where(c => c.SubjectId == subjectId.Value);

            if (studentId.HasValue)
                query = query.Where(c => c.Enrollments.Any(e => e.StudentId == studentId.Value));

            query = ApplySort(query, sort);

            int total = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
            return (items, total);
        }

        private static IQueryable<Course> ApplySort(IQueryable<Course> query, string sort)
        {
            IOrderedQueryable<Course> ordered = null;
            foreach (var rawField in (sort ?? "courseId").Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries))
            {
                bool desc = rawField.StartsWith("-");
                string field = rawField.TrimStart('-').ToLower();
                ordered = field switch
                {
                    "coursename" => ApplyOrder(query, ordered, c => c.CourseName, desc),
                    "semesterid" => ApplyOrder(query, ordered, c => c.SemesterId, desc),
                    "semestername" => ApplyOrder(query, ordered, c => c.Semester.SemesterName, desc),
                    "subjectid" => ApplyOrder(query, ordered, c => c.SubjectId, desc),
                    "subjectcode" => ApplyOrder(query, ordered, c => c.Subject.SubjectCode, desc),
                    "subjectname" => ApplyOrder(query, ordered, c => c.Subject.SubjectName, desc),
                    _ => ApplyOrder(query, ordered, c => c.CourseId, desc)
                };
            }

            return ordered ?? query.OrderBy(c => c.CourseId);
        }

        private static IOrderedQueryable<Course> ApplyOrder<TKey>(
            IQueryable<Course> query,
            IOrderedQueryable<Course> ordered,
            System.Linq.Expressions.Expression<System.Func<Course, TKey>> selector,
            bool desc)
            => ordered == null
                ? (desc ? query.OrderByDescending(selector) : query.OrderBy(selector))
                : (desc ? ordered.ThenByDescending(selector) : ordered.ThenBy(selector));

        public async Task<Course> CreateAsync(Course entity)
        {
            _db.Courses.Add(entity);
            await _db.SaveChangesAsync();
            return await GetByIdAsync(entity.CourseId);
        }

        public async Task<Course> UpdateAsync(Course entity)
        {
            _db.Courses.Update(entity);
            await _db.SaveChangesAsync();
            return await GetByIdAsync(entity.CourseId);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Courses.FindAsync(id);
            if (entity == null) return false;
            _db.Courses.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
