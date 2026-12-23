using GymSystem.MailHelpers;

namespace GymSystem.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email);
    }
}
