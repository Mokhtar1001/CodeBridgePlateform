using CodeForceAcademy.Domain.Entities;
using CodeForceAcademy.Domain.Interfaces;
using CodeForceAcademy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeForceAcademy.Infrastructure.Repositories
{
    public class LessonProgressRepository : ILessonProgressRepository
    {
        private readonly ApplicationDbContext _context;
        public LessonProgressRepository(ApplicationDbContext context) => _context = context;

        public async Task<LessonProgress> GetAsync(string userId, int lessonId) =>
            await _context.LessonProgresses
                .FirstOrDefaultAsync(lp => lp.UserId == userId && lp.LessonId == lessonId);

        public async Task<IEnumerable<LessonProgress>> GetByUserAndCourseAsync(string userId, int courseId) =>
            await _context.LessonProgresses
                .Include(lp => lp.Lesson)
                .Where(lp => lp.UserId == userId && lp.Lesson.CourseId == courseId)
                .ToListAsync();

        public async Task AddAsync(LessonProgress progress)
        {
            await _context.LessonProgresses.AddAsync(progress);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(LessonProgress progress)
        {
            _context.LessonProgresses.Update(progress);
            await _context.SaveChangesAsync();
        }
    }
}