using System.ComponentModel.DataAnnotations.Schema;

namespace Sem15.Models
{
    public class Grade
    {
        public int GradeID { get; set; }

        [Column(TypeName = "varchar(45)")]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "varchar(45)")]
        public string Description { get; set; } = string.Empty;

        public bool Estado { get; set; } = true;

        public List<Student> Students { get; set; } = new List<Student>();
    }
}
