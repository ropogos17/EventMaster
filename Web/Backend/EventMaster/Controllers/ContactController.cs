using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using EventMaster.Email.Models;
using EventMaster.Email.Services;

namespace EventMaster.Email.Controllers
{
    /// <summary>
    /// Controller responsible for handling email contact form submissions.
    /// Provides endpoints for sending contact form messages to the system administrators.
    /// </summary>
    [ApiController]
    [Route("api/email")]
    public class ContactController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<ContactController> _logger;

        public ContactController(IEmailService emailService, ILogger<ContactController> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        /// <summary>
        /// Processes a contact form submission and sends it as an email.
        /// Validates the model and handles any errors that occur during the email sending process.
        /// </summary>
        /// <param name="model">The contact form data containing sender information and message.</param>
        /// <returns>Success response if email is sent, error response otherwise.</returns>
        [HttpPost]
        public async Task<IActionResult> SendContactForm([FromBody] ContactFormModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _emailService.SendContactFormEmailAsync(model);
                return Ok(new
                {
                    Type = "email_sent",
                    Message = "Email sent successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending contact form email");
                return StatusCode(500, new
                {
                    Type = "message_failed",
                    Message = "Failed to send message. Please try again later."
                });
            }
        }
    }
}