using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using backend;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous] // Temporarily allow anonymous access for testing
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Task/test
        [HttpGet("test")]
        public ActionResult<string> Test()
        {
            return Ok("TaskController is working!");
        }

        // GET: api/Task
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Task>>> GetTasks()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var tasks = await _context.Tasks
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Ok(tasks);
        }

        // GET: api/Task/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Task>> GetTask(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // POST: api/Task
        [HttpPost]
        public async Task<ActionResult<Task>> CreateTask(Task task)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            // Check daily task limit (5 tasks per day)
            var today = DateTime.UtcNow.Date;
            var todayTaskCount = await _context.Tasks
                .Where(t => t.UserId == userId && t.CreatedAt.Date == today)
                .CountAsync();

            if (todayTaskCount >= 5)
            {
                return BadRequest(new { message = "Daily task limit reached. You can only create up to 5 tasks per day." });
            }

            task.UserId = userId.Value;
            task.CreatedAt = DateTime.UtcNow;
            task.UpdatedAt = DateTime.UtcNow;

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        // PUT: api/Task/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, Task taskUpdate)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var existingTask = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (existingTask == null)
                return NotFound();

            existingTask.Title = taskUpdate.Title;
            existingTask.Description = taskUpdate.Description;
            existingTask.FocusLevel = taskUpdate.FocusLevel;
            existingTask.IsCompleted = taskUpdate.IsCompleted;
            existingTask.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaskExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/Task/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null)
                return NotFound();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/Task/5/complete
        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> ToggleTaskCompletion(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null)
                return NotFound();

            task.IsCompleted = !task.IsCompleted;
            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { isCompleted = task.IsCompleted });
        }

        // GET: api/Task/daily-count
        [HttpGet("daily-count")]
        public async Task<ActionResult<object>> GetDailyTaskCount()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var today = DateTime.UtcNow.Date;
            var todayTaskCount = await _context.Tasks
                .Where(t => t.UserId == userId && t.CreatedAt.Date == today)
                .CountAsync();

            return Ok(new { 
                todayTaskCount, 
                remainingTasks = 5 - todayTaskCount,
                limit = 5
            });
        }

        private bool TaskExists(int id)
        {
            return _context.Tasks.Any(e => e.Id == id);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
                return userId;
            return null;
        }
    }
}
