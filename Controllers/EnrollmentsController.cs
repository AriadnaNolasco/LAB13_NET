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
    public class EnrollmentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public EnrollmentsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<EnrollmentResponse> GetAll()
        {
            var enrollments = _context.Enrollments
                .Include(x => x.Student)
                .Include(x => x.Course)
                .ToList();

            return enrollments.Select(x => new EnrollmentResponse
            {
                IdEnrollment = x.IdEnrollment,
                Student = x.Student.FirstName + " " + x.Student.LastName,
                Course = x.Course.Name,
                Date = x.Date
            }).ToList();
        }

        [HttpGet("{id}")]
        public EnrollmentResponse GetById(int id)
        {
            var enrollment = _context.Enrollments
                .Include(x => x.Student)
                .Include(x => x.Course)
                .FirstOrDefault(x => x.IdEnrollment == id);

            if (enrollment == null)
                return null;

            return new EnrollmentResponse
            {
                IdEnrollment = enrollment.IdEnrollment,
                Student = enrollment.Student.FirstName + " " + enrollment.Student.LastName,
                Course = enrollment.Course.Name,
                Date = enrollment.Date
            };
        }

        [HttpPost]
        public IActionResult Insert(EnrollmentRequest request)
        {
            try
            {
                Enrollment enrollment = new Enrollment();

                enrollment.StudentId = request.StudentId;
                enrollment.CourseId = request.CourseId;
                enrollment.Date = request.Date;

                _context.Enrollments.Add(enrollment);
                _context.SaveChanges();

                return Ok("Matrícula registrada");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, EnrollmentRequest request)
        {
            try
            {
                var enrollment = _context.Enrollments
                    .FirstOrDefault(x => x.IdEnrollment == id);

                if (enrollment == null)
                    return Ok("Matrícula no encontrada");

                enrollment.StudentId = request.StudentId;
                enrollment.CourseId = request.CourseId;
                enrollment.Date = request.Date;

                _context.SaveChanges();

                return Ok("Matrícula actualizada");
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
                var enrollment = _context.Enrollments
                    .FirstOrDefault(x => x.IdEnrollment == id);

                if (enrollment == null)
                    return Ok("Matrícula no encontrada");

                _context.Enrollments.Remove(enrollment);

                _context.SaveChanges();

                return Ok("Matrícula eliminada");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }
        }

        [HttpGet("{courseId}")]
        public List<EnrollmentResponse> BuscarPorCurso(int courseId)
        {
            var enrollments = _context.Enrollments
                .Include(x => x.Student)
                .Include(x => x.Course)
                .Where(x => x.CourseId == courseId)
                .ToList();

            return enrollments.Select(x => new EnrollmentResponse
            {
                IdEnrollment = x.IdEnrollment,
                Student = x.Student.FirstName + " " + x.Student.LastName,
                Course = x.Course.Name,
                Date = x.Date
            }).ToList();
        }

        [HttpGet("{gradeId}")]
        public List<EnrollmentResponse> BuscarPorGrado(int gradeId)
        {
            var enrollments = _context.Enrollments
                .Include(x => x.Student)
                .ThenInclude(x => x.Grade)
                .Include(x => x.Course)
                .Where(x => x.Student.GradeId == gradeId)
                .ToList();

            return enrollments.Select(x => new EnrollmentResponse
            {
                IdEnrollment = x.IdEnrollment,
                Student = x.Student.FirstName + " " + x.Student.LastName,
                Course = x.Course.Name,
                Date = x.Date
            }).ToList();
        }
    }
}
