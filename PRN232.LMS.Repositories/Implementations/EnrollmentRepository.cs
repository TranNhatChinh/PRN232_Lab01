using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

namespace PRN232.LMS.Repositories.Implementations
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly LmsDbContext _db;
        public EnrollmentRepository(LmsDbContext db) => _db = db;

        public async Task<Enrollment> GetByIdAsync(int id)
            => await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Semester)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Subject)
                .FirstOrDefaultAsync(e => e.EnrollmentId == id);

        public async Task<(List<Enrollment>, int)> GetListAsync(
            string search,
            string sort,
            int page,
            int size,
            int? semesterId = null,
            int? courseId = null,
            int? studentId = null,
            int? subjectId = null,
            string status = null)
        {
            var query = _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Semester)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Subject)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(e =>
                    e.Student.FullName.Contains(search) ||
                    e.Course.CourseName.Contains(search) ||
                    e.Course.Semester.SemesterName.Contains(search) ||
                    e.Course.Subject.SubjectCode.Contains(search) ||
                    e.Course.Subject.SubjectName.Contains(search) ||
                    e.Status.Contains(search));

            if (semesterId.HasValue)
                query = query.Where(e => e.Course.SemesterId == semesterId.Value);

            if (courseId.HasValue)
                query = query.Where(e => e.CourseId == courseId.Value);

            if (studentId.HasValue)
                query = query.Where(e => e.StudentId == studentId.Value);

            if (subjectId.HasValue)
                query = query.Where(e => e.Course.SubjectId == subjectId.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(e => e.Status == status);

            query = ApplySort(query, sort);

            int total = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
            return (items, total);
        }

        private static IQueryable<Enrollment> ApplySort(IQueryable<Enrollment> query, string sort)
        {
            IOrderedQueryable<Enrollment> ordered = null;
            foreach (var rawField in (sort ?? "enrollmentId").Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries))
            {
                bool desc = rawField.StartsWith("-");
                string field = rawField.TrimStart('-').ToLower();
                ordered = field switch
                {
                    "studentid" => ApplyOrder(query, ordered, e => e.StudentId, desc),
                    "studentname" => ApplyOrder(query, ordered, e => e.Student.FullName, desc),
                    "courseid" => ApplyOrder(query, ordered, e => e.CourseId, desc),
                    "coursename" => ApplyOrder(query, ordered, e => e.Course.CourseName, desc),
                    "semesterid" => ApplyOrder(query, ordered, e => e.Course.SemesterId, desc),
                    "semestername" => ApplyOrder(query, ordered, e => e.Course.Semester.SemesterName, desc),
                    "subjectid" => ApplyOrder(query, ordered, e => e.Course.SubjectId, desc),
                    "subjectcode" => ApplyOrder(query, ordered, e => e.Course.Subject.SubjectCode, desc),
                    "subjectname" => ApplyOrder(query, ordered, e => e.Course.Subject.SubjectName, desc),
                    "enrolldate" => ApplyOrder(query, ordered, e => e.EnrollDate, desc),
                    "status" => ApplyOrder(query, ordered, e => e.Status, desc),
                    _ => ApplyOrder(query, ordered, e => e.EnrollmentId, desc)
                };
            }

            return ordered ?? query.OrderBy(e => e.EnrollmentId);
        }

        private static IOrderedQueryable<Enrollment> ApplyOrder<TKey>(
            IQueryable<Enrollment> query,
            IOrderedQueryable<Enrollment> ordered,
            System.Linq.Expressions.Expression<System.Func<Enrollment, TKey>> selector,
            bool desc)
            => ordered == null
                ? (desc ? query.OrderByDescending(selector) : query.OrderBy(selector))
                : (desc ? ordered.ThenByDescending(selector) : ordered.ThenBy(selector));

        public async Task<Enrollment> CreateAsync(Enrollment entity)
        {
            _db.Enrollments.Add(entity);
            await _db.SaveChangesAsync();
            return await GetByIdAsync(entity.EnrollmentId);
        }

        public async Task<Enrollment> UpdateAsync(Enrollment entity)
        {
            _db.Enrollments.Update(entity);
            await _db.SaveChangesAsync();
            return await GetByIdAsync(entity.EnrollmentId);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Enrollments.FindAsync(id);
            if (entity == null) return false;
            _db.Enrollments.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
