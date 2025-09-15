using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_ManagementApi.Data;
using School_ManagementApi.Models;

namespace School_ManagementApi.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class SubjectController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SubjectController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/v1/subject
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.subjects.ToListAsync();
            return Ok(items);
        }

        // POST: api/v1/subject
        [HttpPost]
        public async Task<IActionResult> CreateSubject([FromBody] Subject subject)
        {
            if (subject == null)
            {
                return BadRequest("No data for Subject");
            }

            await _context.subjects.AddAsync(subject);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(FindById), new { id = subject.Id }, subject);
        }

        // GET: api/v1/subject/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(int id)
        {
            var subject = await _context.subjects.FindAsync(id);
            if (subject == null)
            {
                return NotFound($"Subject with Id {id} not found.");
            }
            return Ok(subject);
        }

        // PUT: api/v1/subject/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, [FromBody] Subject subject)
        {
            var existingSubject = await _context.subjects.FirstOrDefaultAsync(sub => sub.Id == id);

            if (existingSubject == null)
            {
                return NotFound($"Subject with Id {id} not found.");
            }

            existingSubject.SubjectName = subject.SubjectName;

            await _context.SaveChangesAsync();
            return Ok(existingSubject);
        }

        // DELETE: api/v1/subject/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var existingSubject = await _context.subjects.FindAsync(id);

            if (existingSubject == null)
            {
                return NotFound($"Subject with Id {id} not found.");
            }

            _context.subjects.Remove(existingSubject);
            await _context.SaveChangesAsync();

            return Ok(existingSubject);
        }
    }
}
