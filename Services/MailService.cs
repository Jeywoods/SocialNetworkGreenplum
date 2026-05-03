using System.Net;
using System.Net.Mail;

namespace GreenswampSite.Services
{
    public interface IMailService
    {
        bool SendEmail(string toEmail, string subject, string body);
    }

    public class MailService : IMailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUsername;
        private readonly string _smtpPassword;
        private readonly string _senderName;
        private readonly string _senderEmail;
        private readonly ILogger<MailService> _logger;

        public MailService(ILogger<MailService> logger)
        {
            _logger = logger;

            _smtpServer = Environment.GetEnvironmentVariable("MAIL_SMTP_SERVER") ?? "smtp.mail.ru";
            _smtpPort = int.Parse(Environment.GetEnvironmentVariable("MAIL_SMTP_PORT") ?? "587");
            _smtpUsername = Environment.GetEnvironmentVariable("MAIL_SMTP_USERNAME") ?? "";
            _smtpPassword = Environment.GetEnvironmentVariable("MAIL_SMTP_PASSWORD") ?? "";
            _senderName = Environment.GetEnvironmentVariable("MAIL_SENDER_NAME") ?? "Greenswamp Community";
            _senderEmail = Environment.GetEnvironmentVariable("MAIL_SENDER_EMAIL") ?? "";
        }

        public bool SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                using (var client = new SmtpClient(_smtpServer, _smtpPort))
                {
                    client.EnableSsl = true;  //шифрование
                    client.Credentials = new NetworkCredential(_smtpUsername, _smtpPassword); //регаемся
                    var fromAddress = new MailAddress(_senderEmail, _senderName); //адрес отправителя
                    var toAddress = new MailAddress(toEmail);  //адрес получателя
                    //письмо
                    using (var message = new MailMessage(fromAddress, toAddress))
                    {
                        message.Subject = subject; //тема
                        message.Body = body;       //содержание
                        message.IsBodyHtml = true; 
                        client.Send(message);
                    }
                }
                _logger.LogInformation("Email sent to {ToEmail}", toEmail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {ToEmail}", toEmail);
                return false;
            }
        }
    }
}