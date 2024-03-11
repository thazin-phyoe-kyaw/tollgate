using System;
namespace IV.MailSenderController
{
	public class AppSettings
	{
        public string ToEmails { get; set; }
        public string? DBUrl { get; set; }
        public int DBPort { get; set; }
        public string? DBUserName { get; set; }
        public string? DBPassword { get; set; }
        public string Schedule { get; set; }
        public string FromMail { get; set; }    
        public string ToMail { get; set; }
        public string Mail { get; set; }
    }
}

