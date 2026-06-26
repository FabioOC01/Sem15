using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sem15.Data;
using Sem15.DTOs;
using Sem15.Models;

namespace Sem15.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Crear(StudentRequest request)
        {
            Student e = new Student
            {
                GradeID = request.GradeID,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                Email = request.Email,
                Estado = true
            };

            _context.Students.Add(e);
            _context.SaveChanges();

            return Ok("Estudiante creado correctamente");
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            Student? e = _context.Students.FirstOrDefault(x => x.StudentID == id && x.Estado == true);

            if (e == null)
            {
                return NotFound("No se encontro el estudiante");
            }

            e.Estado = false;
            _context.Students.Update(e);
            _context.SaveChanges();

            return Ok("Estudiante eliminado correctamente");
        }

        [HttpGet("BuscarPorDatos")]
        public IActionResult BuscarPorDatos(string firstName = "", string lastName = "", string email = "")
        {
            List<Student> estudiantes = _context.Students
                .Where(x => x.Estado == true
                         && x.FirstName.Contains(firstName)
                         && x.LastName.Contains(lastName)
                         && x.Email.Contains(email))
                .OrderByDescending(x => x.LastName)
                .ToList();

            List<StudentResponse> lista = new List<StudentResponse>();

            foreach (Student e in estudiantes)
            {
                lista.Add(new StudentResponse
                {
                    IdStudent = e.StudentID,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Phone = e.Phone,
                    Email = e.Email
                });
            }

            return Ok(lista);
        }

        [HttpGet("BuscarPorNombreYGrado")]
        public IActionResult BuscarPorNombreYGrado(string firstName = "", string gradeName = "")
        {
            List<Student> estudiantes = _context.Students
                .Include(x => x.Grade)
                .Where(x => x.Estado == true
                         && x.FirstName.Contains(firstName)
                         && x.Grade != null
                         && x.Grade.Name.Contains(gradeName))
                .OrderByDescending(x => x.FirstName)
                .ToList();

            List<StudentGradeResponse> lista = new List<StudentGradeResponse>();

            foreach (Student e in estudiantes)
            {
                lista.Add(new StudentGradeResponse
                {
                    IdStudent = e.StudentID,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Phone = e.Phone,
                    Email = e.Email,
                    IdGrade = e.Grade!.GradeID,
                    GradeName = e.Grade.Name,
                    GradeDescription = e.Grade.Description
                });
            }

            return Ok(lista);
        }

        [HttpGet("MatriculadosPorCurso")]
        public IActionResult MatriculadosPorCurso(string courseName = "")
        {
            List<Enrollment> matriculas = _context.Enrollments
                .Include(x => x.Student)
                .Include(x => x.Course)
                .Where(x => x.Estado == true
                         && x.Student != null && x.Student.Estado == true
                         && x.Course != null && x.Course.Name.Contains(courseName))
                .OrderBy(x => x.Course!.Name)
                .ThenBy(x => x.Student!.LastName)
                .ToList();

            List<EnrollmentResponse> lista = new List<EnrollmentResponse>();

            foreach (Enrollment m in matriculas)
            {
                lista.Add(new EnrollmentResponse
                {
                    IdEnrollment = m.EnrollmentID,
                    Date = m.Date,
                    IdStudent = m.Student!.StudentID,
                    FirstName = m.Student.FirstName,
                    LastName = m.Student.LastName,
                    Email = m.Student.Email,
                    IdCourse = m.Course!.CourseID,
                    CourseName = m.Course.Name,
                    Credit = m.Course.Credit
                });
            }

            return Ok(lista);
        }

        [HttpGet("MatriculadosPorGrado")]
        public IActionResult MatriculadosPorGrado(string gradeName = "")
        {
            List<Enrollment> matriculas = _context.Enrollments
                .Include(x => x.Student)
                    .ThenInclude(s => s!.Grade)
                .Include(x => x.Course)
                .Where(x => x.Estado == true
                         && x.Student != null && x.Student.Estado == true
                         && x.Student.Grade != null
                         && x.Student.Grade.Name.Contains(gradeName))
                .OrderBy(x => x.Course!.Name)
                .ThenBy(x => x.Student!.LastName)
                .ToList();

            List<EnrollmentResponse> lista = new List<EnrollmentResponse>();

            foreach (Enrollment m in matriculas)
            {
                lista.Add(new EnrollmentResponse
                {
                    IdEnrollment = m.EnrollmentID,
                    Date = m.Date,
                    IdStudent = m.Student!.StudentID,
                    FirstName = m.Student.FirstName,
                    LastName = m.Student.LastName,
                    Email = m.Student.Email,
                    IdCourse = m.Course!.CourseID,
                    CourseName = m.Course.Name,
                    Credit = m.Course.Credit
                });
            }

            return Ok(lista);
        }
    }
}
