using Microsoft.EntityFrameworkCore;
using TrainingService.Data; // Твій namespace моделей

namespace TrainingService.Data
{
    public class AppDbContext : DbContext
    {
        // ==================== ТАБЛИЦІ ====================

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Program> Programs { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<UserProgram> UserPrograms { get; set; }
        public DbSet<UserCourse> UserCourses { get; set; }
        public DbSet<CourseMaterial> CourseMaterials { get; set; }
        public DbSet<Progress> Progresses { get; set; }
        public DbSet<Tests> Tests { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Keyword> Keywords { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<UserAnswer> UserAnswers { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<OperationLog> OperationLogs { get; set; }

        // ==================== КОНСТРУКТОРИ ====================

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public AppDbContext()
        {
        }

        // ==================== НАЛАШТУВАННЯ ПІДКЛЮЧЕННЯ ====================

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=(local)\\NIKOSQLSERVER;Database=TrainingPlatformDB;Trusted_Connection=True;TrustServerCertificate=True;"
                );
            }
        }

        // ==================== НАЛАШТУВАННЯ МОДЕЛЕЙ ====================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========== COMPOSITE PRIMARY KEYS ==========

            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserProgram>()
                .HasKey(up => new { up.UserId, up.ProgramId });

            modelBuilder.Entity<UserCourse>()
                .HasKey(uc => new { uc.UserId, uc.CourseId });

            // ========== ЗВ'ЯЗКИ ==========

            // UserRole → User
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserRole → Role
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Roles)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Program → Creator (User) - ВАЖЛИВО!
            modelBuilder.Entity<Program>()
                .HasOne(p => p.Creator)
                .WithMany(u => u.CreatedPrograms)
                .HasForeignKey(p => p.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Course → Program (Optional)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Program)
                .WithMany(p => p.Courses)
                .HasForeignKey(c => c.ProgramId)
                .OnDelete(DeleteBehavior.SetNull);

            // Course → Trainer (User) - КРИТИЧНО!
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Trainer)
                .WithMany(u => u.TrainedCourses)
                .HasForeignKey(c => c.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Course → Creator (User) - КРИТИЧНО!
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Creator)
                .WithMany(u => u.CreatedCourses)
                .HasForeignKey(c => c.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // UserProgram → User
            modelBuilder.Entity<UserProgram>()
                .HasOne(up => up.User)
                .WithMany(u => u.UserPrograms)
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserProgram → Program
            modelBuilder.Entity<UserProgram>()
                .HasOne(up => up.Program)
                .WithMany(p => p.UserPrograms)
                .HasForeignKey(up => up.ProgramId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserCourse → User
            modelBuilder.Entity<UserCourse>()
                .HasOne(uc => uc.User)
                .WithMany(u => u.UserCourses)
                .HasForeignKey(uc => uc.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserCourse → Course
            modelBuilder.Entity<UserCourse>()
                .HasOne(uc => uc.Course)
                .WithMany(c => c.UserCourses)
                .HasForeignKey(uc => uc.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // CourseMaterial → Course
            modelBuilder.Entity<CourseMaterial>()
                .HasOne(cm => cm.Course)
                .WithMany(c => c.CourseMaterials)
                .HasForeignKey(cm => cm.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Progress → User
            modelBuilder.Entity<Progress>()
                .HasOne(p => p.User)
                .WithMany(u => u.Progresses)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Progress → CourseMaterial
            modelBuilder.Entity<Progress>()
                .HasOne(p => p.Material)
                .WithMany(m => m.Progresses)
                .HasForeignKey(p => p.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique constraint для Progress
            modelBuilder.Entity<Progress>()
                .HasIndex(p => new { p.UserId, p.MaterialId })
                .IsUnique();

            // Test → Course
            modelBuilder.Entity<Tests>()
                .HasOne(t => t.Course)
                .WithMany(c => c.Tests)
                .HasForeignKey(t => t.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Question → Test
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Test)
                .WithMany(t => t.Questions)
                .HasForeignKey(q => q.TestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Answer → Question
            modelBuilder.Entity<Answer>()
                .HasOne(a => a.Question)
                .WithMany(q => q.Answers)
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Keyword → Question
            modelBuilder.Entity<Keyword>()
                .HasOne(k => k.Question)
                .WithMany(q => q.Keywords)
                .HasForeignKey(k => k.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // TestResult → User
            modelBuilder.Entity<TestResult>()
                .HasOne(tr => tr.User)
                .WithMany(u => u.TestResults)
                .HasForeignKey(tr => tr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // TestResult → Test
            modelBuilder.Entity<TestResult>()
                .HasOne(tr => tr.Test)
                .WithMany(t => t.TestResults)
                .HasForeignKey(tr => tr.TestId)
                .OnDelete(DeleteBehavior.Restrict);

            // UserAnswer → TestResult
            modelBuilder.Entity<UserAnswer>()
                .HasOne(ua => ua.TestResult)
                .WithMany(tr => tr.UserAnswers)
                .HasForeignKey(ua => ua.ResultId)
                .OnDelete(DeleteBehavior.Cascade);

            // UserAnswer → Question
            modelBuilder.Entity<UserAnswer>()
                .HasOne(ua => ua.Question)
                .WithMany(q => q.UserAnswers)
                .HasForeignKey(ua => ua.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            // UserAnswer → Answer (Optional)
            modelBuilder.Entity<UserAnswer>()
                .HasOne(ua => ua.Answer)
                .WithMany(a => a.UserAnswers)
                .HasForeignKey(ua => ua.AnswerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Certificate → User
            modelBuilder.Entity<Certificate>()
                .HasOne(c => c.User)
                .WithMany(u => u.Certificates)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Certificate → Course
            modelBuilder.Entity<Certificate>()
                .HasOne(c => c.Course)
                .WithMany(co => co.Certificates)
                .HasForeignKey(c => c.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // OperationLog → User (Optional)
            modelBuilder.Entity<OperationLog>()
                .HasOne(ol => ol.User)
                .WithMany(u => u.OperationLogs)
                .HasForeignKey(ol => ol.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ========== UNIQUE CONSTRAINTS ==========

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ========== SEED DATA ==========

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Адміністратор" },
                new Role { RoleId = 2, RoleName = "Тренер" },
                new Role { RoleId = 3, RoleName = "Співробітник" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FullName = "Адміністратор Системи",
                    Email = "admin@trainingplatform.com",
                    Phone = "+380501234567",
                    PasswordHash = "0192023A7BBD73250516F069DF18B500", // admin123
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            modelBuilder.Entity<UserRole>().HasData(
                new UserRole { UserId = 1, RoleId = 1 }
            );
        }
    }
}