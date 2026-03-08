using CodeForceAcademy.Domain.Entities;

namespace CodeForceAcademy.Domain.Interfaces
{
    public interface ILessonProgressRepository
    {
        Task<LessonProgress> GetAsync(string userId, int lessonId);
        Task<IEnumerable<LessonProgress>> GetByUserAndCourseAsync(string userId, int courseId);
        Task AddAsync(LessonProgress progress);
        Task UpdateAsync(LessonProgress progress);
    }
}