using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.LprCameras {
    internal static class LprCameraBuilder {
        public static ICameraPlayer? Build(LprCameraType playerType, string url, IntPtr hWnd) {
            ICameraPlayer? player = null;
            if (playerType == LprCameraType.Rtsp) {
                player = new RtspPlayer(url, hWnd);
            }
            else if (playerType == LprCameraType.ZK) {
                player = new ZkPlayer(url, hWnd);
            }
            else if (playerType == LprCameraType.Dahua) {
                player = new RtspPlayer(url, hWnd);
            }
            return player;
        }

    }
}
