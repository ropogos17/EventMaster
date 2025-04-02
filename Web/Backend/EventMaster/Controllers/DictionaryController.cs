using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Email.Services;
using EventMaster.ExternalLogin;
using EventMaster.Models;
using EventMaster.TwoFaAuth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Controllers
{
    [Route("api/dictionary")]
    [ApiController]
    public class DictionaryController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly EventMasterDbContext _context;
        private readonly ILogger<AuthController> _logger;

        public DictionaryController(UserManager<User> userManager, SignInManager<User> signInManager, EventMasterDbContext context, ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var dictionary = await _context.Translations.ToListAsync();
            return Ok(new
            {
                Type = "Success",
                Message = "Dictionary loaded successfully",
                Data = dictionary
            });
        }

        [HttpGet("{lang}")]
        public async Task<IActionResult> Get(string lang)
        {
            if (string.IsNullOrEmpty(lang))
            {
                return BadRequest(new
                {
                    Type = "Error",
                    Message = "Language is required"
                });
            }
            lang = lang.ToLower().Trim();
            List<string> validLangs = ["hu", "en", "de", "it", "cz", "ru", "jp"];
            if (lang.Length != 2 || !validLangs.Contains(lang))
            {
                return BadRequest(new
                {
                    Type = "Error",
                    Message = "Invalid language code"
                });
            }

            var dictionary = await _context.Translations.ToListAsync();
            var translations = GetTranslations(dictionary, lang);
            return Ok(new
            {
                Type = "Success",
                Message = "Dictionary loaded successfully",
                Lang = lang,
                Data = translations
            });
        }

        #region Helper functions
        private IEnumerable<object> GetTranslations(IEnumerable<Dictionary> dictionary, string lang)
        {
            return lang switch
            {
                "Hu" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.Hu
                }),
                "En" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.En
                }),
                "De" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.De
                }),
                "It" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.It
                }),
                "Cz" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.Cz
                }),
                "Ru" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.Ru
                }),
                "Jp" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.Jp
                }),
                _ => throw new ArgumentException($"Language '{lang}' not supported")
            };
        }
        #endregion
    }
}
