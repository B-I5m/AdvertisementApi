using AdvertisementWebApi.DTOs;
using AdvertisementWebApi.Interfaces;
using MimeKit;
using MimeKit.Text;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;

namespace AdvertisementWebApi.Services;

public class EmailService : IEmailService
{
    private readonly EmailConfiguration _configuration;

    public EmailService(IOptions<EmailConfiguration> configuration)
    {
        _configuration = configuration.Value;
    }

    public void SendEmail(MessageDto message, TextFormat format)
    {
        var emailMessage = new MimeMessage();
        emailMessage.From.Add(new MailboxAddress("no-reply", _configuration.From));
        emailMessage.To.AddRange(message.To);
        emailMessage.Subject = message.Subject;
        emailMessage.Body = new TextPart(format) { Text = message.Content };

        using var client = new SmtpClient();
        client.Connect(_configuration.SmtpServer, _configuration.Port, true);
        client.Authenticate(_configuration.UserName, _configuration.Password);
        client.Send(emailMessage);
        client.Disconnect(true);
    }
}