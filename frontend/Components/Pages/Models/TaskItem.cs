namespace FocusNest.Components.Pages.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int UserId { get; set; }

        public enum FocusLevels
        {
            Low, Medium, High
        }

        public FocusLevels FocusLevel { get; set; }
    }
}
