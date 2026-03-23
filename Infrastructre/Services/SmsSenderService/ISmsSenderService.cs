
namespace Infrastructre.Services.SmsSenderService
{
    public interface ISmsSenderService
    {
        Task SendSmsAsync(string toPhoneNumber, string message);
    }
}
