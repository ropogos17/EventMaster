using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventMaster.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ITokenService _tokenService;
        private readonly EventMasterDbContext _context;

        public UserController(UserManager<User> userManager, ITokenService tokenService, EventMasterDbContext context)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
        }
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("A fiók ki van jelentkeztetve.");

            //var userData = await _context.Users.Where(u => u.Id == userId).ToListAsync();
            var userData = await _userManager.FindByIdAsync(userId);
            if (userData == null)
                return NotFound("Felhasználó nem található.");

            return Ok(userData);
        }

        
    }
}
