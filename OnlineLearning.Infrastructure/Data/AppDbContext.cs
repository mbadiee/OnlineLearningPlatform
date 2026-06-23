using Microsoft.EntityFrameworkCore;
using OnlineLearning.Domain.Entities;

namespace OnlineLearning.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            e.Property(u => u.Role).HasMaxLength(20);
        });

        // Course
        modelBuilder.Entity<Course>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Title).IsRequired().HasMaxLength(200);
            e.Property(c => c.Price).HasColumnType("decimal(18,2)");
            e.HasOne(c => c.Instructor)
             .WithMany(u => u.CreatedCourses)
             .HasForeignKey(c => c.InstructorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Section
        modelBuilder.Entity<Section>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Title).IsRequired().HasMaxLength(200);
            e.HasOne(s => s.Course)
             .WithMany(c => c.Sections)
             .HasForeignKey(s => s.CourseId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Lesson
        modelBuilder.Entity<Lesson>(e =>
        {
            e.HasKey(l => l.Id);
            e.Property(l => l.Title).IsRequired().HasMaxLength(200);
            e.HasOne(l => l.Section)
             .WithMany(s => s.Lessons)
             .HasForeignKey(l => l.SectionId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Enrollment - جلوگیری از ثبت‌نام دوباره
        modelBuilder.Entity<Enrollment>(e =>
        {
            e.HasKey(en => en.Id);
            e.HasIndex(en => new { en.UserId, en.CourseId }).IsUnique();
            e.HasOne(en => en.User)
             .WithMany(u => u.Enrollments)
             .HasForeignKey(en => en.UserId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(en => en.Course)
             .WithMany(c => c.Enrollments)
             .HasForeignKey(en => en.CourseId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // LessonProgress
        modelBuilder.Entity<LessonProgress>(e =>
        {
            e.HasKey(lp => lp.Id);
            e.HasIndex(lp => new { lp.UserId, lp.LessonId }).IsUnique();
        });

        // Review - هر کاربر فقط یک نظر برای هر دوره
        modelBuilder.Entity<Review>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasIndex(r => new { r.UserId, r.CourseId }).IsUnique();
            e.Property(r => r.Rating).IsRequired();
            e.HasOne(r => r.User)
             .WithMany(u => u.Reviews)
             .HasForeignKey(r => r.UserId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Course)
             .WithMany(c => c.Reviews)
             .HasForeignKey(r => r.CourseId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}