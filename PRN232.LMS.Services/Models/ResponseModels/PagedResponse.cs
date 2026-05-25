using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace PRN232.LMS.Services.Models.ResponseModels
{
    public class PagedResponse<T>
    {
        public IEnumerable<object> Items { get; set; }
        public PaginationMeta Pagination { get; set; }

        public void SetFieldsAndExpand(string fields, string expand)
        {
            var selectedFields = ParseFields(fields);
            var expandedFields = GetExpandedFields(expand);

            if (selectedFields.Count == 0 && expandedFields.Count == 0)
                return;

            if (selectedFields.Count == 0 && expandedFields.Count > 0)
                selectedFields = GetDefaultFields();

            foreach (var field in expandedFields)
                selectedFields.Add(field);

            Items = Items.Select(item => SelectFields(item, selectedFields)).ToList();
        }

        private static HashSet<string> ParseFields(string fields)
        {
            if (string.IsNullOrWhiteSpace(fields))
                return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            return fields
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        private static HashSet<string> GetExpandedFields(string expand)
        {
            var fields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(expand))
                return fields;

            foreach (var item in expand.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                switch (item.ToLower())
                {
                    case "student":
                        fields.Add("StudentId");
                        fields.Add("StudentName");
                        break;
                    case "course":
                        fields.Add("CourseId");
                        fields.Add("CourseName");
                        break;
                    case "semester":
                        fields.Add("SemesterId");
                        fields.Add("SemesterName");
                        break;
                    case "subject":
                        fields.Add("SubjectId");
                        fields.Add("SubjectCode");
                        fields.Add("SubjectName");
                        break;
                    case "enrollments":
                        fields.Add("EnrollmentId");
                        fields.Add("EnrollmentCount");
                        fields.Add("CourseId");
                        fields.Add("CourseName");
                        fields.Add("SemesterId");
                        fields.Add("SemesterName");
                        fields.Add("Status");
                        fields.Add("EnrollDate");
                        break;
                    case "courses":
                        fields.Add("CourseId");
                        fields.Add("CourseName");
                        fields.Add("CourseCount");
                        break;
                }
            }

            return fields;
        }

        private static HashSet<string> GetDefaultFields()
        {
            var fields = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                [nameof(StudentResponse)] = new[] { "StudentId", "FullName", "Email", "DateOfBirth", "Age" },
                [nameof(CourseResponse)] = new[] { "CourseId", "CourseName", "EnrollmentCount" },
                [nameof(EnrollmentResponse)] = new[] { "EnrollmentId", "EnrollDate", "Status" },
                [nameof(SemesterResponse)] = new[] { "SemesterId", "SemesterName", "StartDate", "EndDate" },
                [nameof(SubjectResponse)] = new[] { "SubjectId", "SubjectCode", "SubjectName", "Credit" }
            };

            return fields.TryGetValue(typeof(T).Name, out var defaults)
                ? defaults.ToHashSet(StringComparer.OrdinalIgnoreCase)
                : typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public)
                    .Select(p => p.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        private static Dictionary<string, object> SelectFields(object item, HashSet<string> fields)
        {
            var result = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in item.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                if (fields.Contains(property.Name))
                {
                    var camelKey = char.ToLowerInvariant(property.Name[0]) + property.Name.Substring(1);
                    result[camelKey] = property.GetValue(item);
                }
            }

            return result;
        }
    }

    public class PaginationMeta
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
    }
}
