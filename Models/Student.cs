using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LAB13.Models
{
    public class Student
    {
        [Key]
        public int IdStudent { get; set; }

        [ForeignKey("Grade")]
        public int GradeId { get; set; }

        [Required]
        [MaxLength(45)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(45)]
        public string LastName { get; set; }

        [MaxLength(45)]
        public string Phone { get; set; }

        [MaxLength(45)]
        public string Email { get; set; }

        public Grade? Grade { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
