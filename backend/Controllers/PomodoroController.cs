using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PomodoroController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PomodoroController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/pomodoro/settings
        [HttpGet("settings")]
        public async Task<ActionResult<PomodoroSettingsResponse>> GetSettings()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access Pomodoro settings");
            }

            var settings = await _context.PomodoroSettings
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (settings == null)
            {
                // Create default settings if none exist
                settings = new PomodoroSettings
                {
                    UserId = userId.Value,
                    WorkDurationMinutes = 25,
                    ShortBreakMinutes = 5,
                    LongBreakMinutes = 15,
                    SessionsUntilLongBreak = 4,
                    AutoStartBreaks = true,
                    AutoStartWork = true,
                    PlaySounds = true,
                    ShowNotifications = true
                };

                _context.PomodoroSettings.Add(settings);
                await _context.SaveChangesAsync();
            }

            return Ok(new PomodoroSettingsResponse
            {
                Id = settings.Id,
                WorkDurationMinutes = settings.WorkDurationMinutes,
                ShortBreakMinutes = settings.ShortBreakMinutes,
                LongBreakMinutes = settings.LongBreakMinutes,
                SessionsUntilLongBreak = settings.SessionsUntilLongBreak,
                AutoStartBreaks = settings.AutoStartBreaks,
                AutoStartWork = settings.AutoStartWork,
                PlaySounds = settings.PlaySounds,
                ShowNotifications = settings.ShowNotifications,
                CreatedAt = settings.CreatedAt,
                UpdatedAt = settings.UpdatedAt
            });
        }

        // PUT: api/pomodoro/settings
        [HttpPut("settings")]
        public async Task<ActionResult<PomodoroSettingsResponse>> UpdateSettings([FromBody] PomodoroSettingsRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to update Pomodoro settings");
            }

            var settings = await _context.PomodoroSettings
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (settings == null)
            {
                settings = new PomodoroSettings
                {
                    UserId = userId.Value,
                    CreatedAt = DateTime.UtcNow
                };
                _context.PomodoroSettings.Add(settings);
            }

            settings.WorkDurationMinutes = request.WorkDurationMinutes;
            settings.ShortBreakMinutes = request.ShortBreakMinutes;
            settings.LongBreakMinutes = request.LongBreakMinutes;
            settings.SessionsUntilLongBreak = request.SessionsUntilLongBreak;
            settings.AutoStartBreaks = request.AutoStartBreaks;
            settings.AutoStartWork = request.AutoStartWork;
            settings.PlaySounds = request.PlaySounds;
            settings.ShowNotifications = request.ShowNotifications;
            settings.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new PomodoroSettingsResponse
            {
                Id = settings.Id,
                WorkDurationMinutes = settings.WorkDurationMinutes,
                ShortBreakMinutes = settings.ShortBreakMinutes,
                LongBreakMinutes = settings.LongBreakMinutes,
                SessionsUntilLongBreak = settings.SessionsUntilLongBreak,
                AutoStartBreaks = settings.AutoStartBreaks,
                AutoStartWork = settings.AutoStartWork,
                PlaySounds = settings.PlaySounds,
                ShowNotifications = settings.ShowNotifications,
                CreatedAt = settings.CreatedAt,
                UpdatedAt = settings.UpdatedAt
            });
        }

        // GET: api/pomodoro/sessions/active
        [HttpGet("sessions/active")]
        public async Task<ActionResult<PomodoroSessionResponse>> GetActiveSession()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access this feature");
            }

            var session = await _context.PomodoroSessions
                .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive);

            if (session == null)
                return NotFound("No active Pomodoro session found");

            return Ok(MapToResponse(session));
        }

        // POST: api/pomodoro/sessions
        [HttpPost("sessions")]
        public async Task<ActionResult<PomodoroSessionResponse>> CreateSession([FromBody] CreatePomodoroSessionRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access this feature");
            }

            // Deactivate any existing active sessions
            var existingSessions = await _context.PomodoroSessions
                .Where(s => s.UserId == userId && s.IsActive)
                .ToListAsync();

            foreach (var session in existingSessions)
            {
                session.IsActive = false;
                session.CompletedAt = DateTime.UtcNow;
            }

            // Create new session
            var newSession = new PomodoroSession
            {
                UserId = userId.Value,
                StartedAt = DateTime.UtcNow,
                CurrentPhase = PomodoroPhase.Work,
                WorkDurationMinutes = request.WorkDurationMinutes,
                ShortBreakMinutes = request.ShortBreakMinutes,
                LongBreakMinutes = request.LongBreakMinutes,
                SessionsUntilLongBreak = request.SessionsUntilLongBreak,
                CompletedWorkSessions = 0,
                IsActive = true,
                IsPaused = false
            };

            _context.PomodoroSessions.Add(newSession);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetActiveSession), new { }, MapToResponse(newSession));
        }

        // PUT: api/pomodoro/sessions/{id}
        [HttpPut("sessions/{id}")]
        public async Task<ActionResult<PomodoroSessionResponse>> UpdateSession(int id, [FromBody] UpdatePomodoroSessionRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access this feature");
            }

            var session = await _context.PomodoroSessions
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (session == null)
                return NotFound();

            if (request.CurrentPhase.HasValue)
                session.CurrentPhase = request.CurrentPhase.Value;

            if (request.IsPaused.HasValue)
            {
                session.IsPaused = request.IsPaused.Value;
                if (request.IsPaused.Value)
                {
                    session.PausedAt = DateTime.UtcNow;
                }
                else if (session.PausedAt.HasValue)
                {
                    session.PausedDuration = (session.PausedDuration ?? TimeSpan.Zero) + 
                                           (DateTime.UtcNow - session.PausedAt.Value);
                    session.PausedAt = null;
                }
            }

            if (request.CompletedWorkSessions.HasValue)
                session.CompletedWorkSessions = request.CompletedWorkSessions.Value;

            if (request.TotalStudyTimeMinutes.HasValue)
                session.TotalStudyTimeMinutes = request.TotalStudyTimeMinutes.Value;

            if (request.TotalBreakTimeMinutes.HasValue)
                session.TotalBreakTimeMinutes = request.TotalBreakTimeMinutes.Value;

            await _context.SaveChangesAsync();

            return Ok(MapToResponse(session));
        }

        // DELETE: api/pomodoro/sessions/{id}
        [HttpDelete("sessions/{id}")]
        public async Task<ActionResult> CompleteSession(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access this feature");
            }

            var session = await _context.PomodoroSessions
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (session == null)
                return NotFound();

            session.IsActive = false;
            session.CompletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/pomodoro/sessions/history
        [HttpGet("sessions/history")]
        public async Task<ActionResult<List<PomodoroSessionResponse>>> GetSessionHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access this feature");
            }

            var sessions = await _context.PomodoroSessions
                .Where(s => s.UserId == userId && !s.IsActive)
                .OrderByDescending(s => s.StartedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => MapToResponse(s))
                .ToListAsync();

            return Ok(sessions);
        }

        // GET: api/pomodoro/statistics
        [HttpGet("statistics")]
        public async Task<ActionResult<object>> GetStatistics([FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return Unauthorized("Please log in to access this feature");
            }

            var query = _context.PomodoroSessions
                .Where(s => s.UserId == userId && !s.IsActive);

            if (fromDate.HasValue)
                query = query.Where(s => s.StartedAt >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(s => s.StartedAt <= toDate.Value);

            var sessions = await query.ToListAsync();

            var totalSessions = sessions.Count;
            var totalWorkSessions = sessions.Sum(s => s.CompletedWorkSessions);
            var totalWorkTime = sessions.Sum(s => s.CompletedWorkSessions * s.WorkDurationMinutes);
            var totalBreakTime = sessions.Sum(s => 
                s.CompletedWorkSessions * s.ShortBreakMinutes + 
                (s.CompletedWorkSessions / s.SessionsUntilLongBreak) * s.LongBreakMinutes);

            var averageSessionLength = totalSessions > 0 ? 
                sessions.Average(s => ((s.CompletedAt ?? DateTime.UtcNow) - s.StartedAt).TotalMinutes) : 0;

            return Ok(new
            {
                TotalSessions = totalSessions,
                TotalWorkSessions = totalWorkSessions,
                TotalWorkTimeMinutes = totalWorkTime,
                TotalBreakTimeMinutes = totalBreakTime,
                AverageSessionLengthMinutes = Math.Round(averageSessionLength, 2),
                FromDate = fromDate,
                ToDate = toDate
            });
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }

        private static PomodoroSessionResponse MapToResponse(PomodoroSession session)
        {
            return new PomodoroSessionResponse
            {
                Id = session.Id,
                CurrentPhase = session.CurrentPhase,
                WorkDurationMinutes = session.WorkDurationMinutes,
                ShortBreakMinutes = session.ShortBreakMinutes,
                LongBreakMinutes = session.LongBreakMinutes,
                SessionsUntilLongBreak = session.SessionsUntilLongBreak,
                CompletedWorkSessions = session.CompletedWorkSessions,
                IsActive = session.IsActive,
                IsPaused = session.IsPaused,
                StartedAt = session.StartedAt,
                CompletedAt = session.CompletedAt,
                PausedDuration = session.PausedDuration,
                TotalStudyTimeMinutes = session.TotalStudyTimeMinutes,
                TotalBreakTimeMinutes = session.TotalBreakTimeMinutes
            };
        }
    }
}
