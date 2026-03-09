using EmailRateLimitApi.Models;

namespace EmailRateLimitApi.Services
{
    public interface IEmailService
    {
        (bool success, EmailResponse? response, string? error, EmailResponse? lastValid) Handle(string email);
    }
}
