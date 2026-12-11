using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Models;

namespace StudentMvcLab.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Course>()
            .HasOne(c => c.Department)
            .WithMany(d => d.Courses)
            .HasForeignKey(c => c.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Computer Studies" },
            new Department { Id = 2, Name = "Business" },
            new Department { Id = 3, Name = "Engineering" },
            new Department { Id = 4, Name = "Arts and Sciences" });

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "ADET - Application Development and Emerging Technologies", DepartmentId = 1 },
            new Course { Id = 2, Title = "OOP - Object-Oriented Programming", DepartmentId = 1 },
            new Course { Id = 3, Title = "Database Management Systems", DepartmentId = 1 },
            new Course { Id = 4, Title = "Financial Accounting", DepartmentId = 2 },
            new Course { Id = 5, Title = "Principles of Marketing", DepartmentId = 2 },
            new Course { Id = 6, Title = "Engineering Drawing", DepartmentId = 3 });

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, Name = "Ana Reyes", Course = "BSIT", Age = 20 },
            new Student { Id = 2, Name = "Ben Cruz", Course = "BSIT", Age = 21 },
            new Student { Id = 3, Name = "Carla Santos", Course = "BSBA", Age = 19 },
            new Student { Id = 4, Name = "Dan Lim", Course = "BSCE", Age = 22 },
            new Student { Id = 5, Name = "Ella Tan", Course = "BSIT", Age = 20 });

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { Id = 1, StudentId = 1, CourseId = 1 },
            new Enrollment { Id = 2, StudentId = 1, CourseId = 2 },
            new Enrollment { Id = 3, StudentId = 1, CourseId = 3 },
            new Enrollment { Id = 4, StudentId = 2, CourseId = 1 },
            new Enrollment { Id = 5, StudentId = 2, CourseId = 2 },
            new Enrollment { Id = 6, StudentId = 3, CourseId = 4 },
            new Enrollment { Id = 7, StudentId = 3, CourseId = 5 },
            new Enrollment { Id = 8, StudentId = 4, CourseId = 6 },
            new Enrollment { Id = 9, StudentId = 4, CourseId = 3 },
            new Enrollment { Id = 10, StudentId = 2, CourseId = 3 });
    }
}