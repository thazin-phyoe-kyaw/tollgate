using System.Diagnostics;
using System.Runtime.InteropServices;
using static IV.DahuaAnpr.AnprSDK;

namespace IV.DahuaAnpr {
    public class AnprController : IDisposable {
        private long _id;
        private string _ip;
        private int _tcpPort;
        private string _username;
        private string _password;
        private long _lLoginID = 0;

        public bool Initialized => _lLoginID != 0;

        public AnprController(string ip, int port, string userName, string password) {
            _id = Random.Shared.NextInt64();
            _ip = ip;
            _tcpPort = port;
            _username = userName;
            _password = password;
        }

        public void Dispose() {
            CLIENT_Logout(_lLoginID);
        }

        public bool Initialize() {
            try {
                var result = CLIENT_Init(OnDisconnect, _id);

                var stLogPrintInfo = new LOG_SET_PRINT_INFO();
                stLogPrintInfo.dwSize = (uint)Marshal.SizeOf(stLogPrintInfo);
                result = CLIENT_LogOpen(ref stLogPrintInfo);
                result = CLIENT_SetAutoReconnect(OnReconnect, _id);

                var netParam = new NET_PARAM();
                netParam.nGetConnInfoTime = 3000;
                netParam.nPicBufSize = 5 * 1024 * 1024; // set picture buffer: 5M
                CLIENT_SetNetworkParam(ref netParam);

                var stInparam = new NET_IN_LOGIN_WITH_HIGHLEVEL_SECURITY();
                stInparam.dwSize = (uint)Marshal.SizeOf(stInparam);
                stInparam.szIP = _ip;
                stInparam.szPassword = _password;
                stInparam.szUserName = _username;
                stInparam.nPort = _tcpPort;
                stInparam.emSpecCap = EM_LOGIN_SPAC_CAP_TYPE.EM_LOGIN_SPEC_CAP_TCP;

                var stOutparam = new NET_OUT_LOGIN_WITH_HIGHLEVEL_SECURITY();
                stOutparam.dwSize = (uint)Marshal.SizeOf(stOutparam);

                _lLoginID = CLIENT_LoginWithHighLevelSecurity(ref stInparam, ref stOutparam);
                if (_lLoginID == 0) {
                    var error = CLIENT_GetLastError();
                }
                else {
                    //IntPtr reserved = IntPtr.Zero;
                    //var ret = CLIENT_RealLoadPictureEx(_lLoginID, 1, AnprSDKConsts.EVENT_IVS_ALL, true, OnAnalyzerData, _id, reserved);
                    //if (ret == 0) {
                    //    var error = CLIENT_GetLastError();
                    //}
                }
                return _lLoginID != 0;
            }
            catch (Exception ex) {
                return false;
            }
        }

        public bool StartPlateReading() {
            return true;
        }

        public bool SopPlateReading() {
            return true;
        }

        public bool DisplayText(params string[] texts) {
            if (_lLoginID == 0) return false;
            if (texts == null || texts.Length < 4) return false;

            var stuIn = new NET_IN_SET_PARK_CONTROL_INFO();
            stuIn.dwSize = (uint)Marshal.SizeOf(stuIn);
            stuIn.stuScreenShowInfo = new NET_SCREEN_SHOW_INFO[16];

            stuIn.nScreenShowInfoNum = 4;

            DisplayLEDLine(stuIn, 0, texts[0]);
            DisplayLEDLine(stuIn, 1, texts[1], EM_SCREEN_TEXT_COLOR.EM_SCREEN_TEXT_COLOR_YELLOW);
            DisplayLEDLine(stuIn, 2, texts[2], EM_SCREEN_TEXT_COLOR.EM_SCREEN_TEXT_COLOR_RED);
            DisplayLEDLine(stuIn, 3, texts[3]);

            stuIn.nBroadcastInfoNum = 0;

            var stuOut = new NET_OUT_SET_PARK_CONTROL_INFO();
            stuOut.dwSize = (uint)Marshal.SizeOf(stuOut);

            IntPtr pStuIn = Marshal.AllocHGlobal((int)stuIn.dwSize);
            IntPtr pStuOut = Marshal.AllocHGlobal((int)stuOut.dwSize);

            try {
                Marshal.StructureToPtr(stuIn, pStuIn, false);
                Marshal.StructureToPtr(stuOut, pStuOut, false);

                var bRet = CLIENT_ControlDeviceEx(_lLoginID, CtrlType.DH_CTRL_SET_PARK_CONTROL_INFO, pStuIn, pStuOut, 3000);
                if (!bRet) {
                    var error = CLIENT_GetLastError();
                }
                return bRet;
            }
            catch(Exception ex) {

            }
            finally {
                Marshal.FreeHGlobal(pStuIn);
                Marshal.FreeHGlobal(pStuOut);
            }

            return false;
        }

