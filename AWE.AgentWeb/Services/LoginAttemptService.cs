using Microsoft.Extensions.Caching.Memory;

namespace AWE.AgentWeb.Services
{
    /// <summary>
    /// Service to track and limit login attempts to prevent brute force attacks.
    /// </summary>
    public class LoginAttemptService
    {
        private readonly IMemoryCache _cache;
        private const int MaxAttempts = 5;
        private const int LockoutMinutes = 15;

        public LoginAttemptService(IMemoryCache cache)
        {
            _cache = cache;
        }

        private string GetKey(string identifier) => $"LoginAttempt_{identifier}";

        /// <summary>
        /// Records a failed login attempt.
        /// </summary>
        public void RecordFailedAttempt(string identifier)
        {
            var key = GetKey(identifier);
            var attempts = _cache.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(LockoutMinutes);
                return 0;
            });

            _cache.Set(key, attempts + 1, TimeSpan.FromMinutes(LockoutMinutes));
        }

        /// <summary>
        /// Clears login attempts after successful login.
        /// </summary>
        public void ClearAttempts(string identifier)
        {
            _cache.Remove(GetKey(identifier));
        }

        /// <summary>
        /// Checks if the user is locked out.
        /// </summary>
        public bool IsLockedOut(string identifier)
        {
            var attempts = _cache.Get<int>(GetKey(identifier));
            return attempts >= MaxAttempts;
        }

        /// <summary>
        /// Gets the number of remaining attempts.
        /// </summary>
        public int GetRemainingAttempts(string identifier)
        {
            var attempts = _cache.Get<int>(GetKey(identifier));
            return Math.Max(0, MaxAttempts - attempts);
        }

        /// <summary>
        /// Gets lockout duration in minutes.
        /// </summary>
        public int GetLockoutMinutes() => LockoutMinutes;
    }
}
