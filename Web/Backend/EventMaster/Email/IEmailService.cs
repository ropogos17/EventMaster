using System.Threading.Tasks;
using EventMaster.Email.Models;

namespace EventMaster.Email.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, string fromEmail, string fromName, bool isHtml = true);
        Task SendContactFormEmailAsync(ContactFormModel contactForm);
        Task SendEmailConfirmation(string to, string lang, string url);
        Task SendPasswordReset(string to, string url);
        Task SendNotificationEmailAsync(string to, string subject, string body);
    }
}