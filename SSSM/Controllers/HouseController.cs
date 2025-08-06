using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SSSM.Data;
using SSSM.Data.Entities;

namespace SSSM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HouseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public HouseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllHouse()
        {
            return Ok(_context.Houses.ToList());

        }

        [HttpGet("{id}")]
        public IActionResult GetHouse1ById(int id)
        {
            return Ok(_context.Houses.Find(id));
        }

        [HttpPost]
        public IActionResult AddHouse(House house)
        {
            _context.Houses.Add(house);
            _context.SaveChanges();
            return Ok("House added successfully.");

        }

        [HttpPut]
        public IActionResult UpdateHouse(House house)
        {
            _context.Houses.Update(house);
            _context.SaveChanges();
            return Ok("House updated successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteHouse(int id)
        {
            var house= _context.Houses.Find(id);
            _context.Houses.Remove(house);
            _context.SaveChanges();
            return Ok("House deleted successfully.");
        }

    }
}
