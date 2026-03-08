using CodeForceAcademy.Domain.Entities;
using CodeForceAcademy.Domain.Interfaces;
using CodeForceAcademy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeForceAcademy.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;
        public CourseRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Course>> GetAllAsync() =>
            await _context.Courses.Where(c => c.IsActive).ToListAsync();

        public async Task<Course> GetByIdAsync(int id) =>
            await _context.Courses.FindAsync(id);

        public async Task<Course> GetWithLessonsAsync(int id) =>
            await _context.Courses
                .Include(c => c.Lessons.OrderBy(l => l.OrderIndex))
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task AddAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var course = await GetByIdAsync(id);
            if (course != null)
            {
                course.IsActive = false; // Soft Delete
                await _context.SaveChangesAsync();
            }
        }
    }
}