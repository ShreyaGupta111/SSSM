using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSSM.Data;
using SSSM.Data.Entities;

namespace SSSM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public IActionResult GetActionRoles()
        {
            return Ok(_context.Roles.ToList());
        }

        
        [HttpGet("{id}")]
        public IActionResult GetRoleById(int id)
        {
            return Ok(_context.Roles.Find(id));
        }

        
        [HttpPut("{id}")]
        public IActionResult UpdateRole(int id, Role role)
        {
            _context.Roles.Update(role);
            _context.SaveChanges();
            return Ok("Data Updated successfully");
        }

        
        [HttpPost]
        public IActionResult AddRole(Role role)
        {
            _context.Roles.Add(role);
            _context.SaveChanges();
            return Ok("Data Added successfully");
        }

        
        [HttpDelete("{id}")]
        public IActionResult DeleteRole(int id)
        {
            var role =  _context.Roles.Find(id);
            _context.Roles.Remove(role);
             _context.SaveChanges();
            return Ok("Data Deleted Successfully");
        }

       
    }
}
