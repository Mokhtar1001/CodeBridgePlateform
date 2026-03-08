using CodeForceAcademy.Domain.Entities;

namespace CodeForceAcademy.Domain.Interfaces
{
    public interface ILessonRepository
    {
        Task<IEnumerable<Lesson>> GetByCourseIdAsync(int courseId);
        Task<Lesson> GetByIdAsync(int id);
        Task AddAsync(Lesson lesson);
        Task UpdateAsync(Lesson lesson);
        Task DeleteAsync(int id);
        Task ReorderAsync(int courseId);
    }
}