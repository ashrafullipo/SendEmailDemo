using System.Net;
using System.Net.Mail;

namespace SendEmailDemo.HelperClass
{
    public class EmailHelper
    {
        public bool sendMail(string to, string subject, string msg)
        {
            try
            {
                MailMessage message = new MailMessage();
                message.From = new MailAddress("ashrafulislamlip06@gmail.com");
                message.To.Add(to);
                message.Subject = subject;
                message.IsBodyHtml = true;
                message.Body = msg;

                using (SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtpClient.EnableSsl = true;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new NetworkCredential(
                        "ashrafulislamlip06@gmail.com",
                        "pzkl kouo obvh kfwb" // App Password
                    );
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                    smtpClient.Send(message);
                }

                return true;
            }
            catch (Exception ex)
            {
                // Optional: লগ দেখতে চাও তবে নিচেরটা যোগ করো
                Console.WriteLine("Email sending error: " + ex.Message);
                return false;
            }
        }
    }
}
