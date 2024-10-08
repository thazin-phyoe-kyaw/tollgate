using CouchDB.Driver.Types;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.TGMSDataContext {
    [JsonObject("tolllanes")]
    public class TollLane: CouchDocument {
        public string _id { get; set; }
        public string CameraIp { get; set; }
        public int CameraPort { get; set; }
        public int CameraRtspPort { get; set; }
        public int CameraTcpPort { get; set; }
        public string CameraUserName { get; set; }
        public string CameraUrl { get; set; }
        public string CameraPwd { get; set; }
        public string LprCameraType { get; set; }
        public string ImageBaseDir { get; set; }
        public string Name { get; set; }
        public string Direction { get; set; }
        public string TollGateId { get; set; }
        public string TollGateName { get; set; }
        public int AlarmDuration { get; set; }
        public string LedIp { get; set; }
        public int Lines { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int LineHeight { get; set; }
        public int LEDMsgIdleTime { get; set; }
        public string DefaultLEDMsg { get; set; }
        public bool DisplayIdleMsg { get; set; }
        public string PriceLEDFormat { get; set; }
        public string SlipHeader1 { get; set; }
        public string SlipHeader2 { get; set; }
        public string SlipHeader3 { get; set; }
        public string SlipHeader4 { get; set; }
        public string SlipFooter { get; set; }
        public string AlarmIP { get; set; }
        public int AlarmPort { get; set; }
        public int AlarmRelayNo { get; set; }
        public int AlarmDurationSec { get; set; }
        public string LaneId { get; set; }
        public string FTPServerIP { get; set; }
        public string FTPServerUserName { get; set; }
        public string FTPServerPassword { get; set; }
        public string CurrentGateCode { get; set;}
        public string PreviousGateCode { get; set;}
        public string NextFirstGateCode { get; set; }
        public string NextSecondGateCode { get; set; }
        public string DirectionName { get; set; }
        public string TFICOMPort {get; set;}
        public string BarrierCOMPort { get; set; }
        public string WeightBridgeCOMPort { get; set; }
        public bool SearchWeightBridgeCOMPort { get; set; }
        public bool IsWeightLane { get; set; }
        public string BarrierIp { get; set; }
        public string BarrierType { get; set; }
        public int BarrierOpenRelayNo { get; set; }
        public int BarrierCloseRelayNo { get; set; }
        public string BarrierHidProductName { get; set; }
        public string BarrierUsbRelayId { get; set; }
    }
}
