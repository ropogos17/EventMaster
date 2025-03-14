using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace EventMaster.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin, SuperAdmin")]
    public class AdminController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly EventMasterDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AuthController> _logger;

        public AdminController(
            UserManager<User> userManager,
            ITokenService tokenService,
            EventMasterDbContext context,
            SignInManager<User> signInManager,
            IConfiguration configuration,
            RoleManager<IdentityRole> roleManager,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
            _signInManager = signInManager;
            _configuration = configuration;
            _roleManager = roleManager;
            _logger = logger;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });

            var users = await _context.Users
                .Include(u => u.Coupons)
                .Include(u => u.Billing)
                .Include(u => u.Organizer)
                .ToListAsync();
            return Ok(new
            {
                Type = "Success",
                Message = "Users fetched successfully",
                Users = users.Select(u => new
                {
                    UserData = u,
                    u.Coupons,
                    OrganizerData = u.Organizer == null ? null : new
                    {
                        u.Organizer?.Id,
                        u.Organizer?.Location,
                        u.Organizer?.Description,
                    },
                    Roles = _userManager.GetRolesAsync(u).Result
                })
            });
        }

        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });

            var returnUser = await _context.Users
                .Include(u => u.Coupons)
                .Include(u => u.Billing)
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "InvalidId",
                    Message = "User not found"
                });
            return Ok(new
            {
                Type = "Success",
                Message = "User fetched successfully",
                User = new
                {
                    User = returnUser,
                    returnUser.Coupons,
                    OrganizerData = returnUser.Organizer == null ? null : new
                    {
                        returnUser.Organizer?.Id,
                        returnUser.Organizer?.Location,
                        returnUser.Organizer?.Description,
                    },
                    Roles = _userManager.GetRolesAsync(returnUser).Result
                }
            });
        }

        [HttpDelete("user/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });

            var returnUser = await _userManager.FindByIdAsync(id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "InvalidId",
                    Message = "User not found"
                });

            var userRoles = await _userManager.GetRolesAsync(returnUser);
            if (userRoles.Contains("Organizer") && returnUser.Organizer != null && returnUser.Organizer.Events != null)
            {
                foreach (var @event in returnUser.Organizer.Events)
                {
                    @event.IsDeleted = true;
                    _context.Entry(@event).State = EntityState.Modified;
                }
            }

            if (returnUser.Events != null)
            {
                foreach (var @event in returnUser.Events)
                {
                    @event.IsDeleted = true;
                    _context.Entry(@event).State = EntityState.Modified;
                }
            }
            await _context.SaveChangesAsync();

            returnUser.IsDeleted = true;
            await _userManager.UpdateAsync(returnUser);

            return Ok(new
            {
                Type = "Success",
                Message = "User deleted successfully"
            });
        }

        [HttpPost("user/{id}/restore")]
        public async Task<IActionResult> RestoreUser(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });
            if (!user.IsDeleted)
                return BadRequest(new
                {
                    Type = "InvalidId",
                    Message = "User is not deleted"
                });
            var returnUser = await _userManager.FindByIdAsync(id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "InvalidId",
                    Message = "User not found"
                });

            var userRoles = await _userManager.GetRolesAsync(returnUser);
            if (userRoles.Contains("Organizer") && returnUser.Organizer != null && returnUser.Organizer.Events != null)
            {
                foreach (var @event in returnUser.Organizer.Events)
                {
                    @event.IsDeleted = false;
                    _context.Entry(@event).State = EntityState.Modified;
                }
            }

            if (returnUser.Events != null)
            {
                foreach (var @event in returnUser.Events)
                {
                    @event.IsDeleted = false;
                    _context.Entry(@event).State = EntityState.Modified;
                }
            }
            await _context.SaveChangesAsync();


            returnUser.IsDeleted = false;
            await _userManager.UpdateAsync(returnUser);
            return Ok(new
            {
                Type = "Success",
                Message = "User restored successfully"
            });
        }

        [HttpPost("user/{id}/add-role")]
        public async Task<IActionResult> AddRole(string id, [FromBody] string? roleDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });
            var returnUser = await _userManager.FindByIdAsync(id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "InvalidId",
                    Message = "User not found"
                });
            if (roleDto == null || roleDto == "")
                return BadRequest(new
                {
                    Type = "InvalidRole",
                    Message = "Role not found"
                });

            if (roleDto == "SuperAdmin")
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "You are not authorized to perform this action."
                });
            }
            if (roleDto == "Admin")
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                if (!userRoles.Contains("SuperAdmin"))
                    return Unauthorized(new
                    {
                        Type = "Unauthorized",
                        Message = "You are not authorized to perform this action."
                    });
            }
            var role = await _roleManager.FindByNameAsync(roleDto);
            if (role == null)
                return BadRequest(new
                {
                    Type = "InvalidRole",
                    Message = "Role not found"
                });
            if (await _userManager.IsInRoleAsync(returnUser, roleDto))
                return BadRequest(new
                {
                    Type = "InvalidRole",
                    Message = "User already has this role"
                });
            var result = await _userManager.AddToRoleAsync(returnUser, roleDto);
            if (!result.Succeeded)
                return BadRequest(new
                {
                    Type = "InvalidRole",
                    Message = "Role not found"
                });
            return Ok(new
            {
                Type = "Success",
                Message = "Role added successfully"
            });
        }

        [HttpPost("user/{id}/remove-role")]
        public async Task<IActionResult> RemoveRole(string id, [FromBody] string? roleDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });
            var returnUser = await _userManager.FindByIdAsync(id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "InvalidId",
                    Message = "User not found"
                });
            if (roleDto == null || roleDto == "")
                return BadRequest(new
                {
                    Type = "InvalidRole",
                    Message = "Role not found"
                });
            if (roleDto == "SuperAdmin")
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "You are not authorized to perform this action."
                });
            }
            var userRoles = await _userManager.GetRolesAsync(user);
            if (roleDto == "Admin")
            {
                if (!userRoles.Contains("SuperAdmin"))
                    return Unauthorized(new
                    {
                        Type = "Unauthorized",
                        Message = "You are not authorized to perform this action."
                    });
            }
            if (userRoles.Count == 1)
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The user must have at least one role."
                });
            }

            var role = await _roleManager.FindByNameAsync(roleDto);
            if (role == null)
                return BadRequest(new
                {
                    Type = "InvalidRole",
                    Message = "Role not found"
                });
            if (!await _userManager.IsInRoleAsync(returnUser, roleDto))
                return BadRequest(new
                {
                    Type = "InvalidRole",
                    Message = "User does not have this role"
                });
            var result = await _userManager.RemoveFromRoleAsync(returnUser, roleDto);
            if (!result.Succeeded)
                return BadRequest(new
                {
                    Type = "InvalidRole",
                    Message = "Role not found"
                });
            return Ok(new
            {
                Type = "Success",
                Message = "Role removed successfully"
            });
        }

        public class CouponDto
        {
            [Required]
            public string Name { get; set; }
            public int? Value { get; set; }
        }

        [HttpPost("user/{id}/add-coupon")]
        public async Task<IActionResult> AddCoupon(string id, [FromBody] CouponDto couponDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });
            var couponUser = await _context.Users.Include(u => u.Coupons).FirstOrDefaultAsync(u => u.Id == id);
            if (couponUser == null || couponUser.IsDeleted || !_userManager.IsInRoleAsync(couponUser, "Client").Result)
                return BadRequest(new
                {
                    Type = "InvalidId",
                    Message = "User not found"
                });
            var coupon = new Coupon
            {
                Name = couponDto.Name,
                Value = couponDto.Value ?? 0,
                ClientId = id
            };
            _context.Set<Coupon>().Add(coupon);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Type = "Success",
                Message = "Coupon added successfully"
            });
        }

        [HttpDelete("user/{id}/remove-coupon/{couponId}")]
        public async Task<IActionResult> RemoveCoupon(string id, int couponId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });
            var couponUser = await _context.Users.Include(u => u.Coupons).FirstOrDefaultAsync(u => u.Id == id);
            if (couponUser == null || couponUser.IsDeleted || !_userManager.IsInRoleAsync(couponUser, "Client").Result)
                return BadRequest(new
                {
                    Type = "InvalidId",
                    Message = "User not found"
                });
            var coupon = await _context.Set<Coupon>().FirstOrDefaultAsync(c => c.Id == couponId && c.ClientId == id);
            if (coupon == null)
                return BadRequest(new
                {
                    Type = "InvalidId",
                    Message = "Coupon not found"
                });
            _context.Set<Coupon>().Remove(coupon);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Type = "Success",
                Message = "Coupon removed successfully"
            });
        }
    }
}