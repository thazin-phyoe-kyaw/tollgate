using CouchDB.Driver;
using IV.TGMSDataContext;
using System.Diagnostics;
using System.Drawing;
using System.Runtime;

namespace NetworkMonitor {
    public partial class MainForm : Form {

        private CouchClient _couchDbClient;
        private List<Device> _devices;
        private readonly AppSettings _appSettings;
        private readonly Bitmap[] _bitmaps = new Bitmap[4];
        private System.Windows.Forms.Timer _dataRefreshTimer = new System.Windows.Forms.Timer();


        public MainForm(AppSettings appSettings) {
            _appSettings = appSettings;

            InitializeComponent();

            var credential = _appSettings.DbCredential.Split(':');
            _couchDbClient = new CouchClient(_appSettings.DbServerUrl, builder => {
                builder.UseCookieAuthentication(credential[0], credential[1]);
            });
        }

        private void InitializeNetworkDevices() {
            string spriteSheetPath = "spritesheet.png"; // Update this with the actual path to your sprite sheet
            Bitmap spriteSheet = new Bitmap(spriteSheetPath);

            int spriteWidth = 64;
            int spriteHeight = 64;
            for (int i = 0; i < 4; i++) {
                _bitmaps[i] = spriteSheet.Clone(new Rectangle(i * spriteWidth, 0, spriteWidth, spriteHeight), spriteSheet.PixelFormat);
            }


            _devices = _couchDbClient.GetDatabase<Device>().Where(d => d.tollGateCode == _appSettings.TollGateCode && d.active).ToList();

            foreach (var device in _devices) {
                var networkDevice = new NetworkDevice(device._id);
                var thumbnail = GetDeviceThumbnail(device.type);
                networkDevice.UpdateDeviceInfo(device.name, device.ip, device.type, thumbnail);
                flowLayoutPanelDevices.Controls.Add(networkDevice);
            }

            _dataRefreshTimer.Interval = 1000 * 15;
            _dataRefreshTimer.Tick += DataRefreshTimer_Tick;
            _dataRefreshTimer.Start();
        }

        private void DataRefreshTimer_Tick(object? sender, EventArgs e) {
            UpdateDeviceStatus();
        }

        private void UpdateDeviceStatus() {
            try {
                var devices = _couchDbClient.GetDatabase<Device>().Where(d => d.tollGateCode == _appSettings.TollGateCode && d.active).ToDictionary(d => d._id, d => d);

                foreach (Control control in flowLayoutPanelDevices.Controls) {
                    var networkDevice = (control as NetworkDevice);
                    if (networkDevice != null) {
                        if (devices.ContainsKey(networkDevice.Id)) {
                            var d = devices[networkDevice.Id];
                            networkDevice.UpdateDeviceStatus(DateTime.Now - d.statusStartTime, DateTime.Now - d.lastChecked, d.status);
                        }

                    }
                }

            }
            catch (Exception ex) {
                Debug.WriteLine(ex);
            }
        }

        private void MainForm_Load(object sender, EventArgs e) {
            InitializeNetworkDevices();
        }

        private Bitmap GetDeviceThumbnail(string deviceType) {
            switch (deviceType) {
                case "Server":
                    return _bitmaps[0];
                case "PC":
                    return _bitmaps[1];
                case "Anpr":
                    return _bitmaps[2];
                case "Barrier":
                    return _bitmaps[3];
                default:
                    return _bitmaps[1];
            }
        }
    }
}
