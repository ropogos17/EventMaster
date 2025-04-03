using Microsoft.AspNetCore.Identity;

namespace EventMaster.Classes
{
    /// <summary>
    /// Custom user validator that allows spaces in usernames.
    /// </summary>
    /// <typeparam name="TUser">The type of the user.</typeparam>
    public class CustomUserValidator<TUser> : UserValidator<TUser> where TUser : class
    {
        public CustomUserValidator(IdentityErrorDescriber errors = null) : base(errors) { }

        /// <summary>
        /// Validates the user asynchronously.
        /// </summary>
        /// <param name="manager">The user manager.</param>
        /// <param name="user"> The user to validate.</param>
        /// <returns>An IdentityResult indicating the success or failure of the validation.</returns>
        public override async Task<IdentityResult> ValidateAsync(UserManager<TUser> manager, TUser user)
        {
            // Skip the default validation which doesn't allow spaces
            // Instead, implement your own validation rules
            var result = await base.ValidateAsync(manager, user);

            // Filter out the "InvalidUserName" error if it exists
            var filteredErrors = result.Errors.Where(e => e.Code != "InvalidUserName").ToList();

            // If we removed any errors, create a new result
            if (filteredErrors.Count != result.Errors.Count())
            {
                return filteredErrors.Count == 0
                    ? IdentityResult.Success
                    : IdentityResult.Failed(filteredErrors.ToArray());
            }

            return result;
        }
    }
}
