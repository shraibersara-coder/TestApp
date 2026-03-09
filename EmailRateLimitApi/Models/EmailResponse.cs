namespace EmailRateLimitApi.Models
{
    public class EmailResponse
    {
        public string Email { get; set; } = string.Empty;
        public DateTime ReceivedAtUtc { get; set; }
    }
}
