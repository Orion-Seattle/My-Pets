using System;
using System.Collections.Generic;
using System.Text;

namespace MP.BLL.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlMessage);
}
