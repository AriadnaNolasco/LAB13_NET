using LAB13.Models;
using LAB13.Request;
using LAB13.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LAB13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<StudentResponse> GetAll()
        {
            var students = _context.Students
        .Include(x => x.Grade)
        .ToList();

            var response = students.Select(x => new StudentResponse
            {
                IdStudent = x.IdStudent,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                Email = x.Email,
                Grade = x.Grade.Name
            }).ToList();

            return response;
        }

        [HttpGet("{id}")]
        public StudentResponse GetById(int id)
        {
            var student = _context.Students
        .Include(x => x.Grade)
        .FirstOrDefault(x => x.IdStudent == id);

            if (student == null)
                return null;

            return new StudentResponse
            {
                IdStudent = student.IdStudent,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Phone = student.Phone,
                Email = student.Email,
                Grade = student.Grade.Name
            };
        }

        [HttpPost]
        public IActionResult Insert(StudentRequest request)
        {
            try
            {
                Student student = new Student();

                student.GradeId = request.GradeId;
                student.FirstName = request.FirstName;
                student.LastName = request.LastName;
                student.Phone = request.Phone;
                student.Email = request.Email;

                _context.Students.Add(student);
                _context.SaveChanges();

                return Ok("Alumno registrado");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, StudentRequest request)
        {
            try
            {
                var student = _context.Students
                    .FirstOrDefault(x => x.IdStudent == id);

                if (student == null)
                    return Ok("Alumno no encontrado");

                student.GradeId = request.GradeId;
                student.FirstName = request.FirstName;
                student.LastName = request.LastName;
                student.Phone = request.Phone;
                student.Email = request.Email;

                _context.SaveChanges();

                return Ok("Alumno actualizado");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var student = _context.Students
                    .FirstOrDefault(x => x.IdStudent == id);

                if (student == null)
                    return Ok("Alumno no encontrado");

                _context.Students.Remove(student);

                _context.SaveChanges();

                return Ok("Alumno eliminado");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        // Buscar por Nombre, Apellido o Email
        [HttpGet("{texto}")]
        public List<StudentResponse> Buscar(string texto)
        {
            var students = _context.Students
        .Include(x => x.Grade)
        .Where(x =>
            x.FirstName.Contains(texto) ||
            x.LastName.Contains(texto) ||
            x.Email.Contains(texto))
        .ToList();

            return students.Select(x => new StudentResponse
            {
                IdStudent = x.IdStudent,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                Email = x.Email,
                Grade = x.Grade.Name
            }).ToList();
        }

        // Buscar por Nombre y Grado
        [HttpGet("{nombre}/{gradeId}")]
        public List<StudentResponse> BuscarPorNombreYGrado(string nombre, int gradeId)
        {
            var students = _context.Students
                .Include(x => x.Grade)
                .Where(x =>
                    x.FirstName.Contains(nombre) &&
                    x.GradeId == gradeId)
                .ToList();

            return students.Select(x => new StudentResponse
            {
                IdStudent = x.IdStudent,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                Email = x.Email,
                Grade = x.Grade.Name
            }).ToList();
        }

        [HttpGet]
        public List<StudentResponse> Buscar(
            string nombre,
            string apellido,
            string email)
        {
            var students = _context.Students
                .Include(x => x.Grade)
                .Where(x =>
                    x.FirstName.Contains(nombre) &&
                    x.LastName.Contains(apellido) &&
                    x.Email.Contains(email))
                .OrderByDescending(x => x.LastName)
                .ToList();

            return students.Select(x => new StudentResponse
            {
                IdStudent = x.IdStudent,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                Email = x.Email,
                Grade = x.Grade.Name
            }).ToList();
        }

        // Nombre Ascendente
        [HttpGet]
        public List<StudentResponse> OrdenNombreAsc()
        {
            return _context.Students
        .Include(x => x.Grade)
        .OrderBy(x => x.FirstName)
        .Select(x => new StudentResponse
        {
            IdStudent = x.IdStudent,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Phone = x.Phone,
            Email = x.Email,
            Grade = x.Grade.Name
        }).ToList();
        }

        // Nombre Descendente
        [HttpGet]
        public List<StudentResponse> OrdenNombreDesc()
        {
            return _context.Students
        .Include(x => x.Grade)
        .OrderByDescending(x => x.FirstName)
        .Select(x => new StudentResponse
        {
            IdStudent = x.IdStudent,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Phone = x.Phone,
            Email = x.Email,
            Grade = x.Grade.Name
        }).ToList();
        }

        // Apellido Ascendente
        [HttpGet]
        public List<StudentResponse> OrdenApellidoAsc()
        {
            return _context.Students
        .Include(x => x.Grade)
        .OrderBy(x => x.LastName)
        .Select(x => new StudentResponse
        {
            IdStudent = x.IdStudent,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Phone = x.Phone,
            Email = x.Email,
            Grade = x.Grade.Name
        }).ToList();
        }

        // Apellido Descendente
        [HttpGet]
        public List<StudentResponse> OrdenApellidoDesc()
        {
            return _context.Students
        .Include(x => x.Grade)
        .OrderByDescending(x => x.LastName)
        .Select(x => new StudentResponse
        {
            IdStudent = x.IdStudent,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Phone = x.Phone,
            Email = x.Email,
            Grade = x.Grade.Name
        }).ToList();
        }
    }
}
