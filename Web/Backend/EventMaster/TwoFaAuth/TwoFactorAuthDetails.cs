namespace EventMaster.TwoFaAuth
{
    /// <summary>
    /// Represents the details required for Two-Factor Authentication (2FA).
    /// </summary>
    public class TwoFactorAuthDetails
    {
        public string AuthenticatorKey { get; set; }
        public string FormattedKey { get; set; }
        public string QrCodeUri { get; set; }
        public string QrCodeBase64 { get; set; }
    }
}
