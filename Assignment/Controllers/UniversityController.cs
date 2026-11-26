using Assignment.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Assignment.Controllers
{
   

    [ApiController]
    [Route("api/[controller]")]
    public class UniversityController : ControllerBase
    {
        private readonly UniversityContext _context;

        public UniversityController(UniversityContext context)
        {
            _context = context;
        }

        // GET: api/university/students
        [HttpGet("students")]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        // GET: api/university/courses
        [HttpGet("courses")]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses.Include(c => c.Department).ToListAsync();
            return Ok(courses);
        }

        // GET: api/university/departments
        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _context.Departments.Include(d => d.Courses).ToListAsync();
            return Ok(departments);
        }

        // GET: api/university/enrollments
        [HttpGet("enrollments")]
        public async Task<IActionResult> GetEnrollments()
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ThenInclude(c => c.Department)
                .ToListAsync();
            return Ok(enrollments);
        }

        // GET: api/university/transcript/1
        [HttpGet("transcript/{studentId}")]
        public async Task<IActionResult> GetTranscript(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                        .ThenInclude(c => c.Department)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if (student == null)
                return NotFound();

            var transcript = student.Enrollments.Select(e => new
            {
                Course = e.Course.Title,
                Department = e.Course.Department.Name,
                e.Grade,
                e.EnrollmentDate
            });

            return Ok(new { student.StudentId, student.Name, Transcript = transcript });
        }
    }

}
