using CodeForceAcademy.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeForceAcademy.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly CourseService _courseService;
        private readonly EnrollmentService _enrollmentService;

        public DashboardController(CourseService courseService, EnrollmentService enrollmentService)
        {
            _courseService = courseService;
            _enrollmentService = enrollmentService;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            ViewBag.TotalCourses = courses.Count();
            ViewBag.TotalStudents = 0; // ممكن تضيف لاحقاً
            return View();
        }
    }
}