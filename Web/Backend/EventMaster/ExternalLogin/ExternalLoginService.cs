using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventMaster.ExternalLogin
{
    public class ExternalLoginService : IExternalLoginService
{
    private readonly EventMasterDbContext _context;
    
    public ExternalLoginService(EventMasterDbContext context)
    {
        _context = context;
    }
    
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
    
    public async Task<User> FindUserByExternalLoginAsync(ExternalLoginInfo info)
    {
        var externalLogin = await _context.UserExternalLogins
            .Include(e => e.User)
            .FirstOrDefaultAsync(e => e.LoginProvider == info.LoginProvider && e.ProviderKey == info.ProviderKey);
        
        return externalLogin?.User;
    }
    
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
    
    public async Task<IEnumerable<UserExternalLogin>> GetExternalLoginsAsync(User user)
    {
        return await _context.UserExternalLogins
            .Where(e => e.UserId == user.Id)
            .ToListAsync();
    }
}
}