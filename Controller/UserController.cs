using LearningEnglishAPI.Data;
using LearningEnglishAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LearningEnglishAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.User.ToList();

            if (users == null || !users.Any())
            {
                return NotFound(new { message = "Chýa có ngý?i dùng nào trong h? th?ng." });
            }

            return Ok(users);
        }

    }
}
