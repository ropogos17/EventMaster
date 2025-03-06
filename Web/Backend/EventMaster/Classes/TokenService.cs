using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EventMaster.Classes
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        private readonly EventMasterDbContext _context;
        public TokenService(IConfiguration configuration, UserManager<User> userManager, EventMasterDbContext context)
        {
            _configuration = configuration;
            _userManager = userManager;
            _context = context;
        }

        public async Task<UserSession> CreateUserSessionAsync(User user)
        {
            var existingSessions = await _context.Set<UserSession>().Where(x => x.User.Id == user.Id).ToListAsync();
            if (existingSessions.Any()) {
                _context.Set<UserSession>().RemoveRange(existingSessions);
                await _context.SaveChangesAsync();
            }

            // Generate Access Token
            var accessToken = GenerateAccessToken(user);

            // Generate Refresh Token
            var refreshToken = GenerateRefreshToken();
            var refreshTokenExpiration = DateTime.Now.AddDays(1);

            // Create User Session
            var userSession = new UserSession
            {
                RefreshToken = refreshToken,
                CreatedAt = DateTime.Now,
                ExpiresAt = refreshTokenExpiration,
                User = user
            };

            // Save session to database
            _context.Set<UserSession>().Add(userSession);
            await _context.SaveChangesAsync();

            return userSession;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        public string GenerateAccessToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtConfig:Secret"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //TODO: Check if JwtRegisteredClaimNames.Sub is the right claim to use
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                //new Claim(JwtRegisteredClaimNames.PreferredUsername, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                //new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                //new Claim(ClaimTypes.Name, user.UserName),
                //new Claim(ClaimTypes.Email, user.Email)
            };

            // Add claims for user roles
            var userRoles = _userManager.GetRolesAsync(user).Result;
            claims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtConfig:Issuer"],
                audience: _configuration["JwtConfig:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["JwtConfig:ExpiryInMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<UserSession> RefreshUserSessionAsync(string refreshToken)
        {
            var userSession = await _context.Set<UserSession>().Include(us => us.User)
                .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken && x.ExpiresAt > DateTime.Now);
            if (userSession == null)
                throw new SecurityTokenException("Invalid refresh token");

            //_context.Set<UserSession>().Remove(userSession);

            var newSession = await CreateUserSessionAsync(userSession.User);

            // Save session to database
            //_context.Set<UserSession>().Update(newSession);
            await _context.SaveChangesAsync();
            return newSession;
        }

        public async Task RevokeUserSession(string refreshToken)
        {
            var userSession = await _context.Set<UserSession>().FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);
            if (userSession == null)
                throw new SecurityTokenException("Invalid refresh token");
            _context.Set<UserSession>().Remove(userSession);
            await _context.SaveChangesAsync();
        }
    }

    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        Task<UserSession> CreateUserSessionAsync(User user);
        Task<UserSession> RefreshUserSessionAsync(string refreshToken);
        Task RevokeUserSession(string refreshToken);
    }

}
