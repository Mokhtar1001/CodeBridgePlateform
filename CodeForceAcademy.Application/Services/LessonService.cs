using CodeForceAcademy.Application.DTOs;
using CodeForceAcademy.Domain.Entities;
using CodeForceAcademy.Domain.Interfaces;

namespace CodeForceAcademy.Application.Services
{
    public class LessonService
    {
        private readonly ILessonRepository _lessonRepo;
        private readonly ILessonProgressRepository _progressRepo;
        private readonly IEnrollmentRepository _enrollmentRepo;

        public LessonService(ILessonRepository lessonRepo, ILessonProgressRepository progressRepo, IEnrollmentRepository enrollmentRepo)
        {
            _lessonRepo = lessonRepo;
            _progressRepo = progressRepo;
            _enrollmentRepo = enrollmentRepo;
        }

        public async Task<IEnumerable<LessonDto>> GetLessonsWithProgressAsync(int courseId, string userId)
        {
            var lessons = await _lessonRepo.GetByCourseIdAsync(courseId);
            var progresses = await _progressRepo.GetByUserAndCourseAsync(userId, courseId);

            return lessons.Select(l => new LessonDto
            {
                Id = l.Id,
                CourseId = l.CourseId,
                Title = l.Title,
                DriveUrl = l.DriveUrl,
                EmbedUrl = l.EmbedUrl,
                DurationMinutes = l.DurationMinutes,
                OrderIndex = l.OrderIndex,
                IsCompleted = progresses.Any(p => p.LessonId == l.Id && p.IsCompleted)
            });
        }

        public async Task<Lesson> GetLessonByIdAsync(int id) =>
            await _lessonRepo.GetByIdAsync(id);

        public async Task CreateLessonAsync(CreateLessonDto dto)
        {
            var lesson = new Lesson
            {
                CourseId = dto.CourseId,
                Title = dto.Title,
                DriveUrl = dto.DriveUrl,
                DurationMinutes = dto.DurationMinutes
            };
            await _lessonRepo.AddAsync(lesson);
        }

        public async Task UpdateLessonAsync(int id, CreateLessonDto dto)
        {
            var lesson = await _lessonRepo.GetByIdAsync(id);
            if (lesson == null) return;

            lesson.Title = dto.Title;
            lesson.DriveUrl = dto.DriveUrl;
            lesson.DurationMinutes = dto.DurationMinutes;

            await _lessonRepo.UpdateAsync(lesson);
        }

        public async Task DeleteLessonAsync(int id) =>
            await _lessonRepo.DeleteAsync(id);

        public async Task<bool> MarkLessonCompleteAsync(string userId, int lessonId)
        {
            var lesson = await _lessonRepo.GetByIdAsync(lessonId);
            if (lesson == null) return false;

            var progress = await _progressRepo.GetAsync(userId, lessonId);

            if (progress == null)
            {
                await _progressRepo.AddAsync(new LessonProgress
                {
                    UserId = userId,
                    LessonId = lessonId,
                    IsCompleted = true,
                    CompletedAt = DateTime.Now
                });
            }
            else
            {
                progress.IsCompleted = true;
                progress.CompletedAt = DateTime.Now;
                await _progressRepo.UpdateAsync(progress);
            }

            // تحديث Progress الكورس
            await UpdateCourseProgressAsync(userId, lesson.CourseId);
            return true;
        }

        private async Task UpdateCourseProgressAsync(string userId, int courseId)
        {
            var allLessons = await _lessonRepo.GetByCourseIdAsync(courseId);
            var completedLessons = await _progressRepo.GetByUserAndCourseAsync(userId, courseId);

            var total = allLessons.Count();
            var completed = completedLessons.Count(p => p.IsCompleted);

            if (total == 0) return;

            var percentage = (double)completed / total * 100;
            var enrollment = await _enrollmentRepo.GetAsync(userId, courseId);

            if (enrollment != null)
                await _enrollmentRepo.UpdateProgressAsync(enrollment.Id, percentage);
        }
    }
}