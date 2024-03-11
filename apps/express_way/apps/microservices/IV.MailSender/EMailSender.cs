using System.Net.Mail;
using System.Net.Mime;

namespace IV.MailSender;
public static class EMailSender
{
    //public static void SendEmail(string toMails, string subject, string body, byte[] fileBytes, string fileName)
    //{
    //    try
    //    {
    //        //string appName = "TGMS Mail Sender";
    //        //string appPassword = "lqffzcvswtlovvqb"; //lqff zcvs wtlo vvqb

    //        var toMailArray = toMails.Split(";").Select(mail => mail.Trim()).ToList();

    //        string fromEmail = "tgms-noreply@intellivale.com";
    //        //string toEmail = "yadanazinmg@gmail.com";// "anthtoonaing @gmail.com";
    //        string smtpServer = "smtp-relay.brevo.com";// "smtp -relay.sendinblue.com"; // SMTP server address
    //        int smtpPort = 587; // SMTP server port (commonly 587 for TLS) //SSL 465
    //        string smtpUsername = "anthtoonaing@gmail.com"; //brevo login
    //        string smtpPassword = "7GQPK0kAhZXfrDO6"; //brevo SMTP key 

    //        // Create a new MailMessage object
    //        MailMessage mail = new MailMessage();
    //        mail.From = new MailAddress(fromEmail);
    //        foreach (var toEmail in toMailArray)
    //        {
    //            mail.To.Add(new MailAddress(toEmail));
    //        }

    //        mail.Subject = subject; // "Daily Excel Report";
    //        mail.Body = body; // "Please find attached the Excel report.";

    //        // Create a MemoryStream with the byte array of the file
    //        using (MemoryStream ms = new MemoryStream(fileBytes))
    //        {
    //            // Create an attachment from the MemoryStream
    //            Attachment attachment = new Attachment(ms, fileName, MediaTypeNames.Application.Octet);
    //            mail.Attachments.Add(attachment);

    //            // SMTP client setup
    //            using (SmtpClient smtpClient = new SmtpClient(smtpServer, smtpPort))
    //            {
    //                smtpClient.EnableSsl = true; // Enable SSL if required by your SMTP server
    //                                             //smtpClient.UseDefaultCredentials = false;
    //                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
    //                smtpClient.Credentials = new System.Net.NetworkCredential(smtpUsername, smtpPassword);

    //                // Send the email
    //                smtpClient.Send(mail);
    //                Console.WriteLine("Email sent successfully.");
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        //	Message	"The SMTP server requires a secure connection or the client was not authenticated. The server response was: 5.7.0 Authentication Required. Learn more at"	
    //        Console.WriteLine("Error sending email: " + ex.Message);
    //    }
    //}

    public static async Task SendEmail(MailMessage? mail)
    {
        await Task.Run(() =>
        {
            try
            {
                if (mail != null)
                {
                    string smtpServer = "smtp-relay.brevo.com";// "smtp -relay.sendinblue.com";
                    int smtpPort = 587; // SMTP server port (commonly 587 for TLS) //SSL 465
                    string smtpUsername = "anthtoonaing@gmail.com"; //brevo login
                    string smtpPassword = "7GQPK0kAhZXfrDO6"; //brevo SMTP key 

                    using (SmtpClient smtpClient = new SmtpClient(smtpServer, smtpPort))
                    {
                        smtpClient.EnableSsl = true; // Enable SSL if required by your SMTP server
                                                     //smtpClient.UseDefaultCredentials = false;
                        smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                        smtpClient.Credentials = new System.Net.NetworkCredential(smtpUsername, smtpPassword);

                        // Send the email
                        smtpClient.Send(mail);
                        Console.WriteLine("Email sent successfully.");
                    }
                }
            }
            catch (Exception ex)
            {
                //	Message	"The SMTP server requires a secure connection or the client was not authenticated. The server response was: 5.7.0 Authentication Required. Learn more at"	
                Console.WriteLine("Error sending email: " + ex.Message);
            }
        });
    }
}
