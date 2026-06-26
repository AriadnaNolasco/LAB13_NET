using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LAB13.Models
{
    public class Enrollment
    {
        [Key]
        public int IdEnrollment { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [ForeignKey("Course")]
        public int CourseId { get; set; }

        public DateTime Date { get; set; }

        public Student? Student { get; set; }

        public Course? Course { get; set; }
    }
}
