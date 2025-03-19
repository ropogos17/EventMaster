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

        public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
        {
            try
            {
                var email = new MimeMessage();
                
                email.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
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
                
                await smtp.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
                
                _logger.LogInformation($"Email sent successfully to {to}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending email to {to}");
                throw;
            }
        }

        public async Task SendContactFormEmailAsync(ContactFormModel contactForm)
        {
            // You can send to your own email address or use the one from contactForm
            string recipientEmail = _emailSettings.SenderEmail; // Or any other email you want to receive these messages
            string subject = $"New Contact Form Submission from {contactForm.Name}";
            
            string htmlBody = $@"
                <h2>New Contact Form Submission</h2>
                <p><strong>From:</strong> {contactForm.Name}</p>
                <p><strong>Email:</strong> {contactForm.Email}</p>
                <p><strong>Message:</strong></p>
                <p>{contactForm.Message}</p>
            ";

            await SendEmailAsync(recipientEmail, subject, htmlBody);
            
            // Optionally send a confirmation email to the user
            await SendConfirmationEmailAsync(contactForm);
        }
        
        private async Task SendConfirmationEmailAsync(ContactFormModel contactForm)
        {
            string subject = "We've received your message";
            
            string htmlBody = $@"
                <h2>Thank you for contacting us, {contactForm.Name}!</h2>
                <p>We've received your message and will get back to you shortly.</p>
                <p>Here's a copy of your message:</p>
                <blockquote>{contactForm.Message}</blockquote>
                <p>Best regards,<br>The Team</p>
            ";

            await SendEmailAsync(contactForm.Email, subject, htmlBody);
        }
    }
}