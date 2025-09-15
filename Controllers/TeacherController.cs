using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_ManagementApi.Data;
using School_ManagementApi.Models;

namespace School_ManagementApi.Controllers
{

    [ApiController]
    [Route("api/v1/[controller]")]

    public class TeacherController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TeacherController(AppDbContext context)
        {
            _context = context;
        }

        // Get All Teeacher
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.teachers.ToListAsync();
            return Ok(items);
        }
        // Create All Teacher


        [HttpPost]

        public async Task<IActionResult> CreateTeacher([FromBody] Teacher teachers)
        {
            if (teachers == null)
            {
                return BadRequest("No Data For Teacher");
            }
            await _context.teachers.AddAsync(teachers);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(FindById), new { id = teachers.Id }, teachers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(int id)
        {

            var teacher = await _context.teachers.FindAsync(id);
            if (teacher == null)
            {
                return NotFound($"No data for This Id: {id}");
            }
            return Ok(teacher);
        }
        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateById(int id, [FromBody] Teacher teachers)
        {
            var existingTeacher = await _context.teachers.FirstOrDefaultAsync(tec => tec.Id == id);
            if (existingTeacher == null)
            {
                return NotFound($"Teacher with Id: {id} Not Found");

            }
            existingTeacher.FirstName = teachers.FirstName;
            existingTeacher.LastName = teachers.LastName;
            existingTeacher.Gender = teachers.Gender;
            existingTeacher.Address = teachers.Address;
            existingTeacher.Salary = teachers.Salary;
            existingTeacher.Dob = teachers.Dob;
            await _context.SaveChangesAsync();
            return Ok(existingTeacher);
        }

[HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var existingTeacher = await _context.teachers.FindAsync(id);
            if (existingTeacher == null)
            {
                return NotFound($"Teacher with Id: {id} Not Found");
            }
            _context.teachers.Remove(existingTeacher);
            await _context.SaveChangesAsync();
            return Ok(existingTeacher);
        }

    }
}