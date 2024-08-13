using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetworkMonitor {
    public partial class NetworkDevice : UserControl {
        public string Id { get; private set; }

        private TimeSpan _statusTime;
        private TimeSpan _checkTime;
        private string _status = "Dead";
        public NetworkDevice(string id) {
            InitializeComponent();
            Id = id;
        }

        public void UpdateDeviceInfo(string name, string ip, string deviceType, Bitmap deviceThumbnail) {
            labelName.Text = name;
            labelIP.Text = ip;
            pictureBoxThumbnail.Image = deviceThumbnail;
        }

        public void UpdateDeviceStatus(TimeSpan statusTime, TimeSpan checkTime, string status) {
            _statusTime = statusTime;
            _checkTime = checkTime;
            _status = status;

            if(_checkTime > new TimeSpan(0,2,0)) {
                _status = "Dead";
            }

            if (this.InvokeRequired) {
                this.Invoke(new Action(() => {
                    UpdateUI(_status);
                }));
            }
            else {
                UpdateUI(_status);
            }
        }

        private void UpdateUI(string status) {
            if (status == "Dead") {
                circularLabel1.BackColor = Color.Red;
            }
            else {
                circularLabel1.BackColor = Color.Green;
            }

            labelStatusTime.Text = _statusTime.ToString(@"d\.hh\:mm\:ss");
            labelCheckTime.Text = _checkTime.ToString(@"hh\:mm\:ss");
        }
    }
}
