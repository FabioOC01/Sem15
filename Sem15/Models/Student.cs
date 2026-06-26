using System.ComponentModel.DataAnnotations.Schema;

namespace Sem15.Models
{
    public class Student
    {
        public int StudentID { get; set; }

        public int GradeID { get; set; }
        public Grade? Grade { get; set; }

        [Column(TypeName = "varchar(45)")]
        public string FirstName { get; set; } = string.Empty;

        [Column(TypeName = "varchar(45)")]
        public string LastName { get; set; } = string.Empty;

        [Column(TypeName = "varchar(45)")]
        public string Phone { get; set; } = string.Empty;

        [Column(TypeName = "varchar(45)")]
        public string Email { get; set; } = string.Empty;

        public bool Estado { get; set; } = true;

        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
