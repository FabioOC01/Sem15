using Microsoft.AspNetCore.Mvc;
using Sem15.Data;
using Sem15.DTOs;
using Sem15.Models;

namespace Sem15.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnrollmentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Crear(EnrollmentRequest request)
        {
            Enrollment m = new Enrollment
            {
                StudentID = request.StudentID,
                CourseID = request.CourseID,
                Date = request.Date,
                Estado = true
            };

            _context.Enrollments.Add(m);
            _context.SaveChanges();

            return Ok("Matricula creada correctamente");
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            Enrollment? m = _context.Enrollments.FirstOrDefault(x => x.EnrollmentID == id && x.Estado == true);

            if (m == null)
            {
                return NotFound("No se encontro la matricula");
            }

            m.Estado = false;
            _context.Enrollments.Update(m);
            _context.SaveChanges();

            return Ok("Matricula eliminada correctamente");
        }
    }
}
