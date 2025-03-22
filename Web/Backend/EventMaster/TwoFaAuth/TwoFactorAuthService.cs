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
    public class TwoFactorAuthService
    {
        private readonly UserManager<User> _userManager;

        public TwoFactorAuthService(
            UserManager<User> userManager)
        {
            _userManager = userManager;
        }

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

        public async Task<IEnumerable<string>> GenerateRecoveryCodesAsync(User user)
        {
            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
            return recoveryCodes;
        }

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
