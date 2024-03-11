using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.LprCameras {
    internal interface ICameraPlayer : IDisposable {
        void Start();
    }

    internal abstract class CameraPlayer : ICameraPlayer {
        protected string _url;
        protected IntPtr _hWnd;

        protected CameraPlayer(string url, IntPtr hWnd) {
            _url = url;
            _hWnd = hWnd;
        }

        public abstract void Dispose();
        public abstract void Start();
    }
}
