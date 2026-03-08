using CodeForceAcademy.Domain.Entities;

namespace CodeForceAcademy.Domain.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<Enrollment> GetAsync(string userId, int courseId);
        Task<IEnumerable<Enrollment>> GetByUserIdAsync(string userId);
        Task<bool> IsEnrolledAsync(string userId, int courseId);
        Task AddAsync(Enrollment enrollment);
        Task UpdateProgressAsync(int enrollmentId, double progress);
    }
}