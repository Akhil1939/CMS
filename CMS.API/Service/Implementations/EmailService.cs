using System.Net;
using System.Net.Mail;
using CMS.Service.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CMS.Service.Implementations;

public class EmailService(IConfiguration configuration): IEmailService
{
    public async Task SendAsyncEmail(string EmailTo, string Subject, string EmailBody)
    {
        string? MailServer = configuration["EmailSettings:MailServer"];
        int MailPort = configuration.GetValue<int>("EmailSettings:MailPort");;
        string? SenderName = configuration["EmailSettings:SenderName"];
        string? EmailFrom = configuration["EmailSettings:FromEmail"];
        string? Pass = configuration["EmailSettings:Password"];

        SmtpClient smtp = new(MailServer, MailPort)
        {
            Credentials = new NetworkCredential(EmailFrom, Pass),
            EnableSsl = true,
            UseDefaultCredentials = false
        };

        MailAddress Sender = new(EmailFrom!, SenderName);

        MailMessage message = new()
        {
            From = Sender,
            Subject = Subject,
            Body = EmailBody,
            IsBodyHtml = true
        };

        message.To.Add(EmailTo);

        await smtp.SendMailAsync(message);
    }
}
