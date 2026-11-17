using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using WebApp.Options;

namespace WebApp.Services.Mail
{
    internal sealed class SmtpMailService(IOptions<SmtpOptions> smtpOptions) : IMailService
    {
        private readonly SmtpOptions _smtpOptions = smtpOptions.Value;

        public async Task<bool> SendMessageAsync(
            string email,
            string subject, 
            string body, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var mailMessage = new MailMessage(_smtpOptions.Email, email)
                {
                    Subject = subject,
                    Body = body
                };

                using var smtpClient = new SmtpClient(_smtpOptions.Server, _smtpOptions.Port)
                {
                    Credentials = new NetworkCredential(_smtpOptions.Email, _smtpOptions.Password),
                    EnableSsl = true,
                };

                await smtpClient.SendMailAsync(mailMessage, cancellationToken);

                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }
    }
}
