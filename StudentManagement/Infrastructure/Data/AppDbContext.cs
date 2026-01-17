using Microsoft.EntityFrameworkCore;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Class> Classes { get; set; }
    public DbSet<Student> Students { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure Class entity
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Description).IsRequired();
        });
        
        // Configure Student entity
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired();
            entity.Property(e => e.Email).IsRequired();
            entity.Property(e => e.DateOfBirth).IsRequired();
            
            // Foreign key relationship
            entity.HasOne(s => s.Class)
                  .WithMany(c => c.Students)
                  .HasForeignKey(s => s.ClassId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
        
        // Seed data
        modelBuilder.Entity<Class>().HasData(
            new Class { Id = 1, Name = "Lớp 12A1", Description = "Lớp 12 chuyên Toán" },
            new Class { Id = 2, Name = "Lớp 12A2", Description = "Lớp 12 chuyên Lý" }
        );
        
        modelBuilder.Entity<Student>().HasData(
            new Student 
            { 
                Id = 1, 
                FullName = "Nguyễn Văn A", 
                Email = "nva@example.com", 
                DateOfBirth = new DateTime(2005, 5, 15),
                ClassId = 1 
            },
            new Student 
            { 
                Id = 2, 
                FullName = "Trần Thị B", 
                Email = "ttb@example.com", 
                DateOfBirth = new DateTime(2005, 8, 20),
                ClassId = 1 
            }
        );
    }
}
