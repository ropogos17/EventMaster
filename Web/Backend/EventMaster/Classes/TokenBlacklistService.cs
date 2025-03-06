using System.Collections.Concurrent;

namespace EventMaster.Classes
{
    public class TokenBlacklistService
    {
        private readonly ConcurrentDictionary<string, DateTime> _blacklistedTokens = new();

        public void BlacklistToken(string token, DateTime expirationTime)
        {
            _blacklistedTokens[token] = expirationTime;

            // Optional: Clean up expired tokens
            CleanupExpiredTokens();
        }

        public bool IsTokenBlacklisted(string token)
        {
            // Remove any expired tokens first
            CleanupExpiredTokens();
            return _blacklistedTokens.ContainsKey(token);
        }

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
