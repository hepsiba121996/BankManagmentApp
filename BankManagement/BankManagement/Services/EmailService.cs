using BankManagement.IServices;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;
using System.Net;
using System.Net.Mail;
using System.Reflection;

namespace BankManagement.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendEmailAsync(string toemail,string subject, string body)
        {
            var smtpClient = new SmtpClient(_configuration["EmailSettings:Host"])

            {
                 Port = Convert.ToInt32(_configuration["EmailSettings:Port"]),
                Credentials = new NetworkCredential(_configuration["EmailSettings:Email"], 
                                                   _configuration["EmailSettings:Password"]),

              EnableSsl = true

            };
            var mailmsg = new MailMessage
            {
                From = new MailAddress(_configuration["EmailSettings:Email"]),
                Subject= subject,

                Body= body,
                IsBodyHtml = true
             };

            mailmsg.To.Add(toemail);
            await smtpClient.SendMailAsync(mailmsg);
        }



    }
}
