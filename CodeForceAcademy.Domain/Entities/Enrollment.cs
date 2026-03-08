namespace CodeForceAcademy.Domain.Entities
{
    public class Enrollment
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int CourseId { get; set; }
        public double ProgressPercentage { get; set; } = 0;
        public DateTime EnrolledAt { get; set; } = DateTime.Now;

        // Navigation
        public ApplicationUser User { get; set; }
        public Course Course { get; set; }
    }
}