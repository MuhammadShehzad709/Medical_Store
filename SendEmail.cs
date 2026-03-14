using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Medical_Store_
{
    public static class SendEmail
    {
        public static int Emailsend(string from,string to,string subject,string body)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(from);
                mail.To.Add(to);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.Credentials = new NetworkCredential(from, "odaj amqh kegi chhy\r\n");
                smtp.EnableSsl = true;
                smtp.Send(mail);
                return 1;
            }
            catch (Exception)
            {
                return 0;
              
            }
           
        }
    }
}
