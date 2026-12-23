using GymSystem.MailHelpers;
using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
using IMailService = GymSystem.Services.Interfaces.IMailService;


namespace GymSystem.Services.Classes
{
    public class MailService : IMailService
    {
        public async Task SendEmailAsync(Email email)
        {
            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress("Gym System", "safeiahamed33@gmail.com"));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("safeiahamed33@gmail.com", "tykrhanzaxtnmlgn");
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
