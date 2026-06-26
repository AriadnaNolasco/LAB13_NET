using LAB13.Models;
using Microsoft.EntityFrameworkCore;

namespace LAB13.Models
{
    public class SchoolContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAB1508-17\\SQLEXPRESS; Database=LAB13DB; " +
                "Integrated Security=True;Trust Server Certificate=True ");
        }
        public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        public DbSet<Grade> Grades { get; set; }
    }
}
