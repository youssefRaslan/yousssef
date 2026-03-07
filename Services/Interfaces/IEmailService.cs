namespace yousssef.Services.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendContactEmailAsync(string name, string email, string subject, string message, string? phone = null);
        Task<bool> SendEmailAsync(string toEmail, string subject, string body);
    }
}
