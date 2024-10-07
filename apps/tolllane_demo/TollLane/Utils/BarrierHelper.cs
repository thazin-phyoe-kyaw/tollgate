
using IV.BarrierController;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TollLane.TollLane;

namespace TollLane.Utils {
    public static class BarrierHelper {
        public static BarrierConfig? CreateConfig() {

            if (AppState.Instance.TollLane == null)
                return null;


            BarrierControllerType controllerType;
            if(!Enum.TryParse(AppState.Instance.TollLane.BarrierType, out controllerType))
                controllerType = BarrierControllerType.Serial;

            var config = new BarrierConfig();
            config.ControllerType = controllerType;
            config.ComPortName = AppState.Instance.TollLane.BarrierCOMPort;
            config.Ip = AppState.Instance.TollLane.BarrierIp;
            config.Port = 60001;
            config.OpenRelayNo = AppState.Instance.TollLane.BarrierOpenRelayNo;
            config.CloseRelayNo = AppState.Instance.TollLane.BarrierCloseRelayNo;
            config.HidProductName = AppState.Instance.TollLane.BarrierHidProductName;
            config.UsbRelayId = AppState.Instance.TollLane.BarrierUsbRelayId;

            return config;
        }
    }
}
