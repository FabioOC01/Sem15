using Microsoft.AspNetCore.Mvc;
using Sem15.Data;
using Sem15.DTOs;
using Sem15.Models;

namespace Sem15.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GradeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GradeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Listar()
        {
            List<GradeResponse> lista = new List<GradeResponse>();

            foreach (Grade g in _context.Grades.Where(x => x.Estado == true).ToList())
            {
                lista.Add(new GradeResponse
                {
                    IdGrade = g.GradeID,
                    Name = g.Name,
                    Description = g.Description
                });
            }

            return Ok(lista);
        }

        [HttpGet("{id}")]
        public IActionResult Obtener(int id)
        {
            Grade? g = _context.Grades.FirstOrDefault(x => x.GradeID == id && x.Estado == true);

            if (g == null)
            {
                return NotFound("No se encontro el grado");
            }

            GradeResponse respuesta = new GradeResponse
            {
                IdGrade = g.GradeID,
                Name = g.Name,
                Description = g.Description
            };

            return Ok(respuesta);
        }

        [HttpPost]
        public IActionResult Crear(GradeRequest request)
        {
            Grade g = new Grade
            {
                Name = request.Name,
                Description = request.Description,
                Estado = true
            };

            _context.Grades.Add(g);
            _context.SaveChanges();

            return Ok("Grado creado correctamente");
        }

        [HttpPut("{id}")]
        public IActionResult Editar(int id, GradeRequest request)
        {
            Grade? g = _context.Grades.FirstOrDefault(x => x.GradeID == id && x.Estado == true);

            if (g == null)
            {
                return NotFound("No se encontro el grado");
            }

            g.Name = request.Name;
            g.Description = request.Description;

            _context.Grades.Update(g);
            _context.SaveChanges();

            return Ok("Grado actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            Grade? g = _context.Grades.FirstOrDefault(x => x.GradeID == id && x.Estado == true);

            if (g == null)
            {
                return NotFound("No se encontro el grado");
            }

            g.Estado = false;
            _context.Grades.Update(g);
            _context.SaveChanges();

            return Ok("Grado eliminado correctamente");
        }
    }
}
