using CodeForceAcademy.Domain.Entities;
using CodeForceAcademy.Domain.Interfaces;
using CodeForceAcademy.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeForceAcademy.Infrastructure.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;
        public EnrollmentRepository(ApplicationDbContext context) => _context = context;

        public async Task<Enrollment> GetAsync(string userId, int courseId) =>
            await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

        public async Task<IEnumerable<Enrollment>> GetByUserIdAsync(string userId) =>
            await _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.UserId == userId)
                .ToListAsync();

        public async Task<bool> IsEnrolledAsync(string userId, int courseId) =>
            await _context.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == courseId);

        public async Task AddAsync(Enrollment enrollment)
        {
            await _context.Enrollments.AddAsync(enrollment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProgressAsync(int enrollmentId, double progress)
        {
            var enrollment = await _context.Enrollments.FindAsync(enrollmentId);
            if (enrollment != null)
            {
                enrollment.ProgressPercentage = progress;
                await _context.SaveChangesAsync();
            }
        }
    }
}