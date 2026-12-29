using E_Commerce.Settings;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MimeKit;

namespace E_Commerce.Services
{
    

    public class EmailService(IOptions<MailSettings> options) : IEmailService
    {
        private readonly MailSettings _settings = options.Value;
        public async Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellation = default)
        {

            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                _settings.DisplayName,
                _settings.Mail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart("html")
            {
                Text = body
            };
            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _settings.Host,
                _settings.Port,
                MailKit.Security.SecureSocketOptions.StartTls, cancellation);
            await smtp.AuthenticateAsync(
               _settings.Mail, _settings.Password, cancellation);
            await smtp.SendAsync(email, cancellation);

            await smtp.DisconnectAsync(true, cancellation);

        }
    }

}

