using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<FlashCard> FlashCards { get; set; }
        public DbSet<Task> Tasks { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<QuestionOption> QuestionOptions { get; set; }
        public DbSet<QuestionAnswer> QuestionAnswers { get; set; }
        public DbSet<QuizAttempt> QuizAttempts { get; set; }
        public DbSet<AttemptAnswer> AttemptAnswers { get; set; }
        public DbSet<PomodoroSession> PomodoroSessions { get; set; }
        public DbSet<PomodoroSettings> PomodoroSettings { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Note> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<FlashCard>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Question).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Answer).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.UserId).IsRequired();
                entity.HasIndex(e => e.UserId);
                
                // Relationship with User
                entity.HasOne(f => f.User)
                    .WithMany()
                    .HasForeignKey(f => f.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Task>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.FocusLevel).IsRequired();
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CreatedAt);
                
                // Relationship with User
                entity.HasOne(t => t.User)
                    .WithMany()
                    .HasForeignKey(t => t.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Quiz entities configuration
            modelBuilder.Entity<Quiz>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Subject).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CreatedAt);
                
                // Relationship with User
                entity.HasOne(q => q.User)
                    .WithMany()
                    .HasForeignKey(q => q.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Question>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Text).IsRequired().HasMaxLength(500);
                entity.Property(e => e.QuizId).IsRequired();
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Order).IsRequired();
                entity.HasIndex(e => e.QuizId);
                entity.HasIndex(e => e.Order);
                
                // Relationship with Quiz
                entity.HasOne(q => q.Quiz)
                    .WithMany(quiz => quiz.Questions)
                    .HasForeignKey(q => q.QuizId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<QuestionOption>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Text).IsRequired().HasMaxLength(200);
                entity.Property(e => e.QuestionId).IsRequired();
                entity.Property(e => e.Order).IsRequired();
                entity.HasIndex(e => e.QuestionId);
                entity.HasIndex(e => e.Order);
                
                // Relationship with Question
                entity.HasOne(o => o.Question)
                    .WithMany(q => q.Options)
                    .HasForeignKey(o => o.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<QuestionAnswer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Text).IsRequired().HasMaxLength(200);
                entity.Property(e => e.QuestionId).IsRequired();
                entity.HasIndex(e => e.QuestionId);
                
                // Relationship with Question
                entity.HasOne(a => a.Question)
                    .WithMany(q => q.Answers)
                    .HasForeignKey(a => a.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<QuizAttempt>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.QuizId).IsRequired();
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.StartedAt).IsRequired();
                entity.HasIndex(e => e.QuizId);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.StartedAt);
                
                // Relationships
                entity.HasOne(a => a.Quiz)
                    .WithMany(q => q.Attempts)
                    .HasForeignKey(a => a.QuizId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasOne(a => a.User)
                    .WithMany()
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<AttemptAnswer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.QuizAttemptId).IsRequired();
                entity.Property(e => e.QuestionId).IsRequired();
                entity.Property(e => e.UserAnswer).IsRequired();
                entity.Property(e => e.AnsweredAt).IsRequired();
                entity.HasIndex(e => e.QuizAttemptId);
                entity.HasIndex(e => e.QuestionId);
                
                // Relationships
                entity.HasOne(a => a.QuizAttempt)
                    .WithMany(attempt => attempt.Answers)
                    .HasForeignKey(a => a.QuizAttemptId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                entity.HasOne(a => a.Question)
                    .WithMany()
                    .HasForeignKey(a => a.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Pomodoro entities configuration
            modelBuilder.Entity<PomodoroSession>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.StartedAt).IsRequired();
                entity.Property(e => e.CurrentPhase).IsRequired();
                entity.Property(e => e.WorkDurationMinutes).IsRequired();
                entity.Property(e => e.ShortBreakMinutes).IsRequired();
                entity.Property(e => e.LongBreakMinutes).IsRequired();
                entity.Property(e => e.SessionsUntilLongBreak).IsRequired();
                entity.Property(e => e.CompletedWorkSessions).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.IsPaused).IsRequired();
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.StartedAt);
                entity.HasIndex(e => e.IsActive);
                
                // Relationship with User
                entity.HasOne(p => p.User)
                    .WithMany()
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PomodoroSettings>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.WorkDurationMinutes).IsRequired();
                entity.Property(e => e.ShortBreakMinutes).IsRequired();
                entity.Property(e => e.LongBreakMinutes).IsRequired();
                entity.Property(e => e.SessionsUntilLongBreak).IsRequired();
                entity.Property(e => e.AutoStartBreaks).IsRequired();
                entity.Property(e => e.AutoStartWork).IsRequired();
                entity.Property(e => e.PlaySounds).IsRequired();
                entity.Property(e => e.ShowNotifications).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
                entity.HasIndex(e => e.UserId).IsUnique();
                
                // Relationship with User
                entity.HasOne(s => s.User)
                    .WithMany()
                    .HasForeignKey(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Song>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Artist).IsRequired().HasMaxLength(100);
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
                entity.Property(e => e.FileSizeBytes).IsRequired();
                entity.Property(e => e.Duration).IsRequired();
                entity.Property(e => e.Genre).HasMaxLength(50);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Title);
                entity.HasIndex(e => e.Artist);
                entity.HasIndex(e => e.Genre);
                
                // Relationship with User
                entity.HasOne(s => s.User)
                    .WithMany()
                    .HasForeignKey(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Note>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Content).IsRequired();
                entity.Property(e => e.ContentType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
                entity.Property(e => e.IsPinned).IsRequired();
                entity.Property(e => e.FontSize).IsRequired();
                entity.Property(e => e.Tags).HasMaxLength(500);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => e.UpdatedAt);
                entity.HasIndex(e => e.IsPinned);
                
                // Relationship with User
                entity.HasOne(n => n.User)
                    .WithMany()
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class FlashCard
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation property - optional for creation
        public User? User { get; set; }
    }

    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public FocusLevel FocusLevel { get; set; }
        public bool IsCompleted { get; set; } = false;
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation property
        public User? User { get; set; }
    }

    public enum FocusLevel
    {
        Low,
        Medium,
        High
    }
}
