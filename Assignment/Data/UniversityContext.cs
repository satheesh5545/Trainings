using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Assignment.Data
{
    public class UniversityContext : DbContext
    {
        public UniversityContext(DbContextOptions<UniversityContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Composite key for Enrollment
            modelBuilder.Entity<Enrollment>()
                .HasKey(e => new { e.StudentId, e.CourseId });

            // 1-to-Many: Department -> Courses
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Courses)
                .WithOne(c => c.Department)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Many-to-Many: Student <-> Course via Enrollment
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, Name = "Computer Science" },
                new Department { DepartmentId = 2, Name = "Mathematics" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, Title = "Algorithms", DepartmentId = 1 },
                new Course { CourseId = 2, Title = "Calculus", DepartmentId = 2 }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, Name = "Alice" },
                new Student { StudentId = 2, Name = "Bob" }
            );

            modelBuilder.Entity<Enrollment>().HasData(
                new { StudentId = 1, CourseId = 1, EnrollmentDate = DateTime.Parse("2023-09-01"), Grade = "A" },
                new { StudentId = 1, CourseId = 2, EnrollmentDate = DateTime.Parse("2023-09-01"), Grade = "B" },
                new { StudentId = 2, CourseId = 2, EnrollmentDate = DateTime.Parse("2023-09-01"), Grade = "A" }
            );
        }
    }

    // Entity classes (place in separate files if desired)
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = default!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }

    public class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = default!;
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = default!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; } = default!;
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }

    public class Enrollment
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string? Grade { get; set; }
        public Student Student { get; set; } = default!;
        public Course Course { get; set; } = default!;
    }
}
