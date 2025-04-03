using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using EventMaster.Email.Models;
using EventMaster.Email.Services;

namespace EventMaster.Email.Controllers
{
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