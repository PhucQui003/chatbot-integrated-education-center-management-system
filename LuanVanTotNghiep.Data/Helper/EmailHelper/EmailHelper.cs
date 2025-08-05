using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Helper.EmailHelper
{
    public static class EmailHelper
    {
        public static bool EmailSendingHandle(string smtpServer, int port, string username, string password, string mailFrom, string mailSendTo, string mailSubject, string htmlBodyText)
        {
            try
            {
                // create email message
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(mailFrom));
                email.To.Add(MailboxAddress.Parse(mailSendTo));
                email.Subject = mailSubject;

                email.Body = new TextPart(TextFormat.Html)
                {
                    Text = htmlBodyText
                };

                // send email
                using var smtp = new SmtpClient(); // be careful if using nhầm
                smtp.Connect(smtpServer, port, SecureSocketOptions.StartTls);
                smtp.Authenticate(username, password);
                smtp.Send(email);
                smtp.Disconnect(true);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
