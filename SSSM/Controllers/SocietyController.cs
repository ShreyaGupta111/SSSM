using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSSM.Data;
using SSSM.Data.Entities;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SSSM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocietyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SocietyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Society
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Society>>> GetAllSociety()
        {
            var societies = await _context.Societies.ToListAsync();
            return Ok(societies);
        }

        // GET: api/Society/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSocietyById(int id)
        {
            var society = await _context.Societies.FindAsync(id);
            if (society == null)
            {
                return NotFound($"Society with ID {id} not found.");
            }
            return Ok(society);
        }

        // POST: api/Society
        [HttpPost]
        public async Task<IActionResult> AddSociety([FromBody] Society society)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _context.Societies.AddAsync(society);
            await _context.SaveChangesAsync();

            return Ok("Society added successfully.");
        }

        // PUT: api/Society
        [HttpPut]
        public async Task<IActionResult> UpdateSociety([FromBody] Society society)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingSociety = await _context.Societies.FindAsync(society.Id);
            if (existingSociety == null)
            {
                return NotFound($"Society with ID {society.Id} not found.");
            }

            _context.Entry(existingSociety).CurrentValues.SetValues(society);
            await _context.SaveChangesAsync();

            return Ok("Society updated successfully.");
        }

        // DELETE: api/Society/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSociety(int id)
        {
            var society = await _context.Societies.FindAsync(id);
            if (society == null)
            {
                return NotFound($"Society with ID {id} not found.");
            }

            _context.Societies.Remove(society);
            await _context.SaveChangesAsync();

            return Ok("Society deleted successfully.");
        }
    }
}
