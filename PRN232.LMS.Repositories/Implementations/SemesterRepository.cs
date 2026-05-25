using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

namespace PRN232.LMS.Repositories.Implementations
{
    public class SemesterRepository : ISemesterRepository
    {
        private readonly LmsDbContext _db;
        public SemesterRepository(LmsDbContext db) => _db = db;

        public async Task<Semester> GetByIdAsync(int id)
            => await _db.Semesters
                .Include(s => s.Courses)
                    .ThenInclude(c => c.Subject)
                .Include(s => s.Courses)
                    .ThenInclude(c => c.Enrollments)
                .FirstOrDefaultAsync(s => s.SemesterId == id);

        public async Task<(List<Semester>, int)> GetListAsync(string search, string sort, int page, int size, int? studentId = null)
        {
            var query = _db.Semesters
                .Include(s => s.Courses)
                    .ThenInclude(c => c.Enrollments)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.SemesterName.Contains(search));

            if (studentId.HasValue)
                query = query.Where(s => s.Courses.Any(c => c.Enrollments.Any(e => e.StudentId == studentId.Value)));

            query = ApplySort(query, sort);

            int total = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
            return (items, total);
        }

        private static IQueryable<Semester> ApplySort(IQueryable<Semester> query, string sort)
        {
            IOrderedQueryable<Semester> ordered = null;
            foreach (var rawField in (sort ?? "semesterId").Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries))
            {
                bool desc = rawField.StartsWith("-");
                string field = rawField.TrimStart('-').ToLower();
                ordered = field switch
                {
                    "semestername" => ApplyOrder(query, ordered, s => s.SemesterName, desc),
                    "startdate" => ApplyOrder(query, ordered, s => s.StartDate, desc),
                    "enddate" => ApplyOrder(query, ordered, s => s.EndDate, desc),
                    _ => ApplyOrder(query, ordered, s => s.SemesterId, desc)
                };
            }

            return ordered ?? query.OrderBy(s => s.SemesterId);
        }

        private static IOrderedQueryable<Semester> ApplyOrder<TKey>(
            IQueryable<Semester> query,
            IOrderedQueryable<Semester> ordered,
            System.Linq.Expressions.Expression<System.Func<Semester, TKey>> selector,
            bool desc)
            => ordered == null
                ? (desc ? query.OrderByDescending(selector) : query.OrderBy(selector))
                : (desc ? ordered.ThenByDescending(selector) : ordered.ThenBy(selector));

        public async Task<Semester> CreateAsync(Semester entity)
        {
            _db.Semesters.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<Semester> UpdateAsync(Semester entity)
        {
            _db.Semesters.Update(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Semesters.FindAsync(id);
            if (entity == null) return false;
            _db.Semesters.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
