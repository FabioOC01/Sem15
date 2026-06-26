using Microsoft.AspNetCore.Mvc;
using Sem15.Data;
using Sem15.DTOs;
using Sem15.Models;

namespace Sem15.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            List<CourseResponse> lista = new List<CourseResponse>();

            foreach (Course c in _context.Courses.Where(x => x.Estado == true).ToList())
            {
                lista.Add(new CourseResponse
                {
                    IdCourse = c.CourseID,
                    Name = c.Name,
                    Credit = c.Credit
                });
            }

            return Ok(lista);
        }

        [HttpGet("{id}")]
        public IActionResult Obtener(int id)
        {
            Course? c = _context.Courses.FirstOrDefault(x => x.CourseID == id && x.Estado == true);

            if (c == null)
            {
                return NotFound("No se encontro el curso");
            }

            CourseResponse respuesta = new CourseResponse
            {
                IdCourse = c.CourseID,
                Name = c.Name,
                Credit = c.Credit
            };

            return Ok(respuesta);
        }

        [HttpPost]
        public IActionResult Crear(CourseRequest request)
        {
            Course c = new Course
            {
                Name = request.Name,
                Credit = request.Credit,
                Estado = true
            };

            _context.Courses.Add(c);
            _context.SaveChanges();

            return Ok("Curso creado correctamente");
        }

        [HttpPut("{id}")]
        public IActionResult Editar(int id, CourseRequest request)
        {
            Course? c = _context.Courses.FirstOrDefault(x => x.CourseID == id && x.Estado == true);

            if (c == null)
            {
                return NotFound("No se encontro el curso");
            }

            c.Name = request.Name;
            c.Credit = request.Credit;

            _context.Courses.Update(c);
            _context.SaveChanges();

            return Ok("Curso actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            Course? c = _context.Courses.FirstOrDefault(x => x.CourseID == id && x.Estado == true);

            if (c == null)
            {
                return NotFound("No se encontro el curso");
            }

            c.Estado = false;
            _context.Courses.Update(c);
            _context.SaveChanges();

            return Ok("Curso eliminado correctamente");
        }
    }
}
