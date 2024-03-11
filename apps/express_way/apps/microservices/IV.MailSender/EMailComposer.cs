using System;
using System.Net.Mail;
using System.Net.Mime;
using System.IO;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;

namespace IV.MailSender
{
	public class EMailComposer
	{
        //public static byte[] PreapreAttachment( )
        //{
        //    byte[] fileContent;
        //    // Creating an Excel file with ClosedXML
        //    using (var workbook = new XLWorkbook()) {
        //        var worksheet = workbook.Worksheets.Add("Sample Sheet");
        //        worksheet.Cell(1, 1).Value = "Hello";
        //        worksheet.Cell(1, 2).Value = "World";
        //        using (var stream = new MemoryStream()) {
        //            workbook.SaveAs(stream);
        //            stream.Position = 0;
        //            fileContent = stream.ToArray();
        //            return fileContent;
        //        }
        //    }
          
        //}

		public static MailMessage? CreateMail(string toMails,string BccMail, string subject, string body, byte[] fileBytes, byte[] summaryfileBytes, string fileName)
		{
            try
            {
                string fromEmail = "tgms-noreply@intellivale.com";
                var toMailArray = toMails.Split(";").Select(mail => mail.Trim()).ToList();

                string smtpServer = "smtp-relay.brevo.com";// "smtp -relay.sendinblue.com";
                int smtpPort = 587; // SMTP server port (commonly 587 for TLS) //SSL 465
                string smtpUsername = "anthtoonaing@gmail.com"; //brevo login
                string smtpPassword = "7GQPK0kAhZXfrDO6"; //brevo SMTP key 

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromEmail);
                foreach (var toEmail in toMailArray)
                {
                    mail.To.Add(new MailAddress(toEmail));
                }
                if (!String.IsNullOrEmpty(BccMail)) {
                    mail.Bcc.Add(new MailAddress(BccMail));
                }
          

                mail.Subject = subject; // "Daily Excel Report";
                mail.Body = body; // "Please find attached the Excel report.";

                //using (MemoryStream ms = new MemoryStream(fileBytes)) {
                //    Attachment attachment = new Attachment(ms, fileName, MediaTypeNames.Application.Octet);
                //    mail.Attachments.Add(attachment);
                //}

                using MemoryStream ms = new MemoryStream(fileBytes);
                using MemoryStream ms2 = new MemoryStream(summaryfileBytes);
                // Create an attachment from the MemoryStream
                Attachment attachment = new Attachment(ms, fileName, MediaTypeNames.Application.Octet);
                mail.Attachments.Add(attachment);

                Attachment attachment2 = new Attachment(ms2, $"summary_{fileName}", MediaTypeNames.Application.Octet);
                mail.Attachments.Add(attachment2);

                // SMTP client setup
                using SmtpClient smtpClient = new SmtpClient(smtpServer, smtpPort);
                smtpClient.EnableSsl = true; // Enable SSL if required by your SMTP server
                                                //smtpClient.UseDefaultCredentials = false;
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpClient.Credentials = new System.Net.NetworkCredential(smtpUsername, smtpPassword);

                // Send the email
                smtpClient.Send(mail);
                Console.WriteLine("Email sent successfully.");
                

                //MemoryStream ms = new();
                //try {
                //    ms = new MemoryStream(fileBytes);
                //    // Create an attachment from the MemoryStream
                //    Attachment attachment = new Attachment(ms, fileName, MediaTypeNames.Application.Octet);
                //    mail.Attachments.Add(attachment);

                //    // SMTP client setup
                //    using SmtpClient smtpClient = new SmtpClient(smtpServer, smtpPort);
                //    smtpClient.EnableSsl = true; // Enable SSL if required by your SMTP server
                //                                 //smtpClient.UseDefaultCredentials = false;
                //    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                //    smtpClient.Credentials = new System.Net.NetworkCredential(smtpUsername, smtpPassword);

                //    // Send the email
                //    smtpClient.Send(mail);
                //    Console.WriteLine("Email sent successfully.");
                //}
                //catch(Exception ex) {
                //    //
                //}
                //finally {
                //    ms.Dispose();
                //}
                
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return null;
        }
	}
}

