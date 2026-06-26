using LAB13.Models;
using LAB13.Request;
using LAB13.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAB13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public CoursesController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<CourseResponse> GetAll()
        {
            var courses = _context.Courses
                .Where(x => x.Activo == true)
                .ToList();

            var response = courses.Select(x => new CourseResponse
            {
                IdCourse = x.IdCourse,
                Name = x.Name,
                Credit = x.Credit
            }).ToList();

            return response;
        }

        [HttpGet("{id}")]
        public CourseResponse GetById(int id)
        {
            var course = _context.Courses
                .FirstOrDefault(x => x.IdCourse == id && x.Activo == true);

            if (course == null)
            {
                return null;
            }

            return new CourseResponse
            {
                IdCourse = course.IdCourse,
                Name = course.Name,
                Credit = course.Credit
            };
        }

        [HttpPost]
        public IActionResult Insert(CourseRequest request)
        {
            try
            {
                Course course = new Course();

                course.Name = request.Name;
                course.Credit = request.Credit;
                course.Activo = true;

                _context.Courses.Add(course);
                _context.SaveChanges();

                return Ok(new
                {
                    mensaje = "Course registrado correctamente."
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
        public IActionResult Update(int id, CourseRequest request)
        {
            try
            {
                var course = _context.Courses
                    .FirstOrDefault(x => x.IdCourse == id);

                if (course == null)
                {
                    return Ok(new
                    {
                        mensaje = "Course no encontrado."
                    });
                }

                course.Name = request.Name;
                course.Credit = request.Credit;

                _context.SaveChanges();

                return Ok(new
                {
                    mensaje = "Course actualizado correctamente."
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
                var course = _context.Courses
                    .FirstOrDefault(x => x.IdCourse == id);

                if (course == null)
                {
                    return Ok(new
                    {
                        mensaje = "Course no encontrado."
                    });
                }

                course.Activo = false;

                _context.SaveChanges();

                return Ok(new
                {
                    mensaje = "Course eliminado correctamente."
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
