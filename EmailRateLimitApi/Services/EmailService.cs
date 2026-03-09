using EmailRateLimitApi.Models;
using System.Net.Mail;

namespace EmailRateLimitApi.Services
{
    public class EmailService : IEmailService
    {
        private static DateTime? _lastRequestTime;
        private static EmailResponse? _lastValidResponse;
        private static readonly object _lock = new();

        public (bool success, EmailResponse? response, string? error, EmailResponse? lastValid) Handle(string email)
        {
            if (!IsValidEmail(email))
                return (false, null, "Invalid email", null);

            lock (_lock)
            {
                var now = DateTime.UtcNow;

                if (_lastRequestTime.HasValue &&
                    (now - _lastRequestTime.Value).TotalSeconds < 3)
                {
                    return (false, null, "Too many requests", _lastValidResponse);
                }

                var response = new EmailResponse
                {
                    Email = email,
                    ReceivedAtUtc = now
                };

                _lastRequestTime = now;
                _lastValidResponse = response;

                return (true, response, null, null);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
