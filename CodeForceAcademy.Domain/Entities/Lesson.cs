namespace CodeForceAcademy.Domain.Entities
{
    public class Lesson
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string DriveUrl { get; set; }      // Google Drive Link
        public string EmbedUrl { get; set; }      // Drive Embed URL (يُحسب تلقائياً)
        public int DurationMinutes { get; set; }
        public int OrderIndex { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public Course Course { get; set; }
        public ICollection<LessonProgress> Progresses { get; set; } = new List<LessonProgress>();
    }
}