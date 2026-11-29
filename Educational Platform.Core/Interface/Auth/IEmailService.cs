using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Interface;
public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlMessage);
}