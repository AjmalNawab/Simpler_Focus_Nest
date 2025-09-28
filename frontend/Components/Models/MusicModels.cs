using System.ComponentModel.DataAnnotations;

namespace FocusNest.Components.Models
{
    public class Song
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public TimeSpan Duration { get; set; }
        public string Genre { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string FileUrl { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string YouTubeId { get; set; } = string.Empty;
    }

    public class CreateSongRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Artist { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;
    }

    public class UpdateSongRequest
    {
        [StringLength(200)]
        public string? Title { get; set; }
        
        [StringLength(100)]
        public string? Artist { get; set; }
        
        [StringLength(50)]
        public string? Genre { get; set; }
    }

    public class SearchSongsRequest
    {
        public string? Query { get; set; }
        public string? Genre { get; set; }
        public string? Artist { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class SearchSongsResponse
    {
        public List<Song> Songs { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class MusicPlayerState
    {
        public Song? CurrentSong { get; set; }
        public bool IsPlaying { get; set; }
        public bool IsPaused { get; set; }
        public double CurrentTime { get; set; }
        public double Duration { get; set; }
        public double Volume { get; set; } = 0.7;
        public bool IsShuffled { get; set; }
        public bool IsRepeating { get; set; }
        public List<Song> Playlist { get; set; } = new();
        public int CurrentIndex { get; set; } = -1;
    }

    public class ExternalSong
    {
        public string VideoId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string ChannelTitle { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
    }
}
