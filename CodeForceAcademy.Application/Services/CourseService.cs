using CodeForceAcademy.Application.DTOs;
using CodeForceAcademy.Domain.Entities;
using CodeForceAcademy.Domain.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace CodeForceAcademy.Application.Services
{
    public class CourseService
    {
        private readonly ICourseRepository _courseRepo;
        private readonly IEnrollmentRepository _enrollmentRepo;
        private readonly IWebHostEnvironment _env;

        public CourseService(ICourseRepository courseRepo, IEnrollmentRepository enrollmentRepo, IWebHostEnvironment env)
        {
            _courseRepo = courseRepo;
            _enrollmentRepo = enrollmentRepo;
            _env = env;
        }

        public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync()
        {
            var courses = await _courseRepo.GetAllAsync();
            return courses.Select(c => new CourseDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Level = c.Level,
                DurationHours = c.DurationHours,
                ImageUrl = c.ImageUrl,
                LessonsCount = c.Lessons?.Count ?? 0
            });
        }

        public async Task<Course> GetCourseWithLessonsAsync(int id) =>
            await _courseRepo.GetWithLessonsAsync(id);

        public async Task CreateCourseAsync(CreateCourseDto dto)
        {
            var imageUrl = "/images/courses/default.jpg";

            if (dto.Image != null && dto.Image.Length > 0)
            {
                var fileName = $"{Guid.NewGuid()}_{dto.Image.FileName}";
                var path = Path.Combine(_env.WebRootPath, "images", "courses", fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await dto.Image.CopyToAsync(stream);
                imageUrl = $"/images/courses/{fileName}";
            }

            var course = new Course
            {
                Name = dto.Name,
                Description = dto.Description,
                Level = dto.Level,
                DurationHours = dto.DurationHours,
                ImageUrl = imageUrl
            };

            await _courseRepo.AddAsync(course);
        }

        public async Task UpdateCourseAsync(int id, CreateCourseDto dto)
        {
            var course = await _courseRepo.GetByIdAsync(id);
            if (course == null) return;

            course.Name = dto.Name;
            course.Description = dto.Description;
            course.Level = dto.Level;
            course.DurationHours = dto.DurationHours;

            if (dto.Image != null && dto.Image.Length > 0)
            {
                var fileName = $"{Guid.NewGuid()}_{dto.Image.FileName}";
                var path = Path.Combine(_env.WebRootPath, "images", "courses", fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await dto.Image.CopyToAsync(stream);
                course.ImageUrl = $"/images/courses/{fileName}";
            }

            await _courseRepo.UpdateAsync(course);
        }

        public async Task DeleteCourseAsync(int id) =>
            await _courseRepo.DeleteAsync(id);
    }
}