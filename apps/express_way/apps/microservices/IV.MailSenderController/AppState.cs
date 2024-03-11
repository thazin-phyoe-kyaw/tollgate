using DocumentFormat.OpenXml.Spreadsheet;
using IV.MailSenderController.DataContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.MailSenderController {
    internal class AppState {
        private static readonly Lazy<AppState> _lazy = new Lazy<AppState>(() => new AppState(Thread.CurrentThread.ManagedThreadId));
        public static AppState Instance => _lazy.Value;

        public AppSettings Settings { get; private set; }


        public string DBUserName=>Settings.DBUserName;
        public string DBPassword => Settings.DBPassword;
        public string DBUrl => Settings.DBUrl;
        public string FromMail => Settings.FromMail;
        public string ToMail => Settings.ToMail;
        public string Mail => Settings.Mail;


        public int InitializedBy { get; }
        public string AppRootPath { get; private set; }
        public string TimeFormat => "dd/MM/yy hh:mm:ss tt";
        public string ReportTimeFormat => "ddMMyy_hhmmss_tt";


        private AppState(int initializedBy) {
            InitializedBy = initializedBy;

            var path = AppDomain.CurrentDomain.BaseDirectory;
            AppRootPath = Directory.GetParent(path).FullName;

        }
        public async void ApplyAppSettings(AppSettings settings) {
            Settings = settings;

        }

    }


    
}
