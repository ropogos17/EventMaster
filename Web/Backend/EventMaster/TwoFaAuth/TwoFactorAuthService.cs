using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using QRCoder;
using EventMaster.Models;
using System.Text.Encodings.Web;

namespace EventMaster.TwoFaAuth
{
    /// <summary>
    /// Provides functionality for managing two-factor authentication in the EventMaster application.
    /// Handles generation of authenticator keys, QR codes, and recovery codes.
    /// Supports time-based one-time password (TOTP) authentication protocols.
    /// </summary>
    public class TwoFactorAuthService
    {
        private readonly UserManager<User> _userManager;

        public TwoFactorAuthService(
            UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        /// <summary>
        /// Generates all necessary details for setting up two-factor authentication for a user.
        /// Includes resetting the authenticator key, creating QR codes, and formatting the key for display.
        /// </summary>
        /// <param name="user">The user for whom to generate 2FA details</param>
        /// <returns>A complete set of details needed for 2FA setup</returns>
        public async Task<TwoFactorAuthDetails> GenerateTwoFactorAuthenticationDetailsAsync(User user)
        {
            // Reset the authenticator key
            await _userManager.ResetAuthenticatorKeyAsync(user);
            var authenticatorKey = await _userManager.GetAuthenticatorKeyAsync(user);

            var formattedKey = GetFormattedKey(authenticatorKey);
            var qrCodeUri = GenerateQrCodeUri(user.Email, authenticatorKey);
            var qrCodeBase64 = GenerateQrCodeBase64(qrCodeUri);

            return new TwoFactorAuthDetails
            {
                AuthenticatorKey = authenticatorKey,
                FormattedKey = formattedKey,
                QrCodeUri = qrCodeUri,
                QrCodeBase64 = qrCodeBase64
            };
        }

        /// <summary>
        /// Generates a set of recovery codes for a user.
        /// These codes can be used as backup when the authenticator app is not available.
        /// </summary>
        /// <param name="user">The user for whom to generate recovery codes</param>
        /// <returns>A collection of recovery codes</returns>
        public async Task<IEnumerable<string>> GenerateRecoveryCodesAsync(User user)
        {
            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
            return recoveryCodes;
        }

        /// <summary>
        /// Formats an authenticator key for better readability.
        /// Inserts spaces every 4 characters to make manual entry easier.
        /// </summary>
        /// <param name="unformattedKey">The raw authenticator key</param>
        /// <returns>A formatted version of the key with spaces</returns>
        private string GetFormattedKey(string unformattedKey)
        {
            var result = new StringBuilder();

            for (var i = 0; i < unformattedKey.Length; i++)
            {
                if (i > 0 && i % 4 == 0)
                {
                    result.Append(" ");
                }
                result.Append(unformattedKey[i]);
            }

            return result.ToString();
        }

        /// <summary>
        /// Generates a URI for QR code generation according to the TOTP standard.
        /// This URI can be scanned by authenticator apps to set up 2FA.
        /// </summary>
        /// <param name="email">The user's email address</param>
        /// <param name="unformattedKey">The authenticator key</param>
        /// <returns>A URI string that follows the otpauth protocol</returns>
        private string GenerateQrCodeUri(string email, string unformattedKey)
        {
            const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";

            // Your application name here
            string appName = "EventMaster";

            return string.Format(
                AuthenticatorUriFormat,
                Uri.EscapeDataString(appName),
                Uri.EscapeDataString(email),
                unformattedKey);
        }

        /// <summary>
        /// Generates a base64-encoded image string of a QR code for the given text.
        /// This can be embedded directly in HTML for display to users.
        /// </summary>
        /// <param name="text">The text to encode in the QR code</param>
        /// <returns>A base64-encoded string representation of the QR code image</returns>
        private string GenerateQrCodeBase64(string text)
        {
            using (var qrGenerator = new QRCodeGenerator())
            {
                using (var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.M))
                {
                    using (var qrCode = new Base64QRCode(qrCodeData))
                    {
                        return qrCode.GetGraphic(20);
                    }
                }
            }
        }
    }
}
