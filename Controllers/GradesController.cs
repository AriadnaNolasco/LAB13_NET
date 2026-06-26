using LAB13.Models;
using LAB13.Request;
using LAB13.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAB13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public GradesController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<GradeResponse> GetAll()
        {
            var grades = _context.Grades
                .Where(x => x.Activo == true)
                .ToList();

            var response = grades.Select(x => new GradeResponse
            {
                IdGrade = x.IdGrade,
                Name = x.Name,
                Description = x.Description
            }).ToList();

            return response;
        }

        [HttpGet("{id}")]
        public GradeResponse GetById(int id)
        {
            var grade = _context.Grades
                .FirstOrDefault(x => x.IdGrade == id && x.Activo == true);

            if (grade == null)
            {
                return null;
            }

            return new GradeResponse
            {
                IdGrade = grade.IdGrade,
                Name = grade.Name,
                Description = grade.Description
            };
        }

        [HttpPost]
        public IActionResult Insert(GradeRequest request)
        {
            try
            {
                Grade grade = new Grade();

                grade.Name = request.Name;
                grade.Description = request.Description;
                grade.Activo = true;

                _context.Grades.Add(grade);
                _context.SaveChanges();

                return Ok(new
                {
                    mensaje = "Grade registrado correctamente."
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, GradeRequest request)
        {
            try
            {
                var grade = _context.Grades
                    .FirstOrDefault(x => x.IdGrade == id);

                if (grade == null)
                {
                    return Ok(new
                    {
                        mensaje = "Grade no encontrado."
                    });
                }

                grade.Name = request.Name;
                grade.Description = request.Description;

                _context.SaveChanges();

                return Ok(new
                {
                    mensaje = "Grade actualizado correctamente."
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var grade = _context.Grades
                    .FirstOrDefault(x => x.IdGrade == id);

                if (grade == null)
                {
                    return Ok(new
                    {
                        mensaje = "Grade no encontrado."
                    });
                }

                grade.Activo = false;

                _context.SaveChanges();

                return Ok(new
                {
                    mensaje = "Grade eliminado correctamente."
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    mensaje = ex.Message
                });
            }
        }
    }
}
