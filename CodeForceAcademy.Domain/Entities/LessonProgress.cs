namespace CodeForceAcademy.Domain.Entities
{
    public class LessonProgress
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int LessonId { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime? CompletedAt { get; set; }

        // Navigation
        public ApplicationUser User { get; set; }
        public Lesson Lesson { get; set; }
    }
}