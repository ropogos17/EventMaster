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
    /// <summary>
    /// Manages JWT token generation and user session management for the application.
    /// Provides functionality for creating, refreshing, and revoking user sessions.
    /// Handles the creation of access tokens with user claims and secure refresh tokens.
    /// </summary>
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        private readonly EventMasterDbContext _context;

        /// <summary>
        /// Initializes a new instance of the TokenService class.
        /// </summary>
        /// <param name="configuration">Application configuration for JWT settings</param>
        /// <param name="userManager">User manager for identity operations</param>
        /// <param name="context">Database context for persistence</param>
        public TokenService(IConfiguration configuration, UserManager<User> userManager, EventMasterDbContext context)
        {
            _configuration = configuration;
            _userManager = userManager;
            _context = context;
        }

        /// <summary>
        /// Creates a new user session with fresh access and refresh tokens.
        /// Removes any existing sessions for the user before creating a new one.
        /// </summary>
        /// <param name="user">The user for whom to create the session</param>
        /// <returns>A newly created user session with tokens</returns>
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

        /// <summary>
        /// Generates a cryptographically secure random refresh token.
        /// </summary>
        /// <returns>A base64-encoded refresh token string</returns>
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        /// <summary>
        /// Generates a JWT access token containing the user's claims and roles.
        /// </summary>
        /// <param name="user">The user for whom to generate the token</param>
        /// <returns>A signed JWT token string</returns>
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

        /// <summary>
        /// Refreshes a user session using a valid refresh token.
        /// Creates a new session with fresh tokens if the refresh token is valid.
        /// </summary>
        /// <param name="refreshToken">The refresh token to validate</param>
        /// <returns>A new user session with fresh tokens</returns>
        /// <exception cref="SecurityTokenException">Thrown when the refresh token is invalid</exception>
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

        /// <summary>
        /// Revokes a user session by removing it from the database.
        /// </summary>
        /// <param name="refreshToken">The refresh token identifying the session to revoke</param>
        /// <exception cref="SecurityTokenException">Thrown when the refresh token is invalid</exception>
        public async Task RevokeUserSession(string refreshToken)
        {
            var userSession = await _context.Set<UserSession>().FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);
            if (userSession == null)
                throw new SecurityTokenException("Invalid refresh token");
            _context.Set<UserSession>().Remove(userSession);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Defines the contract for token and session management services.
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Generates a JWT access token for a user.
        /// </summary>
        /// <param name="user">The user for whom to generate the token</param>
        /// <returns>A signed JWT token string</returns>
        string GenerateAccessToken(User user);

        /// <summary>
        /// Creates a new user session with fresh access and refresh tokens.
        /// </summary>
        /// <param name="user">The user for whom to create the session</param>
        /// <returns>A newly created user session with tokens</returns>
        Task<UserSession> CreateUserSessionAsync(User user);

        /// <summary>
        /// Refreshes a user session using a valid refresh token.
        /// </summary>
        /// <param name="refreshToken">The refresh token to validate</param>
        /// <returns>A new user session with fresh tokens</returns>
        Task<UserSession> RefreshUserSessionAsync(string refreshToken);

        /// <summary>
        /// Revokes a user session.
        /// </summary>
        /// <param name="refreshToken">The refresh token identifying the session to revoke</param>
        Task RevokeUserSession(string refreshToken);
    }

}
