using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using EventMaster.Email.Models;
using EventMaster.Data;

namespace EventMaster.Email.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;
        private readonly EventMasterDbContext _context;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger, EventMasterDbContext context)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
            _context = context;
        }

        public async Task SendEmailAsync(string to, string subject, string body, string fromEmail, string fromName, bool isHtml = true)
        {
            try
            {
                var email = new MimeMessage();

                // The sender is dynamic - from the contact form
                email.From.Add(new MailboxAddress(fromName, fromEmail));
                email.To.Add(MailboxAddress.Parse(to));
                email.Subject = subject;

                var bodyBuilder = new BodyBuilder();
                if (isHtml)
                {
                    bodyBuilder.HtmlBody = body;
                }
                else
                {
                    bodyBuilder.TextBody = body;
                }

                email.Body = bodyBuilder.ToMessageBody();

                using var smtp = new SmtpClient();
                
                await smtp.ConnectAsync(
                    _emailSettings.SmtpServer,
                    _emailSettings.SmtpPort,
                    _emailSettings.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto
                );

                // Note: We still authenticate with the fixed SMTP credentials
                await smtp.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation($"Email sent successfully to {to} from {fromEmail}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending email to {to} from {fromEmail}");
                throw;
            }
        }

        public async Task SendNotificationEmailAsync(string to, string subject, string body)
        {
            await SendEmailAsync(to, subject, body, _emailSettings.SenderEmail, _emailSettings.SenderName);
        }

        public async Task SendContactFormEmailAsync(ContactFormModel contactForm)
        {
            string subject = $"Contact Form: {contactForm.Name}";

            string htmlBody = $@"
                <h2>Contact Form Submission</h2>
                <p><strong>Message: {contactForm.Email}</strong></p>
                <p>{contactForm.Message}</p>
            ";

            // Send email FROM the form submitter's email TO the fixed recipient
            await SendEmailAsync(
                to: _emailSettings.SenderEmail,
                subject: subject,
                body: htmlBody,
                fromEmail: contactForm.Email, // Dynamic sender email
                fromName: contactForm.Name,   // Dynamic sender name
                isHtml: true
            );
        }

        public async Task SendEmailConfirmation(string to, string url)
        {
            string subject = "EventMaster Email Confirmation";
            string htmlBody = $@"
                <h2>Email Confirmation</h2>
                <p>Please confirm your email address by clicking the link below:</p>
                <a href='{url}'>Confirm Email</a>
            ";
            await SendEmailAsync(to, subject, htmlBody, _emailSettings.SenderEmail, _emailSettings.SenderName);
        }

        public async Task SendPasswordReset(string to, string url)
        {
            string subject = "EventMaster Password Reset";
            string htmlBody = $@"
                <h2>Password Reset</h2>
                <p>Please reset your password by clicking the link below:</p>
                <a href='{url}'>Reset Password</a>
            ";
            await SendEmailAsync(to, subject, htmlBody, _emailSettings.SenderEmail, _emailSettings.SenderName);
        }
    }
}