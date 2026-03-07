using System.Net;
using System.Net.Mail;

namespace yousssef.Services.Implementations
{
    public class EmailService : Services.Interfaces.IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendContactEmailAsync(string name, string email, string subject, string message, string? phone = null)
        {
            try
            {
                var recipientEmail = _configuration["EmailSettings:RecipientEmail"] ?? "youssefraslan00000@gmail.com";
                
                var emailBody = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                        <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 10px;'>
                            <h2 style='color: #667eea; border-bottom: 2px solid #667eea; padding-bottom: 10px;'>
                                📧 New Contact Form Submission
                            </h2>
                            
                            <div style='background: #f9f9f9; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                                <p><strong>📝 Name:</strong> {name}</p>
                                <p><strong>✉️ Email:</strong> <a href='mailto:{email}'>{email}</a></p>
                                {(!string.IsNullOrEmpty(phone) ? $"<p><strong>📞 Phone:</strong> {phone}</p>" : "")}
                                <p><strong>📌 Subject:</strong> {subject}</p>
                            </div>
                            
                            <div style='background: white; padding: 15px; border-left: 4px solid #667eea; margin: 20px 0;'>
                                <h3 style='color: #667eea; margin-top: 0;'>Message:</h3>
                                <p style='white-space: pre-wrap;'>{message}</p>
                            </div>
                            
                            <hr style='border: none; border-top: 1px solid #ddd; margin: 20px 0;'>
                            
                            <p style='color: #999; font-size: 12px; text-align: center;'>
                                This email was sent from your portfolio contact form at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC
                            </p>
                        </div>
                    </body>
                    </html>
                ";

                return await SendEmailAsync(recipientEmail, $"Portfolio Contact: {subject}", emailBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending contact email from {Email}", email);
                return false;
            }
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var smtpHost = _configuration["EmailSettings:SmtpHost"] ?? "smtp.gmail.com";
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
                var smtpUsername = _configuration["EmailSettings:SmtpUsername"];
                var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
                var fromEmail = _configuration["EmailSettings:FromEmail"] ?? smtpUsername;
                var fromName = _configuration["EmailSettings:FromName"] ?? "Portfolio Website";

                if (string.IsNullOrEmpty(smtpUsername) || string.IsNullOrEmpty(smtpPassword))
                {
                    _logger.LogWarning("SMTP credentials not configured. Email not sent.");
                    // For development: just log the email
                    _logger.LogInformation("Email would be sent to: {To}, Subject: {Subject}", toEmail, subject);
                    return true; // Return true in dev mode
                }

                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword)
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {Email}", toEmail);
                return false;
            }
        }
    }
}
