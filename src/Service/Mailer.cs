using com.Service.Interfaces;
using com.Service.Properties;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;
using System;
using System.IO;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace com.Service
{
    public class Mailer : IMailer
    {
        private readonly SmtpSettings _smtpSettings;
        private readonly IWebHostEnvironment _env;

        public Mailer(IOptions<AppSettings> appSettings, IWebHostEnvironment env)
        {
            _smtpSettings = appSettings.Value.SmtpSettings;
            _env = env;
        }

        public async Task SendEmailAsync(string email, string subject, string body = null)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_smtpSettings.SenderName, _smtpSettings.SenderEmail));
                message.To.Add(MailboxAddress.Parse(email));
                message.Subject = subject;
                if (body != null)
                    message.Body = new TextPart(TextFormat.Html)
                    {
                        Text = body
                    };
                else
                {

                    message.Body = new TextPart(TextFormat.Html)
                    {
                        Text = Resources.emailtemplate
                    };
                }

                using var client = new SmtpClient
                {
                    ServerCertificateValidationCallback = (s, c, h, e) => true
                };

                client.CheckCertificateRevocation = false;
                client.ServerCertificateValidationCallback = (object sender,
                       X509Certificate certificate,
                       X509Chain chain,
                       SslPolicyErrors sslPolicyErrors) => true;

                await client.ConnectAsync(_smtpSettings.Server, _smtpSettings.Port, false);

                await client.AuthenticateAsync(_smtpSettings.Username, _smtpSettings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception e)
            {
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.TaskCanceled, null, e);
            }
        }
    }
}