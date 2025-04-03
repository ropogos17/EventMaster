using System.Collections.Concurrent;

namespace EventMaster.Classes
{
    /// <summary>
    /// Manages a blacklist of invalidated JWT tokens to prevent their further use.
    /// Provides functionality to add tokens to the blacklist and check if a token is blacklisted.
    /// Automatically removes expired tokens from the blacklist to conserve memory.
    /// </summary>
    public class TokenBlacklistService
    {
        private readonly ConcurrentDictionary<string, DateTime> _blacklistedTokens = new();

        /// <summary>
        /// Adds a token to the blacklist with its expiration time.
        /// Also performs cleanup of expired tokens to maintain blacklist efficiency.
        /// </summary>
        /// <param name="token">The JWT token to blacklist</param>
        /// <param name="expirationTime">When the token expires</param>
        public void BlacklistToken(string token, DateTime expirationTime)
        {
            _blacklistedTokens[token] = expirationTime;

            // Optional: Clean up expired tokens
            CleanupExpiredTokens();
        }

        /// <summary>
        /// Checks if a given token is in the blacklist.
        /// Returns true if the token is blacklisted, otherwise false.
        /// Automatically removes expired tokens before checking.
        /// </summary>
        /// <param name="token">The JWT token to check</param>
        /// <returns>True if the token is blacklisted, otherwise false</returns>
        public bool IsTokenBlacklisted(string token)
        {
            // Remove any expired tokens first
            CleanupExpiredTokens();
            return _blacklistedTokens.ContainsKey(token);
        }

        /// <summary>
        /// Removes expired tokens from the blacklist to conserve memory.
        /// This is called automatically during token operations.
        /// </summary>
        private void CleanupExpiredTokens()
        {
            var expiredTokens = _blacklistedTokens
                .Where(x => x.Value < DateTime.Now)
                .Select(x => x.Key)
                .ToList();

            foreach (var token in expiredTokens)
            {
                _blacklistedTokens.TryRemove(token, out _);
            }
        }
    }
}
