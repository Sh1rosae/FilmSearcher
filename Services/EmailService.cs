using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace FilmSearcher.Services
{
    public class EmailService
    {
        private readonly string smtpServer = "smtp.gmail.com";
        private readonly int smtpPort = 587;
        private readonly string smtpUser = "arsenijserzan@gmail.com";       
        private readonly string smtpPass = "fjvgtnpjdvdmwmgv";            
        private readonly string senderName = "FilmSearcher";

        public async Task SendTwoFactorCodeAsync(string toEmail, string code)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, smtpUser));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "Ваш двухфакторный код для FilmSearcher";

            message.Body = new TextPart("plain")
            {
                Text = $"Ваш код подтверждения: {code}\nПожалуйста, не передавайте его никому."
            };

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(smtpUser, smtpPass);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }
    }
}
