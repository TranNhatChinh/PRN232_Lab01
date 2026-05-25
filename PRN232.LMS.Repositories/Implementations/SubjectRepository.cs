using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;

namespace PRN232.LMS.Repositories.Implementations
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly LmsDbContext _db;
        public SubjectRepository(LmsDbContext db) => _db = db;

        public async Task<Subject> GetByIdAsync(int id)
            => await _db.Subjects
                .Include(s => s.Courses)
                    .ThenInclude(c => c.Semester)
                .Include(s => s.Courses)
                    .ThenInclude(c => c.Enrollments)
                .FirstOrDefaultAsync(s => s.SubjectId == id);

        public async Task<(List<Subject>, int)> GetListAsync(string search, string sort, int page, int size)
        {
            var query = _db.Subjects.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.SubjectName.Contains(search) || s.SubjectCode.Contains(search));

            query = ApplySort(query, sort);

            int total = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();
            return (items, total);
        }

        private static IQueryable<Subject> ApplySort(IQueryable<Subject> query, string sort)
        {
            IOrderedQueryable<Subject> ordered = null;
            foreach (var rawField in (sort ?? "subjectId").Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries))
            {
                bool desc = rawField.StartsWith("-");
                string field = rawField.TrimStart('-').ToLower();
                ordered = field switch
                {
                    "subjectname" => ApplyOrder(query, ordered, s => s.SubjectName, desc),
                    "subjectcode" => ApplyOrder(query, ordered, s => s.SubjectCode, desc),
                    "credit" => ApplyOrder(query, ordered, s => s.Credit, desc),
                    _ => ApplyOrder(query, ordered, s => s.SubjectId, desc)
                };
            }

            return ordered ?? query.OrderBy(s => s.SubjectId);
        }

        private static IOrderedQueryable<Subject> ApplyOrder<TKey>(
            IQueryable<Subject> query,
            IOrderedQueryable<Subject> ordered,
            System.Linq.Expressions.Expression<System.Func<Subject, TKey>> selector,
            bool desc)
            => ordered == null
                ? (desc ? query.OrderByDescending(selector) : query.OrderBy(selector))
                : (desc ? ordered.ThenByDescending(selector) : ordered.ThenBy(selector));

        public async Task<Subject> CreateAsync(Subject entity)
        {
            _db.Subjects.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<Subject> UpdateAsync(Subject entity)
        {
            _db.Subjects.Update(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Subjects.FindAsync(id);
            if (entity == null) return false;
            _db.Subjects.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
