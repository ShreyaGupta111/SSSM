using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SSSM.Data;
using SSSM.Data.Entities;

namespace SSSM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserRoleController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllUserRole()
        {
            return Ok(_context.UserRoles.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetUserRoleById(int id)
        {
            return Ok(_context.UserRoles.Find(id));
        }

        [HttpPost]
        public IActionResult AddUserRole(UserRole userrole)
        {
            _context.UserRoles.Add(userrole);
            _context.SaveChanges();
            return Ok("User Role added successfully.");
        }

        [HttpPut]
        public IActionResult UpdateUserRole(UserRole userrole)
        {
            _context.UserRoles.Add(userrole);
            _context.SaveChanges();
            return Ok("User Role updated successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUserRole(int id)
        {
            var userrole = _context.UserRoles.Find(id);
            _context.UserRoles.Remove(userrole);
            _context.SaveChanges();
            return Ok("User Role deleted successfully.");


        }


    }
}
