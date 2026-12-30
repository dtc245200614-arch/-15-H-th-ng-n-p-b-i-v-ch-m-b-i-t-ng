using Microsoft.EntityFrameworkCore;

namespace Api;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Submission> Submissions => Set<Submission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Submission>()
            .HasOne<Assignment>()
            .WithMany()
            .HasForeignKey(s => s.AssignmentId);

        modelBuilder.Entity<Submission>()
            .HasOne<Student>()
            .WithMany()
            .HasForeignKey(s => s.StudentId);
    }
}