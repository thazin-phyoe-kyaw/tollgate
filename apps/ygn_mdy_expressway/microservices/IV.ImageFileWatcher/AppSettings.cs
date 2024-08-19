using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.ImageFileWatcher {
    internal class AppSettings {
        public string ImageBaseDir { get; set; }
        public string FTPServerIP { get; set; }
        public string FTPServerUserName { get; set; }
        public string FTPServerPassword { get; set; }
    }
}
