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
    /// <summary>
    /// Controller responsible for managing multilingual translations for the application.
    /// Provides endpoints for retrieving translation dictionaries for different languages.
    /// Supports localization for multiple languages including Hungarian, English, German, 
    /// Italian, Czech, Russian, and Japanese.
    /// </summary>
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

        /// <summary>
        /// Retrieves the complete translation dictionary for all supported languages.
        /// </summary>
        /// <returns>The complete multi-language dictionary with all translation entries.</returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var dictionary = await _context.Translations.ToListAsync();
            return Ok(new
            {
                Type = "dictionary_loaded",
                Message = "Dictionary loaded successfully",
                Data = dictionary
            });
        }

        /// <summary>
        /// Retrieves translations for a specific language.
        /// Validates the language code and returns translations specific to that language.
        /// </summary>
        /// <param name="lang">The two-letter language code (e.g., "en", "de", "hu").</param>
        /// <returns>Dictionary entries for the specified language.</returns>
        [HttpGet("{lang}")]
        public async Task<IActionResult> Get(string lang)
        {
            if (string.IsNullOrEmpty(lang))
            {
                return BadRequest(new
                {
                    Type = "language_required",
                    Message = "Language is required"
                });
            }
            lang = lang.ToLower().Trim();
            List<string> validLangs = ["hu", "en", "de", "it", "cz", "ru", "jp"];
            if (lang.Length != 2 || !validLangs.Contains(lang))
            {
                return BadRequest(new
                {
                    Type = "invalid_language_code",
                    Message = "Invalid language code"
                });
            }

            var dictionary = await _context.Translations.ToListAsync();
            IEnumerable<object> translations = [];
            try
            {
                translations = GetTranslations(dictionary, lang);
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    Type = "invalid_language_code",
                    Message = "Invalid language code"
                });
            }
            return Ok(new
            {
                Type = "dictionary_loaded",
                Message = "Dictionary loaded successfully",
                Lang = lang,
                Data = translations
            });
        }

        #region Helper functions
        /// <summary>
        /// Extracts and formats translations for a specific language from the dictionary.
        /// </summary>
        /// <param name="dictionary">The complete dictionary containing all languages.</param>
        /// <param name="lang">The language code to extract translations for.</param>
        /// <returns>Collection of translation objects for the specified language.</returns>
        /// <exception cref="ArgumentException">Thrown when an unsupported language code is provided.</exception>
        private IEnumerable<object> GetTranslations(IEnumerable<Dictionary> dictionary, string lang)
        {
            return lang switch
            {
                "hu" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.Hu
                }),
                "en" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.En
                }),
                "de" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.De
                }),
                "it" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.It
                }),
                "cz" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.Cz
                }),
                "ru" => dictionary.Select(x => new
                {
                    x.Id,
                    x.Key,
                    Value = x.Ru
                }),
                "jp" => dictionary.Select(x => new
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
