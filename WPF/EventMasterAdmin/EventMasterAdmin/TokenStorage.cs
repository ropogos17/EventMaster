using System;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using Microsoft.Win32;

namespace EventMasterAdmin
{
    /// <summary>
    /// Provides secure storage and retrieval of authentication tokens.
    /// Uses Windows Data Protection API (DPAPI) for encryption and the Windows Registry for storage.
    /// Handles saving, retrieving, and deleting refresh tokens securely.
    /// </summary>
    public static class TokenStorage
    {
        /// <summary>
        /// Saves a refresh token securely using DPAPI encryption.
        /// Stores the encrypted token in the Windows Registry.
        /// </summary>
        /// <param name="token">The refresh token to save.</param>
        /// <exception cref="Exception">Thrown when the token cannot be saved.</exception>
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

        /// <summary>
        /// Retrieves and decrypts the stored refresh token.
        /// </summary>
        /// <returns>The decrypted refresh token, or null if no token is stored.</returns>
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

        /// <summary>
        /// Deletes the stored refresh token from the Windows Registry.
        /// </summary>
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