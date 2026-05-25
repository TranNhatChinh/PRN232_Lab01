using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Data
{
    public class LmsDbContext : DbContext
    {
        public LmsDbContext(DbContextOptions<LmsDbContext> options) : base(options)
        {
        }

        public DbSet<Semester>   Semesters   { get; set; }
        public DbSet<Course>     Courses     { get; set; }
        public DbSet<Subject>    Subjects    { get; set; }
        public DbSet<Student>    Students    { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ── 1. Semester (5) ──
            modelBuilder.Entity<Semester>().HasData(
                new Semester { SemesterId = 1, SemesterName = "Fall 2023",   StartDate = new DateTime(2023, 9, 1),  EndDate = new DateTime(2024, 1, 15) },
                new Semester { SemesterId = 2, SemesterName = "Spring 2024", StartDate = new DateTime(2024, 2, 1),  EndDate = new DateTime(2024, 6, 15) },
                new Semester { SemesterId = 3, SemesterName = "Summer 2024", StartDate = new DateTime(2024, 7, 1),  EndDate = new DateTime(2024, 8, 31) },
                new Semester { SemesterId = 4, SemesterName = "Fall 2024",   StartDate = new DateTime(2024, 9, 1),  EndDate = new DateTime(2025, 1, 15) },
                new Semester { SemesterId = 5, SemesterName = "Spring 2025", StartDate = new DateTime(2025, 2, 1),  EndDate = new DateTime(2025, 6, 15) }
            );

            // ── 2. Subject (10) ──
            modelBuilder.Entity<Subject>().HasData(
                new Subject { SubjectId = 1,  SubjectCode = "CS101", SubjectName = "Intro to Programming", Credit = 3 },
                new Subject { SubjectId = 2,  SubjectCode = "CS102", SubjectName = "Data Structures",      Credit = 3 },
                new Subject { SubjectId = 3,  SubjectCode = "CS103", SubjectName = "Algorithms",           Credit = 3 },
                new Subject { SubjectId = 4,  SubjectCode = "CS201", SubjectName = "Database Systems",     Credit = 3 },
                new Subject { SubjectId = 5,  SubjectCode = "CS202", SubjectName = "Web Development",      Credit = 3 },
                new Subject { SubjectId = 6,  SubjectCode = "CS203", SubjectName = "Software Engineering", Credit = 3 },
                new Subject { SubjectId = 7,  SubjectCode = "CS301", SubjectName = "Machine Learning",     Credit = 3 },
                new Subject { SubjectId = 8,  SubjectCode = "CS302", SubjectName = "Computer Networks",    Credit = 3 },
                new Subject { SubjectId = 9,  SubjectCode = "CS303", SubjectName = "Operating Systems",    Credit = 3 },
                new Subject { SubjectId = 10, SubjectCode = "CS401", SubjectName = "Cloud Computing",      Credit = 3 }
            );

            // ── 3. Student (50) ──
            var students = Enumerable.Range(1, 50).Select(i => new Student
            {
                StudentId   = i,
                FullName    = $"Nguyen Van {(char)('A' + (i - 1) % 26)}{i:D2}",
                Email       = $"student{i:D2}@fpt.edu.vn",
                DateOfBirth = new DateTime(2000 + (i % 4), (i % 12) + 1, (i % 28) + 1)
            }).ToArray();
            modelBuilder.Entity<Student>().HasData(students);

            // ── 4. Course (20, mỗi semester 4 courses) ──
            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1,  CourseName = "CS101 - Fall 2023",   SemesterId = 1, SubjectId = 1 },
                new Course { CourseId = 2,  CourseName = "CS102 - Fall 2023",   SemesterId = 1, SubjectId = 2 },
                new Course { CourseId = 3,  CourseName = "CS103 - Fall 2023",   SemesterId = 1, SubjectId = 3 },
                new Course { CourseId = 4,  CourseName = "CS201 - Fall 2023",   SemesterId = 1, SubjectId = 4 },
                new Course { CourseId = 5,  CourseName = "CS202 - Spring 2024", SemesterId = 2, SubjectId = 5 },
                new Course { CourseId = 6,  CourseName = "CS203 - Spring 2024", SemesterId = 2, SubjectId = 6 },
                new Course { CourseId = 7,  CourseName = "CS301 - Spring 2024", SemesterId = 2, SubjectId = 7 },
                new Course { CourseId = 8,  CourseName = "CS302 - Spring 2024", SemesterId = 2, SubjectId = 8 },
                new Course { CourseId = 9,  CourseName = "CS101 - Summer 2024", SemesterId = 3, SubjectId = 1 },
                new Course { CourseId = 10, CourseName = "CS201 - Summer 2024", SemesterId = 3, SubjectId = 4 },
                new Course { CourseId = 11, CourseName = "CS303 - Summer 2024", SemesterId = 3, SubjectId = 9 },
                new Course { CourseId = 12, CourseName = "CS401 - Summer 2024", SemesterId = 3, SubjectId = 10 },
                new Course { CourseId = 13, CourseName = "CS102 - Fall 2024",   SemesterId = 4, SubjectId = 2 },
                new Course { CourseId = 14, CourseName = "CS202 - Fall 2024",   SemesterId = 4, SubjectId = 5 },
                new Course { CourseId = 15, CourseName = "CS302 - Fall 2024",   SemesterId = 4, SubjectId = 8 },
                new Course { CourseId = 16, CourseName = "CS401 - Fall 2024",   SemesterId = 4, SubjectId = 10 },
                new Course { CourseId = 17, CourseName = "CS103 - Spring 2025", SemesterId = 5, SubjectId = 3 },
                new Course { CourseId = 18, CourseName = "CS203 - Spring 2025", SemesterId = 5, SubjectId = 6 },
                new Course { CourseId = 19, CourseName = "CS301 - Spring 2025", SemesterId = 5, SubjectId = 7 },
                new Course { CourseId = 20, CourseName = "CS303 - Spring 2025", SemesterId = 5, SubjectId = 9 }
            );

            // ── 5. Enrollment (500 = 50 students x 10 courses, không trùng cặp) ──
            var enrollments = new List<Enrollment>();
            var usedPairs   = new HashSet<(int, int)>();
            var statuses    = new[] { "active", "inactive", "pending" };
            var rng         = new Random(42); // seed cố định → data nhất quán
            int enrollId    = 1;

            for (int studentId = 1; studentId <= 50; studentId++)
            {
                int count = 0;
                while (count < 10)
                {
                    int courseId = rng.Next(1, 21);
                    if (usedPairs.Contains((studentId, courseId))) continue;

                    usedPairs.Add((studentId, courseId));
                    enrollments.Add(new Enrollment
                    {
                        EnrollmentId = enrollId++,
                        StudentId    = studentId,
                        CourseId     = courseId,
                        EnrollDate   = new DateTime(2023, 9, 1).AddDays(rng.Next(0, 500)),
                        Status       = statuses[rng.Next(3)]
                    });
                    count++;
                }
            }
            modelBuilder.Entity<Enrollment>().HasData(enrollments);
        }
    }
}
