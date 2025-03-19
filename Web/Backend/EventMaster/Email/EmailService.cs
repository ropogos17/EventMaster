using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using EventMaster.Email.Models;

namespace EventMaster.Email.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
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
    }
}