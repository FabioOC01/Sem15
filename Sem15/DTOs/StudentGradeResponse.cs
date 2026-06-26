namespace Sem15.DTOs
{
    public class StudentGradeResponse
    {
        public int IdStudent { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public int IdGrade { get; set; }
        public string GradeName { get; set; } = string.Empty;
        public string GradeDescription { get; set; } = string.Empty;
    }
}
