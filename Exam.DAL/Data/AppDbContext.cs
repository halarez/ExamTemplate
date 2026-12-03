
using Microsoft.EntityFrameworkCore;
using Exam.DAL.Models;

namespace Exam.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Register> Registers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Register>()
                .HasOne(r => r.Student)
                .WithMany(s => s.Registers)
                .HasForeignKey(r => r.StudentID);

            modelBuilder.Entity<Register>()
                .HasOne(r => r.Course)
                .WithMany(c => c.Registers)
                .HasForeignKey(r => r.CourseID);

            modelBuilder.Entity<Register>()
                .HasOne(r => r.Semester)
                .WithMany(s => s.Registers)
                .HasForeignKey(r => r.SemesterID);

            modelBuilder.Entity<Register>()
                .HasIndex(r => new
                {
                    r.StudentID,
                    r.CourseID,
                    r.SemesterID
                }).IsUnique();
        }
    }
}
