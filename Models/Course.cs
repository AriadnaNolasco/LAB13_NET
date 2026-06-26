using System.ComponentModel.DataAnnotations;

namespace LAB13.Models
{
    public class Course
    {
        [Key]
        public int IdCourse { get; set; }

        [Required]
        [MaxLength(45)]
        public string Name { get; set; }

        public int Credit { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
