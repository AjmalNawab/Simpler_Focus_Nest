using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ContentType { get; set; } = "text/plain"; // text/plain or text/html for rich text
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsPinned { get; set; } = false;
        public string? Tags { get; set; } // Comma-separated tags
        public int FontSize { get; set; } = 16;
        
        // Navigation property
        public User? User { get; set; }
    }

    // DTOs for API requests/responses
    public class CreateNoteRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        public string ContentType { get; set; } = "text/plain";
        
        public bool IsPinned { get; set; } = false;
        
        public string? Tags { get; set; }
        
        public int FontSize { get; set; } = 16;
    }

    public class UpdateNoteRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        public string ContentType { get; set; } = "text/plain";
        
        public bool IsPinned { get; set; } = false;
        
        public string? Tags { get; set; }
        
        public int FontSize { get; set; } = 16;
    }

    public class NoteResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsPinned { get; set; }
        public string? Tags { get; set; }
        public int FontSize { get; set; }
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
    }

    public class NoteListResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ContentPreview { get; set; } = string.Empty; // First 100 characters
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsPinned { get; set; }
        public string? Tags { get; set; }
        public int FontSize { get; set; }
        public int WordCount { get; set; }
        public int CharacterCount { get; set; }
    }
}
