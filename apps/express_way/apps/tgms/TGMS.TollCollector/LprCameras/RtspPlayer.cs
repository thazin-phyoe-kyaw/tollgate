using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibVLCSharp.Shared;

namespace TGMS.TollCollector.LprCameras {
    internal class RtspPlayer : CameraPlayer {
        private LibVLC _libVLC;
        private Media _media;
        private MediaPlayer _mediaPlayer;

        public RtspPlayer(string url, IntPtr hWnd) : base(url, hWnd) {
        }

        public override void Dispose() {
            _mediaPlayer.Stop();

            _libVLC.Dispose();
            _media.Dispose();
            _mediaPlayer.Dispose();
        }

        public override void Start() {
            _libVLC = new LibVLC(enableDebugLogs: true);
            _media = new Media(_libVLC, new Uri(_url));
            _media.AddOption(new MediaConfiguration());
            _mediaPlayer = new MediaPlayer(_media);
            _mediaPlayer.Hwnd = _hWnd;
            _mediaPlayer.Play();
        }
    }
}
