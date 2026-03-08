using CodeForceAcademy.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CodeForceAcademy.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<LessonProgress> LessonProgresses { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Course → Lessons
            builder.Entity<Lesson>()
                .HasOne(l => l.Course)
                .WithMany(c => c.Lessons)
                .HasForeignKey(l => l.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Enrollment unique constraint
            builder.Entity<Enrollment>()
                .HasIndex(e => new { e.UserId, e.CourseId })
                .IsUnique();

            // LessonProgress unique constraint
            builder.Entity<LessonProgress>()
                .HasIndex(lp => new { lp.UserId, lp.LessonId })
                .IsUnique();

            // ✅ Seed Data بقيم ثابتة
            builder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Name = "Introduction to Programming",
                    Description = "تعلم أساسيات البرمجة من الصفر",
                    Level = "Beginner",
                    DurationHours = 20,
                    ImageUrl = "/images/courses/intro.jpg",
                    CreatedAt = new DateTime(2024, 1, 1),
                    IsActive = true
                },
                new Course
                {
                    Id = 2,
                    Name = "Data Science",
                    Description = "تحليل البيانات وعلم البيانات",
                    Level = "Intermediate",
                    DurationHours = 30,
                    ImageUrl = "/images/courses/ds.jpg",
                    CreatedAt = new DateTime(2024, 1, 1),
                    IsActive = true
                }
            );
        }
    }
}