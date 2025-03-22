namespace EventMaster.TwoFaAuth
{
    public class TwoFactorAuthDetails
    {
        public string AuthenticatorKey { get; set; }
        public string FormattedKey { get; set; }
        public string QrCodeUri { get; set; }
        public string QrCodeBase64 { get; set; }
    }
}
