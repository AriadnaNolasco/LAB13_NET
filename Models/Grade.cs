using System.ComponentModel.DataAnnotations;

namespace LAB13.Models
{
    public class Grade
    {
        [Key]
        public int IdGrade { get; set; }

        [Required]
        [MaxLength(45)]
        public string Name { get; set; }

        [MaxLength(45)]
        public string Description { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<Student>? Students { get; set; }
    }
}
