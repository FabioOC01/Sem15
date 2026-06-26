using System.ComponentModel.DataAnnotations.Schema;

namespace Sem15.Models
{
    public class Course
    {
        public int CourseID { get; set; }

        [Column(TypeName = "varchar(45)")]
        public string Name { get; set; } = string.Empty;

        public int Credit { get; set; }

        public bool Estado { get; set; } = true;

        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
