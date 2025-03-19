using System.Threading.Tasks;
using EventMaster.Email.Models;

namespace EventMaster.Email.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, string fromEmail, string fromName, bool isHtml = true);
        Task SendContactFormEmailAsync(ContactFormModel contactForm);
    }
}