using EventMaster.Models;
using Microsoft.AspNetCore.Identity;

namespace EventMaster.ExternalLogin
{
    /// <summary>
    /// Defines the contract for external login services in the EventMaster application.
    /// Provides methods for managing external authentication providers (like Google, Facebook)
    /// and their connections to user accounts.
    /// </summary>
    public interface IExternalLoginService
    {
        /// <summary>
        /// Links an external login provider to an existing user account.
        /// </summary>
        /// <param name="user">The user to link the external login to</param>
        /// <param name="info">Information about the external login provider</param>
        /// <returns>True if the linking was successful, false if the external login is already linked to another account</returns>
        public Task<bool> LinkExternalLoginAsync(User user, ExternalLoginInfo info);

        /// <summary>
        /// Finds a user by their external login information.
        /// </summary>
        /// <param name="info">Information about the external login provider</param>
        /// <returns>The user linked to the external login, or null if not found</returns>
        public Task<User> FindUserByExternalLoginAsync(ExternalLoginInfo info);

        /// <summary>
        /// Removes an external login provider from a user account.
        /// </summary>
        /// <param name="user">The user from which to remove the external login</param>
        /// <param name="provider">The name of the external login provider</param>
        /// <returns>True if removal was successful, false if the external login was not found</returns>
        public Task<bool> RemoveExternalLoginAsync(User user, string provider);

        /// <summary>
        /// Gets all external logins associated with a user.
        /// </summary>
        /// <param name="user">The user whose external logins to retrieve</param>
        /// <returns>Collection of external logins associated with the user</returns>
        public Task<IEnumerable<UserExternalLogin>> GetExternalLoginsAsync(User user);
    }
}
