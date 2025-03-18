using System;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using Microsoft.Win32;

namespace EventMasterAdmin
{
    public static class TokenStorage
    {
        // Save refresh token securely using DPAPI
        public static void SaveRefreshToken(string token)
        {
            try
            {
                byte[] tokenBytes = Encoding.UTF8.GetBytes(token);
                byte[] encryptedData = ProtectedData.Protect(
                    tokenBytes,
                    null,
                    DataProtectionScope.CurrentUser);

                Registry.SetValue(MainWindow.SETTINGS_KEY, "refresh-token", encryptedData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving refresh token: {ex.Message}");
                throw;
            }
        }

        // Retrieve refresh token
        public static string? GetRefreshToken()
        {
            byte[]? encryptedData = (byte[]?)Registry.GetValue(MainWindow.SETTINGS_KEY, "refresh-token", null);
            if (encryptedData == null)
            {
                return null;
            }

            byte[] tokenBytes = ProtectedData.Unprotect(
                encryptedData,
                null,
                DataProtectionScope.CurrentUser);

            return Encoding.UTF8.GetString(tokenBytes);
        }

        // Delete refresh token
        public static void DeleteRefreshToken()
        {
            try
            {
                Microsoft.Win32.Registry.CurrentUser.OpenSubKey(MainWindow.SETTINGS_KEY.Replace("HKEY_CURRENT_USER\\", ""), true)?.DeleteValue("refresh-token", false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting refresh token: {ex.Message}");
            }
        }
    }
}