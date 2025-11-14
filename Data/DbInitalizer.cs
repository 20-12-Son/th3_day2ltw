using Microsoft.EntityFrameworkCore;
using th3_day2ltw.Models;

namespace th3_day2ltw.Data
{
    public class DbInitalizer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new SchoolContext(
                serviceProvider.GetRequiredService<DbContextOptions<SchoolContext>>());

            context.Database.EnsureCreated();

            // Nếu DB đã có dữ liệu, không seed nữa
            if (context.Learners.Any())
            {
                return;
            }

            // 1. Seed Majors
            var majors = new Major[]
            {
                new Major { MajorName = "Computer Science" },
                new Major { MajorName = "Mathematics" },
                new Major { MajorName = "Physics" },
            };
            context.Majors.AddRange(majors);
            context.SaveChanges();

            // 2. Seed Learners, lấy MajorId thực tế
            var learners = new Learner[]
            {
                new Learner
                {
                    FirstMidName = "Carson",
                    LastName = "Alexander",
                    EnrollmentDate = DateTime.Parse("2010-09-01"),
                    MajorId = majors[0].MajorId // Computer Science
                },
                new Learner
                {
                    FirstMidName = "Meredith",
                    LastName = "Alonso",
                    EnrollmentDate = DateTime.Parse("2012-09-01"),
                    MajorId = majors[0].MajorId // Computer Science
                },
                new Learner
                {
                    FirstMidName = "Arturo",
                    LastName = "Anand",
                    EnrollmentDate = DateTime.Parse("2013-09-01"),
                    MajorId = majors[1].MajorId // Mathematics
                },
            };
            context.Learners.AddRange(learners);
            context.SaveChanges();

            // 3. Seed Courses với IDENTITY_INSERT
            using var transaction = context.Database.BeginTransaction();
            context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Course ON");

            var courses = new Course[]
            {
                new Course { CourseId = 1050, Title = "Chemistry", Credits = 3 },
                new Course { CourseId = 4022, Title = "Microeconomics", Credits = 3 },
                new Course { CourseId = 4041, Title = "Macroeconomics", Credits = 3 },
                new Course { CourseId = 1045, Title = "Calculus", Credits = 4 },
                new Course { CourseId = 3141, Title = "Trigonometry", Credits = 4 },
                new Course { CourseId = 2021, Title = "Composition", Credits = 3 },
            };
            context.Courses.AddRange(courses);
            context.SaveChanges();

            context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT dbo.Course OFF");
            transaction.Commit();

            // 4. Seed Enrollments với ID thực tế của Learner và Course
            var enrollments = new Enrollment[]
            {
                new Enrollment { LearnerId = learners[0].LearnerId, CourseId = 1050, Grade = 3.5f },
                new Enrollment { LearnerId = learners[0].LearnerId, CourseId = 4022, Grade = 3.0f },
                new Enrollment { LearnerId = learners[0].LearnerId, CourseId = 4041, Grade = 4.0f },
                new Enrollment { LearnerId = learners[1].LearnerId, CourseId = 1045, Grade = 4.0f },
                new Enrollment { LearnerId = learners[1].LearnerId, CourseId = 3141, Grade = 3.0f },
                new Enrollment { LearnerId = learners[2].LearnerId, CourseId = 2021, Grade = 4.0f },
            };
            context.Enrollments.AddRange(enrollments);
            context.SaveChanges();
        }
    }
}
