using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventMaster.ExternalLogin
{
    /// <summary>
    /// Implements the external login service for the EventMaster application.
    /// Manages the persistence and retrieval of external authentication provider data
    /// and their connections to user accounts in the system database.
    /// </summary>
    public class ExternalLoginService : IExternalLoginService
    {
        private readonly EventMasterDbContext _context;

        public ExternalLoginService(EventMasterDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Links an external login provider to an existing user account.
        /// Checks that the external login is not already linked to another account before proceeding.
        /// Stores provider information including display name and email.
        /// </summary>
        /// <param name="user">The user to link the external login to</param>
        /// <param name="info">Information about the external login provider</param>
        /// <returns>True if the linking was successful, false if the external login is already linked to another account</returns>
        public async Task<bool> LinkExternalLoginAsync(User user, ExternalLoginInfo info)
        {
            // Check if this external login is already linked to any user
            var existingLogin = await _context.UserExternalLogins
                .FirstOrDefaultAsync(e => e.LoginProvider == info.LoginProvider && e.ProviderKey == info.ProviderKey);

            if (existingLogin != null)
            {
                return false; // Already linked to another account
            }

            var userExternalLogin = new UserExternalLogin
            {
                UserId = user.Id,
                LoginProvider = info.LoginProvider,
                ProviderKey = info.ProviderKey,
                DisplayName = info.Principal.FindFirstValue(ClaimTypes.Name) ?? info.ProviderDisplayName,
                Email = info.Principal.FindFirstValue(ClaimTypes.Email)
            };

            await _context.UserExternalLogins.AddAsync(userExternalLogin);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Finds a user by their external login information.
        /// </summary>
        /// <param name="info">Information about the external login provider</param>
        /// <returns>The user linked to the external login, or null if not found</returns>
        public async Task<User> FindUserByExternalLoginAsync(ExternalLoginInfo info)
        {
            var externalLogin = await _context.UserExternalLogins
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.LoginProvider == info.LoginProvider && e.ProviderKey == info.ProviderKey);

            return externalLogin?.User;
        }

        /// <summary>
        /// Removes an external login provider from a user account.
        /// </summary>
        /// <param name="user">The user from which to remove the external login</param>
        /// <param name="provider">The name of the external login provider</param>
        /// <returns>True if removal was successful, false if the external login was not found</returns>
        public async Task<bool> RemoveExternalLoginAsync(User user, string provider)
        {
            var login = await _context.UserExternalLogins
                .FirstOrDefaultAsync(e => e.UserId == user.Id && e.LoginProvider == provider);

            if (login != null)
            {
                _context.UserExternalLogins.Remove(login);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets all external logins associated with a user.
        /// </summary>
        /// <param name="user">The user whose external logins to retrieve</param>
        /// <returns>Collection of external logins associated with the user</returns>
        public async Task<IEnumerable<UserExternalLogin>> GetExternalLoginsAsync(User user)
        {
            return await _context.UserExternalLogins
                .Where(e => e.UserId == user.Id)
                .ToListAsync();
        }
    }
}