namespace CodeForceAcademy.Application.DTOs
{
    public class LessonDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string DriveUrl { get; set; }
        public string EmbedUrl { get; set; }
        public int DurationMinutes { get; set; }
        public int OrderIndex { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class CreateLessonDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string DriveUrl { get; set; }
        public int DurationMinutes { get; set; }
    }
}