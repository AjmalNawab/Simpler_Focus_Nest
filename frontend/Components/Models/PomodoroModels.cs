using System.ComponentModel.DataAnnotations;

namespace FocusNest.Components.Models
{
    public class PomodoroSession
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public PomodoroPhase CurrentPhase { get; set; } = PomodoroPhase.Work;
        public int WorkDurationMinutes { get; set; } = 25;
        public int ShortBreakMinutes { get; set; } = 5;
        public int LongBreakMinutes { get; set; } = 15;
        public int SessionsUntilLongBreak { get; set; } = 4;
        public int CompletedWorkSessions { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public bool IsPaused { get; set; } = false;
        public DateTime? PausedAt { get; set; }
        public TimeSpan? PausedDuration { get; set; }
        
        // Total time tracking
        public int TotalStudyTimeMinutes { get; set; } = 0;
        public int TotalBreakTimeMinutes { get; set; } = 0;
        
        // Navigation property
        public User? User { get; set; }
    }

    public class PomodoroSettings
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int WorkDurationMinutes { get; set; } = 25;
        public int ShortBreakMinutes { get; set; } = 5;
        public int LongBreakMinutes { get; set; } = 15;
        public int SessionsUntilLongBreak { get; set; } = 4;
        public bool AutoStartBreaks { get; set; } = true;
        public bool AutoStartWork { get; set; } = true;
        public bool PlaySounds { get; set; } = true;
        public bool ShowNotifications { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation property
        public User? User { get; set; }
    }

    public enum PomodoroPhase
    {
        Work = 1,
        ShortBreak = 2,
        LongBreak = 3
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // DTOs for API requests/responses
    public class CreatePomodoroSessionRequest
    {
        public int WorkDurationMinutes { get; set; } = 25;
        public int ShortBreakMinutes { get; set; } = 5;
        public int LongBreakMinutes { get; set; } = 15;
        public int SessionsUntilLongBreak { get; set; } = 4;
    }

    public class UpdatePomodoroSessionRequest
    {
        public PomodoroPhase? CurrentPhase { get; set; }
        public bool? IsPaused { get; set; }
        public int? CompletedWorkSessions { get; set; }
        public int? TotalStudyTimeMinutes { get; set; }
        public int? TotalBreakTimeMinutes { get; set; }
    }

    public class PomodoroSessionResponse
    {
        public int Id { get; set; }
        public PomodoroPhase CurrentPhase { get; set; }
        public int WorkDurationMinutes { get; set; }
        public int ShortBreakMinutes { get; set; }
        public int LongBreakMinutes { get; set; }
        public int SessionsUntilLongBreak { get; set; }
        public int CompletedWorkSessions { get; set; }
        public bool IsActive { get; set; }
        public bool IsPaused { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public TimeSpan? PausedDuration { get; set; }
        public int TotalStudyTimeMinutes { get; set; }
        public int TotalBreakTimeMinutes { get; set; }
        public bool IsLongBreakDue => CompletedWorkSessions > 0 && CompletedWorkSessions % SessionsUntilLongBreak == 0;
    }

    public class PomodoroSettingsRequest
    {
        [Range(1, 120)]
        public int WorkDurationMinutes { get; set; } = 25;
        
        [Range(1, 60)]
        public int ShortBreakMinutes { get; set; } = 5;
        
        [Range(1, 120)]
        public int LongBreakMinutes { get; set; } = 15;
        
        [Range(1, 10)]
        public int SessionsUntilLongBreak { get; set; } = 4;
        
        public bool AutoStartBreaks { get; set; } = true;
        public bool AutoStartWork { get; set; } = true;
        public bool PlaySounds { get; set; } = true;
        public bool ShowNotifications { get; set; } = true;
    }

    public class PomodoroSettingsResponse
    {
        public int Id { get; set; }
        public int WorkDurationMinutes { get; set; }
        public int ShortBreakMinutes { get; set; }
        public int LongBreakMinutes { get; set; }
        public int SessionsUntilLongBreak { get; set; }
        public bool AutoStartBreaks { get; set; }
        public bool AutoStartWork { get; set; }
        public bool PlaySounds { get; set; }
        public bool ShowNotifications { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
