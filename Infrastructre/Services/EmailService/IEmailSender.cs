using System.Threading.Tasks;

namespace Infrastructre.Services.EmailService
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
    }
}
