using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_ManagementApi.Data;
using School_ManagementApi.Models;

namespace School_ManagementApi.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/student
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.students.ToListAsync();
            return Ok(items);
        }

        // POST: api/v1/student
        [HttpPost]
        public async Task<IActionResult> CreateStudents([FromBody] Student student)
        {
            if (student == null)
            {
                return BadRequest("Student data is required.");
            }

            await _context.students.AddAsync(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(FindById), new { id = student.Id }, student);
        }

        // GET: api/v1/student/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(int id)
        {
            var student = await _context.students.FindAsync(id);

            if (student == null)
            {
                return NotFound($"Student with Id {id} not found.");
            }

            return Ok(student);
        }

        // PUT: api/v1/student/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, [FromBody] Student student)
        {
            var existingStudent = await _context.students.FirstOrDefaultAsync(s => s.Id == id);

            if (existingStudent == null)
            {
                return NotFound($"Student with Id {id} not found.");
            }

            existingStudent.FirstName = student.FirstName;
            existingStudent.LastName = student.LastName;
            existingStudent.Gender = student.Gender;
            existingStudent.Address = student.Address;
            existingStudent.Dob = student.Dob;

            await _context.SaveChangesAsync();

            return Ok(existingStudent);
        }

        // DELETE: api/v1/student/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var existingStudent = await _context.students.FindAsync(id);

            if (existingStudent == null)
            {
                return NotFound($"Student with Id {id} not found.");
            }

            _context.students.Remove(existingStudent);
            await _context.SaveChangesAsync();

            return Ok(existingStudent);
        }
    }
}
