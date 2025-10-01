using Microsoft.EntityFrameworkCore;
using SchoolApp.Entities;

namespace SchoolApp.Database;

public class SchoolAppDbContext : DbContext
{
    public SchoolAppDbContext(DbContextOptions<SchoolAppDbContext> options) : base(options)
    {
    }

    public DbSet<Pupil> Pupils { get; set; }
    public DbSet<Teacher> Teachers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Teacher>()
            .HasKey(t => t.Id);

        modelBuilder.Entity<Teacher>()
            .Property(t => t.FirstName)
            .IsRequired();

        modelBuilder.Entity<Teacher>()
            .Property(t => t.LastName)
            .IsRequired();

        modelBuilder.Entity<Teacher>()
            .Property(t => t.Sex)
            .IsRequired();

        modelBuilder.Entity<Teacher>()
            .Property(t => t.Subject)
            .IsRequired();

        // Pupil
        modelBuilder.Entity<Pupil>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Pupil>()
            .Property(t => t.FirstName)
            .IsRequired();

        modelBuilder.Entity<Pupil>()
            .Property(t => t.LastName)
            .IsRequired();

        modelBuilder.Entity<Pupil>()
            .Property(t => t.Sex)
            .IsRequired();

        modelBuilder.Entity<Pupil>()
            .Property(t => t.ClassNo)
            .IsRequired();
    }
}