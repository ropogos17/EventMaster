using System.Threading.Tasks;
using EventMaster.Email.Models;

namespace EventMaster.Email.Services
{
    /// <summary>
    /// Defines the contract for email services in the EventMaster application.
    /// Provides methods for sending various types of emails including standard messages,
    /// contact form submissions, email confirmations, password resets, and notifications.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Sends an email with the specified parameters.
        /// </summary>
        /// <param name="to">Recipient email address</param>
        /// <param name="subject">Email subject line</param>
        /// <param name="body">Email content</param>
        /// <param name="fromEmail">Sender email address</param>
        /// <param name="fromName">Sender display name</param>
        /// <param name="isHtml">Whether the body contains HTML content</param>
        Task SendEmailAsync(string to, string subject, string body, string fromEmail, string fromName, bool isHtml = true);

        /// <summary>
        /// Sends an email from a contact form submission.
        /// </summary>
        /// <param name="contactForm">Contact form data including name, email, and message</param>
        Task SendContactFormEmailAsync(ContactFormModel contactForm);

        /// <summary>
        /// Sends an email confirmation message with a verification link.
        /// </summary>
        /// <param name="to">Recipient email address</param>
        /// <param name="lang">Language code for localization</param>
        /// <param name="url">Confirmation URL to include in the email</param>
        Task SendEmailConfirmation(string to, string lang, string url);

        /// <summary>
        /// Sends a password reset email with a reset link.
        /// </summary>
        /// <param name="to">Recipient email address</param>
        /// <param name="url">Password reset URL to include in the email</param>
        Task SendPasswordReset(string to, string url);

        /// <summary>
        /// Sends a notification email using the system's default sender information.
        /// </summary>
        /// <param name="to">Recipient email address</param>
        /// <param name="subject">Email subject line</param>
        /// <param name="body">Email content</param>
        Task SendNotificationEmailAsync(string to, string subject, string body);
    }
}