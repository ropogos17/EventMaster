using EventMaster.Models;
using Microsoft.AspNetCore.Identity;

namespace EventMaster.ExternalLogin
{
    public interface IExternalLoginService
    {
        public Task<bool> LinkExternalLoginAsync(User user, ExternalLoginInfo info);
        public Task<User> FindUserByExternalLoginAsync(ExternalLoginInfo info);
        public Task<bool> RemoveExternalLoginAsync(User user, string provider);
        public Task<IEnumerable<UserExternalLogin>> GetExternalLoginsAsync(User user);
    }
}
