namespace CMS.Service.Interfaces;

public interface IEmailService
{
    Task SendAsyncEmail(string EmailTo , string Subject , string EmailBody);
}
