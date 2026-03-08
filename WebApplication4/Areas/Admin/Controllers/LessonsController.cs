using CodeForceAcademy.Application.DTOs;
using CodeForceAcademy.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CodeForceAcademy.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LessonsController : Controller
    {
        private readonly LessonService _lessonService;

        public LessonsController(LessonService lessonService) =>
            _lessonService = lessonService;

        public async Task<IActionResult> Index(int courseId)
        {
            var lessons = await _lessonService.GetLessonsWithProgressAsync(courseId, "");
            ViewBag.CourseId = courseId;
            return View(lessons);
        }

        public IActionResult Create(int courseId)
        {
            ViewBag.CourseId = courseId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLessonDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            await _lessonService.CreateLessonAsync(dto);
            return RedirectToAction(nameof(Index), new { courseId = dto.CourseId });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var lesson = await _lessonService.GetLessonByIdAsync(id);
            if (lesson == null) return NotFound();
            return View(lesson);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CreateLessonDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            await _lessonService.UpdateLessonAsync(id, dto);
            return RedirectToAction(nameof(Index), new { courseId = dto.CourseId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, int courseId)
        {
            await _lessonService.DeleteLessonAsync(id);
            return RedirectToAction(nameof(Index), new { courseId });
        }
    }
}