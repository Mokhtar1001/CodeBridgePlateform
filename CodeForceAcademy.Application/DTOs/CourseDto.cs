using Microsoft.AspNetCore.Http;

namespace CodeForceAcademy.Application.DTOs
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Level { get; set; }
        public int DurationHours { get; set; }
        public string ImageUrl { get; set; }
        public int LessonsCount { get; set; }
        public int EnrolledCount { get; set; }
    }

    public class CreateCourseDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Level { get; set; }
        public int DurationHours { get; set; }
        public IFormFile Image { get; set; }
    }
}