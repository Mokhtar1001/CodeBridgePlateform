using CodeForceAcademy.Domain.Entities;
using CodeForceAcademy.Domain.Interfaces;
using CodeForceAcademy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeForceAcademy.Infrastructure.Repositories
{
    public class LessonRepository : ILessonRepository
    {
        private readonly ApplicationDbContext _context;
        public LessonRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Lesson>> GetByCourseIdAsync(int courseId) =>
            await _context.Lessons
                .Where(l => l.CourseId == courseId)
                .OrderBy(l => l.OrderIndex)
                .ToListAsync();

        public async Task<Lesson> GetByIdAsync(int id) =>
            await _context.Lessons.Include(l => l.Course).FirstOrDefaultAsync(l => l.Id == id);

        public async Task AddAsync(Lesson lesson)
        {
            // تحديد OrderIndex تلقائياً
            var maxOrder = await _context.Lessons
                .Where(l => l.CourseId == lesson.CourseId)
                .MaxAsync(l => (int?)l.OrderIndex) ?? 0;
            lesson.OrderIndex = maxOrder + 1;

            // تحويل Drive Link إلى Embed URL
            lesson.EmbedUrl = ConvertDriveToEmbed(lesson.DriveUrl);

            await _context.Lessons.AddAsync(lesson);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Lesson lesson)
        {
            lesson.EmbedUrl = ConvertDriveToEmbed(lesson.DriveUrl);
            _context.Lessons.Update(lesson);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson != null)
            {
                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ReorderAsync(int courseId)
        {
            var lessons = await _context.Lessons
                .Where(l => l.CourseId == courseId)
                .OrderBy(l => l.OrderIndex)
                .ToListAsync();

            for (int i = 0; i < lessons.Count; i++)
                lessons[i].OrderIndex = i + 1;

            await _context.SaveChangesAsync();
        }

        // تحويل Google Drive Link إلى Embed
        private string ConvertDriveToEmbed(string driveUrl)
        {
            if (string.IsNullOrEmpty(driveUrl)) return "";

            // https://drive.google.com/file/d/FILE_ID/view
            if (driveUrl.Contains("/file/d/"))
            {
                var fileId = driveUrl.Split("/file/d/")[1].Split("/")[0];
                return $"https://drive.google.com/file/d/{fileId}/preview";
            }
            return driveUrl;
        }
    }
}