        private void DisplayLEDLine(NET_IN_SET_PARK_CONTROL_INFO ctrlInfo, uint lineNo, string text, EM_SCREEN_TEXT_COLOR emTextColor = EM_SCREEN_TEXT_COLOR.EM_SCREEN_TEXT_COLOR_GREEN) {
            
            if (string.IsNullOrWhiteSpace(text)) text = "";

            var emTextType = EM_SCREEN_TEXT_TYPE.EM_SCREEN_TEXT_TYPE_ORDINARY;

            // if text starts with @@, remaining is time format
            // @@DATE - show date
            // @@TIME - show time
            // @@DATETIME - show date & time

            if (text.StartsWith("@@")) {
                emTextType = EM_SCREEN_TEXT_TYPE.EM_SCREEN_TEXT_TYPE_LOCAL_TIME;
                text = text.Substring(2);
                if (text == "DATE") {
                    text = "%Y-%M-%D";
                }
                else if (text == "TIME") {
                    text = "%H:%m:%S";
                }
                //else if (text == "DATETME" || string.IsNullOrWhiteSpace(text)){
                //    text = "%Y-%M-%D %H:%m:%S";
                //}
                else {
                    text = "%Y-%M-%D %H:%m:%S";
                }
            }

            ctrlInfo.stuScreenShowInfo[lineNo].nScreenNo = lineNo;
            ctrlInfo.stuScreenShowInfo[lineNo].emTextType = emTextType;
            ctrlInfo.stuScreenShowInfo[lineNo].emTextColor = emTextColor; ;
            ctrlInfo.stuScreenShowInfo[lineNo].emTextRollMode = EM_SCREEN_TEXT_ROLL_MODE.EM_SCREEN_TEXT_ROLL_MODE_NO;
            ctrlInfo.stuScreenShowInfo[lineNo].nRollSpeed = 1;
            ctrlInfo.stuScreenShowInfo[lineNo].szText = text;
        }

        public bool OpenBarrier(string plateNumber = "") {
            if (_lLoginID == 0) return false;

            var stuOpenStrobe = new NET_CTRL_OPEN_STROBE();
            stuOpenStrobe.dwSize = (uint)Marshal.SizeOf(stuOpenStrobe);
            stuOpenStrobe.nChannelId = 0;
            stuOpenStrobe.szPlateNumber = plateNumber;//.ToCharArray();
            //stuOpenStrobe.emOpenType = EM_OPEN_STROBE_TYPE.EM_OPEN_STROBE_TYPE_NORMAL;

            IntPtr pStuOpenStrobe = Marshal.AllocHGlobal(Marshal.SizeOf(stuOpenStrobe));
            try {
                Marshal.StructureToPtr(stuOpenStrobe, pStuOpenStrobe, false);
                var bRet = CLIENT_ControlDeviceEx(_lLoginID, CtrlType.DH_CTRL_OPEN_STROBE, pStuOpenStrobe);
                if (!bRet) {
                    var error = CLIENT_GetLastError();
                }
                return bRet;
            }
            catch(Exception ex) {

            }
            finally {
                Marshal.FreeHGlobal(pStuOpenStrobe);
            }
            return false;
        }

        public bool CloseBarrier() {
            if (_lLoginID == 0) return false;

            var stuCloseStrobe = new NET_CTRL_CLOSE_STROBE();
            stuCloseStrobe.dwSize = (uint)Marshal.SizeOf(stuCloseStrobe);

            IntPtr pStuCloseStrobe = Marshal.AllocHGlobal(Marshal.SizeOf(stuCloseStrobe));
            try {
                Marshal.StructureToPtr(stuCloseStrobe, pStuCloseStrobe , false);
                var bRet = CLIENT_ControlDeviceEx(_lLoginID, CtrlType.DH_CTRL_OPEN_STROBE, pStuCloseStrobe);
                if (!bRet) {
                    var error = CLIENT_GetLastError();
                }
                return bRet;
            }
            catch(Exception ex) {

            }
            finally {
                Marshal.FreeHGlobal(pStuCloseStrobe);
            }
            return false;
        }

        private void OnDisconnect(long lLoginID, string pchDVRIP, int nDVRPort, long dwUser) {
            Debug.WriteLine("Disconnected");
        }

        private void OnReconnect(long lLoginID, string pchDVRIP, int nDVRPort, long dwUser) {
            Debug.WriteLine("Reconnected");
        }

        //private int OnAnalyzerData(long lAnalyzerHandle, uint dwAlarmType, IntPtr pAlarmInfo, ref byte[] pBuffer, 
        //    uint dwBufSize, ulong dwUser, int nSequence, IntPtr reserved) {

        //}
    }
}