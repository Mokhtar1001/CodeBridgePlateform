using CodeForceAcademy.Application.Services;
using CodeForceAcademy.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CodeForceAcademy.Web.Controllers
{
    public class CoursesController : Controller
    {
        private readonly CourseService _courseService;
        private readonly LessonService _lessonService;
        private readonly EnrollmentService _enrollmentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CoursesController(CourseService courseService, LessonService lessonService,
            EnrollmentService enrollmentService, UserManager<ApplicationUser> userManager)
        {
            _courseService = courseService;
            _lessonService = lessonService;
            _enrollmentService = enrollmentService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return View(courses);
        }

        public async Task<IActionResult> Details(int id)
        {
            var course = await _courseService.GetCourseWithLessonsAsync(id);
            if (course == null) return NotFound();

            if (User.Identity.IsAuthenticated)
            {
                var userId = _userManager.GetUserId(User);
                ViewBag.IsEnrolled = await _enrollmentService.IsEnrolledAsync(userId, id);
            }

            return View(course);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = _userManager.GetUserId(User);

            // تسجيل كـ Student تلقائياً
            var user = await _userManager.FindByIdAsync(userId);
            if (!await _userManager.IsInRoleAsync(user, "Student"))
                await _userManager.AddToRoleAsync(user, "Student");

            await _enrollmentService.EnrollAsync(userId, courseId);
            return RedirectToAction(nameof(Watch), new { id = courseId });
        }

        [Authorize]
        public async Task<IActionResult> Watch(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (!await _enrollmentService.IsEnrolledAsync(userId, id))
                return RedirectToAction(nameof(Details), new { id });

            var course = await _courseService.GetCourseWithLessonsAsync(id);
            var lessons = await _lessonService.GetLessonsWithProgressAsync(id, userId);

            ViewBag.Course = course;
            ViewBag.Lessons = lessons;

            return View();
        }

        [Authorize]
        public async Task<IActionResult> WatchLesson(int id)
        {
            var userId = _userManager.GetUserId(User);
            var lesson = await _lessonService.GetLessonByIdAsync(id);

            if (lesson == null) return NotFound();

            if (!await _enrollmentService.IsEnrolledAsync(userId, lesson.CourseId))
                return RedirectToAction(nameof(Details), new { id = lesson.CourseId });

            var lessons = await _lessonService.GetLessonsWithProgressAsync(lesson.CourseId, userId);

            ViewBag.Lesson = lesson;
            ViewBag.AllLessons = lessons.ToList();

            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> MarkComplete(int lessonId)
        {
            var userId = _userManager.GetUserId(User);
            var result = await _lessonService.MarkLessonCompleteAsync(userId, lessonId);
            return Json(new { success = result });
        }
    }
}