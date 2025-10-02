using Microsoft.Extensions.Configuration;
using RentallApp.Core.Notification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Notification.Email
{
    public class EmailNotification : IEmailNotification
    {
        private readonly IConfiguration _Configuration;
        public EmailNotification(IConfiguration configuration)
        {
            _Configuration = configuration;
        }
        public async Task SendEmailAsync(string to /*kime gönderilecek*/, string subject /*açıklama*/, string message)
        {
            using (SmtpClient smtpClient = new SmtpClient(_Configuration["SmtpSettings:SmtpServer"], Convert.ToInt32(_Configuration["SmtpSettings:SmtpPort"])))
            {
                smtpClient.Credentials = new NetworkCredential(_Configuration["SmtpSettings:SmtpUsername"], _Configuration["SmtpSettings:SmtpPassword"]);
                smtpClient.EnableSsl = true;

                MailMessage mailMessage = new MailMessage()
                {
                    From = new MailAddress(_Configuration["SmtpSettings:SmtpUsername"]),
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(to);
                try
                {
                    smtpClient.Send(mailMessage);
                    Console.WriteLine("E-posta başarıyla gönderildi.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("E-posta gönderirken hata oluştu: " + ex.Message);
                }
            }
        }
    }
}
