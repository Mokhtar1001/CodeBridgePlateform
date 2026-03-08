using CodeForceAcademy.Domain.Entities;
using CodeForceAcademy.Domain.Interfaces;

namespace CodeForceAcademy.Application.Services
{
    public class EnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepo;

        public EnrollmentService(IEnrollmentRepository enrollmentRepo) =>
            _enrollmentRepo = enrollmentRepo;

        public async Task<bool> EnrollAsync(string userId, int courseId)
        {
            if (await _enrollmentRepo.IsEnrolledAsync(userId, courseId))
                return false; // مسجل بالفعل

            await _enrollmentRepo.AddAsync(new Enrollment
            {
                UserId = userId,
                CourseId = courseId
            });
            return true;
        }

        public async Task<bool> IsEnrolledAsync(string userId, int courseId) =>
            await _enrollmentRepo.IsEnrolledAsync(userId, courseId);

        public async Task<IEnumerable<Enrollment>> GetMyCoursesAsync(string userId) =>
            await _enrollmentRepo.GetByUserIdAsync(userId);
    }
}