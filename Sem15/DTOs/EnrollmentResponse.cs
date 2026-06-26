namespace Sem15.DTOs
{
    public class EnrollmentResponse
    {
        public int IdEnrollment { get; set; }
        public DateTime Date { get; set; }

        public int IdStudent { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public int IdCourse { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public int Credit { get; set; }
    }
}
