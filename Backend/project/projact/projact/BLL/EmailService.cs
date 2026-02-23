using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace projact.BLL
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlMessage)
        {
            try
            {
                _logger.LogInformation("Attempting to send email to {Email} with subject: {Subject}", 
                    toEmail, subject);

                var email = new MimeMessage();
                // הגדרת השולח - נלקח מה-appsettings
                email.From.Add(MailboxAddress.Parse(_config["EmailSettings:EmailFrom"]));
                // הגדרת הנמען
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;
                email.Body = new TextPart(TextFormat.Html) { Text = htmlMessage };

                // שימוש מפורש ב-SmtpClient של MailKit
                using var smtp = new MailKit.Net.Smtp.SmtpClient();

                // התחברות לשרת
                await smtp.ConnectAsync(
                    _config["EmailSettings:SmtpHost"],
                    587,
                    SecureSocketOptions.StartTls
                );

                _logger.LogInformation("Connected to SMTP server: {SmtpHost}", _config["EmailSettings:SmtpHost"]);

                // התחברות עם המייל והסיסמה (ה-16 אותיות)
                await smtp.AuthenticateAsync(
                    _config["EmailSettings:EmailFrom"],
                    _config["EmailSettings:EmailPassword"]
                );

                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}. Subject: {Subject}. Error: {ErrorMessage}", 
                    toEmail, subject, ex.Message);
                throw;
            }
        }
    }
}