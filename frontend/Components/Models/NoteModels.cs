namespace FocusNest.Components.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ContentType { get; set; } = "text/plain";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsPinned { get; set; }
        public string? Tags { get; set; }
        public int FontSize { get; set; }
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
    }

    public class NoteList
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ContentPreview { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsPinned { get; set; }
        public string? Tags { get; set; }
        public int FontSize { get; set; }
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
    }

    public class CreateNoteRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ContentType { get; set; } = "text/plain";
        public bool IsPinned { get; set; } = false;
        public string? Tags { get; set; }
        public int FontSize { get; set; } = 16;
    }

    public class UpdateNoteRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ContentType { get; set; } = "text/plain";
        public bool IsPinned { get; set; } = false;
        public string? Tags { get; set; }
        public int FontSize { get; set; } = 16;
    }
}
