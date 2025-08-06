using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SSSM.Data;
using SSSM.Data.Entities;

namespace SSSM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HouseTypeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HouseTypeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllHouseType()
        {
            return Ok(_context.HouseTypes.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetHouseTypeById(int id)
        {
            return Ok(_context.HouseTypes.Find(id));
        }

        [HttpPost]
        public IActionResult AddHouseType(HouseType housetype)
        {
            _context.HouseTypes.Add(housetype);
            _context.SaveChanges();
            return Ok("House Type added successfully.");
        }

        [HttpPut]
        public IActionResult UpdateHouseType(HouseType housetype)
        {
            _context.HouseTypes.Update(housetype);
            _context.SaveChanges();
            return Ok("House Type updated successfully.");

        }

        [HttpDelete("{id}")]
        public IActionResult DeleteHouseType(int id)
        {
            var housetype= _context.HouseTypes.Find(id);
            _context.HouseTypes.Remove(housetype);
            _context.SaveChanges();
            return Ok("House Type deleted successfully");
        }

        
    }
}
