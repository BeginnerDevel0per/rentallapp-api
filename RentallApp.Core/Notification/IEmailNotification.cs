using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.Notification
{
    public interface IEmailNotification
    {
        Task SendEmailAsync(string Email, string subject, string message);
    }
}
