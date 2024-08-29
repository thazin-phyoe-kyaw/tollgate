using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IV.TGMSDataContext;
using TollLane.TollLane;
using TollLane.TollLane.LprCameras;
using System.Security.Permissions;
using System.Security.RightsManagement;

namespace TollLane.TollLane {
    internal class AppState {
        private static readonly Lazy<AppState> _lazy = new Lazy<AppState>(() => new AppState(Thread.CurrentThread.ManagedThreadId));
        public static AppState Instance => _lazy.Value;

        public AppSettings Settings { get; private set; }
        public IV.TGMSDataContext.TollLane? TollLane { get; private set; }


        public LprCameraType lprCameraType;
        public Users User { get; private set; }


        public string CameraIp => TollLane.CameraIp;
        public int CameraPort => TollLane.CameraPort;
        public string ImageBaseDir => TollLane.ImageBaseDir;
        public string CameraUrl => TollLane.CameraUrl;
        public string Resolution => Settings.Resolution;
        public int DisplayIdelSec => Settings.DisplayIdelSec;

        public int AlarmDuration => TollLane.AlarmDuration;
        public string LedIp => TollLane.LedIp;
        public int Lines => TollLane.Lines;
        public int Width => TollLane.Width;
        public int Height => TollLane.Height;
        public int LineHeight => TollLane.LineHeight;
        public int LEDMsgIdleTime => TollLane.LEDMsgIdleTime;
        public bool DisplayIdleMsg => TollLane.DisplayIdleMsg;
        public string PriceLEDFormat => TollLane.PriceLEDFormat;
        public string DefaultLEDMsg => TollLane.DefaultLEDMsg;
        public string SlipHeader1 => TollLane.SlipHeader1;
        public string SlipHeader2 => TollLane.SlipHeader2;
        public string SlipHeader3 => TollLane.SlipHeader3;
        public string SlipHeader4 => TollLane.SlipHeader4;
        public string SlipFooter => TollLane.SlipFooter;
        public string AlarmIP => TollLane.AlarmIP;
        public int AlarmPort => TollLane.AlarmPort;
        public int AlarmRelayNo => TollLane.AlarmRelayNo;
        public int AlarmDurationSec => TollLane.AlarmDurationSec;
        public string LaneId => TollLane.LaneId;
        public string TollLaneId =>TollLane.Id;
        public string DirecitonName => TollLane.DirectionName;
        public string APPType => Settings.APPType;
        public string GateCode => Settings.GateCode;
        public string TLaneId => Settings.TollLaneId;
        public string GateId=>Settings.GateId;
        public string PreviousGate => TollLane.PreviousGateCode;
        public string NextFirstGate => TollLane.NextFirstGateCode;
        public string NextSecondGate => TollLane.NextSecondGateCode;
      

        public string FTPServerIP => TollLane.FTPServerIP;
        public string FTPServerUserName => TollLane.FTPServerUserName;
        public string FTPServerPassword => TollLane.FTPServerPassword;
        public string TFIType =>Settings.TFIType;
        public Size Size => new(Width, Height);
        public int ScreenColor { get; set; } = 1;


        public LprCameraType LprCameraType => (LprCameraType)Enum.Parse(typeof(LprCameraType), TollLane.LprCameraType, true);
        public int InitializedBy { get; }
        public string AppRootPath { get; private set; }
        public string TimeFormat => "dd/MM/yy hh:mm:ss tt";
        public string TimeSlipFormat => "dd/MM/yy hh:mm:ss";
        public string Dateformat => "yyMMdd";
        public string TimeOnlyFormat => "HHmmss";

        public bool TapSound { get; internal set; }

        private AppState(int initializedBy) {
            InitializedBy = initializedBy;

            var path = AppDomain.CurrentDomain.BaseDirectory;
            AppRootPath = Directory.GetParent(path).FullName;

        }

        public async void ApplyAppSettings(AppSettings settings) {
            Settings = settings;

            //Enum.TryParse(_settings?.LprCameraType, true, out lprCameraType);
            await using var context = TollLaneContext.Create(AppState.Instance.Settings.DBUrl, AppState.Instance.Settings.DBUserName, AppState.Instance.Settings.DBPwd);
            var tollLane = context.TollLanes.FirstOrDefault(tl => tl._id == Settings.TollLaneId);
            if (tollLane != null) {
                TollLane = tollLane;
            }
            //var user = context.Users.FirstOrDefault();
            //if (user != null) {
            //    User = user;
            //}

        }

        public void SetUser(Users user) {
            User = user;
        }
    }

}
