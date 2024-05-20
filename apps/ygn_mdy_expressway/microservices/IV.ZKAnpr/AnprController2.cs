using IV.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace IV.ZKAnpr {
    public class AnprController2 : IDisposable {
        private bool disposedValue;

        private readonly System.Timers.Timer _heartBeatTimer = new System.Timers.Timer(1000);
        private readonly int _controlHandle = 0;

        private IntPtr _handle = IntPtr.Zero;
        private AlprSDK.DEVINFO _camera = new();
        private IntPtr _userData = IntPtr.Zero;
        private readonly Dictionary<byte, string> _colorDict = new() { { 0, "Black" }, { 20, "Green" }, { 30, "Blue" }, { 50, "Yellow" }, { 255, "White" } };

        private readonly string _ip;
        private ushort _port = 5000;
        private readonly int _deviceType = 96;

        private string _loginName = "admin";
        private string _loginPassword = "admin";
        private string _loginPasswordDgz = "123456";

        private int _playHandle = -1;
        private IntPtr _hVideoWnd;
        private bool _initLPRHandler;
        private bool _initCaptureHandler;

        private const int AlprSDK_MSG = 0x500;

        private Microsoft.Extensions.Logging.ILogger _logger;

        public bool IsConnected { get; private set; } = false;

        protected virtual void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                StopCamera();

                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        ~AnprController2() {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: false);
        }

        public void Dispose() {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        public AnprController2(string ip, int port, int deviceType = 96, int controlHandle = 0) {
            _ip = ip;
            _port = (ushort)port;
            _deviceType = deviceType;
            _controlHandle = controlHandle;

            var ret = AlprSDK.AlprSDK_Startup(IntPtr.Zero, AlprSDK_MSG);

            if (ret == 0) {
                _heartBeatTimer.Elapsed += HeartBeaTimer_Elapsed;
                //_heartBeatTimer.Stop();
            }
        }

        public void SetLogger(ILogger logger) {
            _logger = logger;
        }

        public event EventHandler HeartBeatErrorEvent;
        private int _invokingHeartBeatFunction;
        private void HeartBeaTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e) {
            if (0 == Interlocked.Exchange(ref _invokingHeartBeatFunction, 1)) {
                try {
                    if (IsConnected) {
                        var ret = AlprSDK.AlprSDK_SendHeartBeat(_controlHandle);
                        if (ret != 0) {
                            // heart beat error
                            Debug.WriteLine(ret);
                            if (ret == -997) //Device disconnected
                            {
                                Thread.Sleep(200);
                                CleanUpCamera();
                                OnHeartBeatErrorCallback(EventArgs.Empty);
                                IsConnected = false;
                                _logger?.LogInformation("Camera disconnected");
                            }
                        }
                    }
                    else {
                        var pingSender = new Ping();
                        var pingReply = pingSender.Send(_ip);
                        if (pingReply.Status == IPStatus.Success) {
                            Debug.WriteLine("ping ok, try to connect");
                            Thread.Sleep(500);
                            InternalInitialize();
                        }
                    }
                }
                catch (Exception ex) {
                    Debug.WriteLine(ex.Message);
                }
                finally {
                    Interlocked.Exchange(ref _invokingHeartBeatFunction, 0);
                }
            }
        }

        protected virtual void OnHeartBeatErrorCallback(EventArgs e) {
            EventHandler handler = HeartBeatErrorEvent;
            handler?.Invoke(this, e);
        }

        public void InitializeAsync(IntPtr hVideoWnd, bool initLPRHandler = true, bool initCaptureHandler = true) {
            Task.Run(() => Initialize(hVideoWnd, initLPRHandler, initCaptureHandler));
        }

        private AlprSDK.CarSpaceStateCallback _carSpaceStateCallback;
        private AlprSDK.RecogAllInfoCallback _recogAllInfoCallback;
        private AlprSDK.DeviceCaptureCallback _deviceCaptureCallback;

        public void Initialize(IntPtr hVideoWnd, bool initLPRHandler = true, bool initCaptureHandler = true) {
            _hVideoWnd = hVideoWnd;
            _initLPRHandler = initLPRHandler;
            _initCaptureHandler = initCaptureHandler;

            _heartBeatTimer.Start();
            InternalInitialize();
        }

        private void InternalInitialize() {
            _carSpaceStateCallback = new AlprSDK.CarSpaceStateCallback(this.CarSpaceCallback);
            _recogAllInfoCallback = new AlprSDK.RecogAllInfoCallback(this.RecogAllInfoCallback);
            _deviceCaptureCallback = new AlprSDK.DeviceCaptureCallback(this.CaptureJpgCallback);

            try {

                var deviceType = GetCameraType();
                if (deviceType == 2) {
                    _port = 80;
                    _camera.Init("IPC", _ip, _port, _loginName, _loginPasswordDgz, deviceType);//初始化
                }
                else {
                    _camera.Init("IPC", _ip, _port, _loginName, _loginPassword, deviceType);//初始化
                }
                //_camera.Init("IPC", _ip, _port, _loginName, _loginPassword, cameraType);

                int ret = 0;
                if (_camera.szIP != null) //SDKInitialize
                {
                    ret = AlprSDK.AlprSDK_InitHandle(_controlHandle, _hVideoWnd);
                }

                if (ret == 0) {
                    ret = AlprSDK.AlprSDK_SetConnectTimeout(_controlHandle, 10000);
                    _camera.szIP = _ip;
                    _camera.u16Port = 443;
                    _camera.szUser = _loginName;
                    _camera.szPwd = _loginPasswordDgz;
                    _camera.uUseP2PConn = 0;
                    _camera.lprDevType = (ushort)AlprSDK.ELPRDevType.LPR_DEV_GZ;//默认车牌相机
                    //m_Camera.lprDevType = (ushort)AlprSDK.ELPRDevType.LPR_DEV_GZ_CAR_SPACE;//车位相机
                    //_camera.lprDevType = (ushort)AlprSDK.ELPRDevType.LPR_DEV_GZ; //Default license plate camera
                    ret = AlprSDK.AlprSDK_ConnectDev(_controlHandle, ref _camera, AlprSDK.EAPIClientType.E_CLIENT_NORMAL);

                    if (ret == 0) {
                        if (_initLPRHandler) {
                            if ((ushort)AlprSDK.ELPRDevType.LPR_DEV_GZ_CAR_SPACE == _camera.lprDevType) {
                                ret = AlprSDK.AlprSDK_CreateCarSpaceTask(_controlHandle, _carSpaceStateCallback, _userData);
                            }
                            else {
                                ret = AlprSDK.AlprSDK_CreateRecogAllInfoTask(_controlHandle, _recogAllInfoCallback, _userData);
                            }
                        }

                        if (_initCaptureHandler) {
                            ret = AlprSDK.AlprSDK_CreateCaptureJpgCallback(_controlHandle, _deviceCaptureCallback);
                        }

                        if (_hVideoWnd != IntPtr.Zero)
                            _playHandle = AlprSDK.AlprSDK_StartVideo(_controlHandle);

                        IsConnected = true;
                        _logger?.LogInformation("Camera connected");
                        _heartBeatTimer.Start();
                    }
                    else {
                        AlprSDK.AlprSDK_DisConnectDev(_controlHandle);
                        AlprSDK.AlprSDK_UnInitHandle(_controlHandle);
                    }

                    if (_userData != IntPtr.Zero) {
                        Marshal.FreeHGlobal(_userData);
                    }

                    _userData = Marshal.StringToHGlobalAnsi(_camera.szIP);
                }

            }
            catch (Exception ex) {
                _logger?.LogError(ex, ex.Message);
            }
        }

        private void StopCamera() {
            _heartBeatTimer.Stop();

            IsConnected = false;
            System.Threading.Thread.Sleep(200);

            CleanUpCamera();
        }

        private void CleanUpCamera() {
            try {
                if (_hVideoWnd != IntPtr.Zero)
                    AlprSDK.AlprSDK_StopVideo(_controlHandle);

                AlprSDK.AlprSDK_DisConnectDev(_controlHandle);

                _playHandle = -1;
                if ((ushort)AlprSDK.ELPRDevType.LPR_DEV_GZ_CAR_SPACE == _camera.lprDevType) {
                    AlprSDK.AlprSDK_ClearCarSpaceTask(_controlHandle);
                }
                else {
                    AlprSDK.AlprSDK_ClearRecogAllInfoTask(_controlHandle);
                }

                AlprSDK.AlprSDK_UnInitHandle(_controlHandle);

                if (_userData != IntPtr.Zero) {
                    Marshal.FreeHGlobal(_userData);
                    _userData = IntPtr.Zero;
                }
            }
            catch (Exception ex) {
                _logger?.LogError(ex, ex.Message);
            }
        }

        private ushort GetCameraType() {
            if (_deviceType >= 0x60 && _deviceType <= 0x80)
                return 2;
            else if (_deviceType >= 0x0 && _deviceType < 0x60)
                return 1;
            else
                return 0;
        }

        #region NumberPlate
        private void RecogAllInfoCallback(ref AlprSDK.RECOG_ALL_INFO pRecogAllInfo, IntPtr pUserData) {
            string strSize = Marshal.SizeOf(typeof(AlprSDK.PLATERESULT)).ToString();
            try {
                var carInfoList = new List<CarInfo>();

                for (int i = 0; i < pRecogAllInfo.PlateInfo.nPlateNum; i++) {

                    var plate = pRecogAllInfo.PlateInfo.pPlate[i];

                    var carInfo = new CarInfo();

                    var utf8 = Encoding.UTF8;
                    //byte[] utf8Bytes = utf8.GetBytes(pRecogAllInfo.PlateInfo.pPlate[i].szLicense);
                    var carNumberPlate = utf8.GetString(plate.szLicense);
                    var numberPlate = "";
                    carInfo.AnprReading = carNumberPlate;
                    carNumberPlate = NumberPlateHelper.CleanupLPRC100PlateNumber2(carNumberPlate);
                    numberPlate = NumberPlateHelper.NumberPlate_Filter(carNumberPlate);
                    carInfo.NumberPlate = numberPlate;

                    _colorDict.TryGetValue(plate.plateColor, out string plateColor);

                    var r = plate.rect;
                    carInfo.Rectangle = new System.Drawing.Rectangle(r.left, r.right, r.right - r.left, r.bottom - r.top);
                    carInfo.PlateColor = plateColor;
                    carInfo.Confidence = plate.fConfidence;
                    carInfo.ProcessTime = pRecogAllInfo.PlateInfo.nProcessTime;

                    carInfoList.Add(carInfo);
                }
                if (carInfoList.Count > 0) {
                    var args = new RecogizedNumberPlateEventArgs(carInfoList);
                    OnRecogizedNumberPlateCallback(args);
                }
            }
            catch (Exception ex) {
                _logger?.LogError(ex, ex.Message);
            }
        }

        public event RecogizedNumberPlateEventHandler RecogizedNumberPlateEvent;
        protected virtual void OnRecogizedNumberPlateCallback(RecogizedNumberPlateEventArgs e) {
            RecogizedNumberPlateEventHandler handler = RecogizedNumberPlateEvent;
            handler?.Invoke(this, e);
        }
        #endregion

        #region Capture Jpg
        private void CaptureJpgCallback(IntPtr pBuf, ref int len) {
            byte[] bytes = new byte[len];
            Marshal.Copy(pBuf, bytes, 0, len);

            var args = new LPRCCaptureJpgEventArgs(bytes, "");
            OnCaptureJpgCallback(args);
        }

        public event LPRCCaptureJpgEventHandler LPRCCaptureJpgEvent;
        protected virtual void OnCaptureJpgCallback(LPRCCaptureJpgEventArgs e) {
            LPRCCaptureJpgEventHandler handler = LPRCCaptureJpgEvent;
            handler?.Invoke(this, e);
        }
        #endregion

        private void ServerFindCallback(int nDeviceType, string pDeviceName,
                   string pIP, IntPtr macAddr, ushort wPortWeb, ushort wPortListen, string pSubMask,
                   string pGateway, string pMultiAddr, string pDnsAddr, ushort wMultiPort,
                   int nChannelNum, int nFindCount, int dwDeviceID) {

            //if (pIP != null) {
            //    lisIP.Add(pIP);
            //    if (nDeviceType >= 0x60 && nDeviceType <= 0x80)
            //        dictionary.Add(pIP, 2);
            //    else if (nDeviceType >= 0x0 && nDeviceType < 0x60)
            //        dictionary.Add(pIP, 1);
            //    else
            //        dictionary.Add(pIP, 0);
            //}

        }

        private void CarSpaceCallback(ref AlprSDK.CAR_SPACE_INFO pCarSpaceInfo, IntPtr pUserData) {

        }

        public void CaptureImage() {
            var ret = AlprSDK.AlprSDK_CaptureJpg(_controlHandle);
            if (ret != 0) {
                //AlprSDK_CaptureJpg failed!
                //return;
            }
        }

        public void OpenBarrier() {
            var ret = AlprSDK.AlprSDK_OpenGate(_controlHandle);
            if (ret != 0) {
                //AlprSDK_OpenGate failed!
                //return;
            }
        }

        public void DisplayText(LedMessage ledMessage) {
            int ret;
            byte[] dataChars = new byte[128];
            byte[] pdata = new byte[128];

            string line1 = "";
            string line2 = "";
            string line3 = "";
            string line4 = "";

            int color1 = 1; //第一行数据颜色：0红，1绿。-- first row displays the color：0 red，1 green
            int color2 = 1;	//第二行数据颜色：0红，1绿。-- second row displays the color：0 red，1 green
            int color3 = 1; //第三行数据颜色：0红，1绿。-- third row displays the color：0 red，1 green
            int color4 = 0;	//第四行数据颜色：0红，1绿。-- fourth row displays the color：0 red，1 green

            if (ledMessage.LedLines.Count == 2) {
                line1 = ledMessage.LedLines[0].Text;
                color1 = ledMessage.LedLines[0].Color == LedTextColor.Green ? 1 : 0;

                line2 = ledMessage.LedLines[1].Text;
                color2 = ledMessage.LedLines[1].Color == LedTextColor.Green ? 1 : 0;
            }
            else if (ledMessage.LedLines.Count == 4) {
                line1 = ledMessage.LedLines[0].Text;
                color1 = ledMessage.LedLines[0].Color == LedTextColor.Green ? 1 : 0;

                line2 = ledMessage.LedLines[1].Text;
                color2 = ledMessage.LedLines[1].Color == LedTextColor.Green ? 1 : 0;

                line3 = ledMessage.LedLines[2].Text;
                color3 = ledMessage.LedLines[2].Color == LedTextColor.Green ? 1 : 0;

                line4 = ledMessage.LedLines[3].Text;
                color4 = ledMessage.LedLines[3].Color == LedTextColor.Green ? 1 : 0;
            }
            else {
                return;
            }

            int crc = 0;
            int i;

            string rawData1 = "熵基科技-ZKTeco";                     //第一行数据 -- first row displays the data 熵基科技东莞产业园
            string rawData2 = "车牌识别-License Plate Recognition";  //第二行数据 -- second row displays the data 自动识别
            string rawData3 = "粤BD95Q27-F95Q27";		            //第三行数据 -- third row displays the data 粤BD95Q27
            string rawData4 = "欢迎下次光临-See you next time";	    //第四行数据 -- fourth row displays the data 欢迎下次光临
            byte[] HexStr1 = Encoding.Default.GetBytes(line1);
            byte[] HexStr2 = Encoding.Default.GetBytes(line2);
            byte[] HexStr3 = Encoding.Default.GetBytes(line3);
            byte[] HexStr4 = Encoding.Default.GetBytes(line4);

            int dispalyLen = 2;
            if (ledMessage.LedLines.Count == 2) {
                dispalyLen = HexStrToHexArrayTwoLine(color1, color2, HexStr1, HexStr2, dataChars);//Used for LED two-line screen device
            }
            else if (ledMessage.LedLines.Count == 4) {
                dispalyLen = HexStrToHexArrayFourLine(color1, color2, color3, color4, HexStr1, HexStr2, HexStr3, HexStr4, dataChars);//Used for LED four-line screen device
            }

            for (i = 0; i < dispalyLen; i++) {
                pdata[i] = dataChars[i];//(byte)(0xFF & Int16.Parse(rawData.Substring(i * 2, i * 2 + 2)));//(byte)rawData[i];
            }

            crc = getCRC(pdata, 1, dispalyLen);
            pdata[i] = (byte)(0xff & crc);
            pdata[i + 1] = (byte)(0xff & (crc >> 8));
            dispalyLen += 2;

            ret = AlprSDK.AlprSDK_CommTransparentTransfer(_controlHandle, pdata, dispalyLen);
            if (ret != 0) {
                //AlprSDK_CommTransparentTransfer failed!
                //return;
            }
        }

        private int getCRC(byte[] buf, int startlen, int nLength) {
            int[] table = {
                0x0000, 0xC0C1, 0xC181, 0x0140, 0xC301, 0x03C0, 0x0280, 0xC241,
                0xC601, 0x06C0, 0x0780, 0xC741, 0x0500, 0xC5C1, 0xC481, 0x0440,
                0xCC01, 0x0CC0, 0x0D80, 0xCD41, 0x0F00, 0xCFC1, 0xCE81, 0x0E40,
                0x0A00, 0xCAC1, 0xCB81, 0x0B40, 0xC901, 0x09C0, 0x0880, 0xC841,
                0xD801, 0x18C0, 0x1980, 0xD941, 0x1B00, 0xDBC1, 0xDA81, 0x1A40,
                0x1E00, 0xDEC1, 0xDF81, 0x1F40, 0xDD01, 0x1DC0, 0x1C80, 0xDC41,
                0x1400, 0xD4C1, 0xD581, 0x1540, 0xD701, 0x17C0, 0x1680, 0xD641,
                0xD201, 0x12C0, 0x1380, 0xD341, 0x1100, 0xD1C1, 0xD081, 0x1040,
                0xF001, 0x30C0, 0x3180, 0xF141, 0x3300, 0xF3C1, 0xF281, 0x3240,
                0x3600, 0xF6C1, 0xF781, 0x3740, 0xF501, 0x35C0, 0x3480, 0xF441,
                0x3C00, 0xFCC1, 0xFD81, 0x3D40, 0xFF01, 0x3FC0, 0x3E80, 0xFE41,
                0xFA01, 0x3AC0, 0x3B80, 0xFB41, 0x3900, 0xF9C1, 0xF881, 0x3840,
                0x2800, 0xE8C1, 0xE981, 0x2940, 0xEB01, 0x2BC0, 0x2A80, 0xEA41,
                0xEE01, 0x2EC0, 0x2F80, 0xEF41, 0x2D00, 0xEDC1, 0xEC81, 0x2C40,
                0xE401, 0x24C0, 0x2580, 0xE541, 0x2700, 0xE7C1, 0xE681, 0x2640,
                0x2200, 0xE2C1, 0xE381, 0x2340, 0xE101, 0x21C0, 0x2080, 0xE041,
                0xA001, 0x60C0, 0x6180, 0xA141, 0x6300, 0xA3C1, 0xA281, 0x6240,
                0x6600, 0xA6C1, 0xA781, 0x6740, 0xA501, 0x65C0, 0x6480, 0xA441,
                0x6C00, 0xACC1, 0xAD81, 0x6D40, 0xAF01, 0x6FC0, 0x6E80, 0xAE41,
                0xAA01, 0x6AC0, 0x6B80, 0xAB41, 0x6900, 0xA9C1, 0xA881, 0x6840,
                0x7800, 0xB8C1, 0xB981, 0x7940, 0xBB01, 0x7BC0, 0x7A80, 0xBA41,
                0xBE01, 0x7EC0, 0x7F80, 0xBF41, 0x7D00, 0xBDC1, 0xBC81, 0x7C40,
                0xB401, 0x74C0, 0x7580, 0xB541, 0x7700, 0xB7C1, 0xB681, 0x7640,
                0x7200, 0xB2C1, 0xB381, 0x7340, 0xB101, 0x71C0, 0x7080, 0xB041,
                0x5000, 0x90C1, 0x9181, 0x5140, 0x9301, 0x53C0, 0x5280, 0x9241,
                0x9601, 0x56C0, 0x5780, 0x9741, 0x5500, 0x95C1, 0x9481, 0x5440,
                0x9C01, 0x5CC0, 0x5D80, 0x9D41, 0x5F00, 0x9FC1, 0x9E81, 0x5E40,
                0x5A00, 0x9AC1, 0x9B81, 0x5B40, 0x9901, 0x59C0, 0x5880, 0x9841,
                0x8801, 0x48C0, 0x4980, 0x8941, 0x4B00, 0x8BC1, 0x8A81, 0x4A40,
                0x4E00, 0x8EC1, 0x8F81, 0x4F40, 0x8D01, 0x4DC0, 0x4C80, 0x8C41,
                0x4400, 0x84C1, 0x8581, 0x4540, 0x8701, 0x47C0, 0x4680, 0x8641,
                0x8201, 0x42C0, 0x4380, 0x8341, 0x4100, 0x81C1, 0x8081, 0x4040
            };

            if (nLength < 1)
                return 0xffff;

            int crc = 0x0000;

            for (int i = startlen; i < nLength; i++) {
                crc = (crc >> 8) ^ table[(crc ^ buf[i]) & 0xff];
            }

            return crc;
        }

        public int HexStrToHexArrayTwoLine(int color1, int color2, byte[] HexStr1, byte[] HexStr2, byte[] HexArray) {
            byte[] data = new byte[128];
            int len = 0;
            int i = 0;

            data[0] = 0xAA;						//包头标志：AA   -- Package head mark：AA
            data[1] = 0x42;						//设备地址:42    -- Device address:42
            data[2] = 0x00;						//流水号2字节    -- serial number: 00
            data[3] = 0x00;
            data[4] = 0xAE;                     //命令类型：AE   -- Type the command：AE
            data[5] = 0x10;                     //总数据长度，双字节  -- total data length，double bytes
            data[6] = 0x00;

            //第一行数据
            data[7] = 0x23;//显示屏第一行命令字  -- The first row of command words
            data[8] = (byte)(HexStr1.Length + 1);       //第一行数据内容长度，双字节 -- The length of the first row, double bytes
            data[9] = 0x00;
            if (color1 == 0) data[10] = 0x00;
            else if (color1 == 1) data[10] = 0x01;    //第一行颜色   -- The first row the color
            len = 11;

            if (HexStr1 != null) {
                for (i = 0; i < (byte)HexStr1.Length; i++) //第一行内容数据   -- The first row data
                {
                    data[len + i] = HexStr1[i];
                }
            }
            len = len + i;

            //第二行数据
            data[len] = 0x24;//显示屏第二行命令字  -- The second row of command words
            data[len + 1] = (byte)(HexStr2.Length + 1);     //第二行数据内容长度，双字节 -- The length of the second row, double bytes
            data[len + 2] = 0x00;
            if (color2 == 0) data[len + 3] = 0x00;
            else if (color2 == 1) data[len + 3] = 0x01;     //第二行颜色   -- The second row the color
            len = len + 4;
            if (HexStr2 != null) {
                int k = 0;
                for (k = 0; k < (byte)HexStr2.Length; k++)  //第二行内容数据   -- The second row data
                {
                    data[len + k] = HexStr2[k];
                }
                len = len + k;
            }
            data[5] = (byte)(len - 7);//总数据长度  -- total data length

            for (int j = 0; j < len; j++) {
                HexArray[j] = data[j];
            }
            return len;
        }

        int HexStrToHexArrayFourLine(int color1, int color2, int color3, int color4, byte[] HexStr1, byte[] HexStr2, byte[] HexStr3, byte[] HexStr4, byte[] HexArray) {
            byte[] data = new byte[128];
            int len = 0;
            int i = 0;

            data[0] = 0xAA;						//包头标志：AA   -- Package head mark：AA
            data[1] = 0x43;						//设备地址:43    -- Device address:43
            data[2] = 0x00;						//流水号2字节    -- serial number: 00
            data[3] = 0x00;
            data[4] = 0xAE;                     //命令类型：AE   -- Type the command：AE
            data[5] = 0x10;                     //总数据长度，双字节  -- total data length，double bytes
            data[6] = 0x00;

            //第一行数据
            data[7] = 0x23;//显示屏第一行命令字  -- The first row of command words
            data[8] = (byte)(HexStr1.Length + 1);       //第一行数据内容长度，双字节 -- The length of the first row, double bytes
            data[9] = 0x00;
            if (color1 == 0) data[10] = 0x00;
            else if (color1 == 1) data[10] = 0x01;    //第一行颜色   -- The first row the color
            len = 11;

            if (HexStr1 != null) {
                for (i = 0; i < (byte)HexStr1.Length; i++) //第一行内容数据   -- The first row data
                {
                    data[len + i] = HexStr1[i];
                }
            }
            len = len + i;

            //第二行数据
            data[len] = 0x24;//显示屏第二行命令字  -- The second row of command words
            data[len + 1] = (byte)(HexStr2.Length + 1);     //第二行数据内容长度，双字节 -- The length of the second row, double bytes
            data[len + 2] = 0x00;
            if (color2 == 0) data[len + 3] = 0x00;
            else if (color2 == 1) data[len + 3] = 0x01;    //第二行颜色   -- The second row the color
            len = len + 4;
            if (HexStr2 != null) {
                int k = 0;
                for (k = 0; k < (byte)HexStr2.Length; k++)  //第二行内容数据   -- The second row data
                {
                    data[len + k] = HexStr2[k];
                }
                len = len + k;
            }

            //第三行数据
            data[len] = 0x25; //显示屏第三行命令字  -- The third row of command words
            data[len + 1] = (byte)(HexStr3.Length + 1);     //第三行数据内容长度，双字节 -- The length of the third row, double bytes
            data[len + 2] = 0x00;
            if (color3 == 0) data[len + 3] = 0x00;
            else if (color3 == 1) data[len + 3] = 0x01;     //第三行颜色   -- The third row the color
            len = len + 4;
            if (HexStr3 != null) {
                int n = 0;
                for (n = 0; n < (byte)HexStr3.Length; n++) //第三行内容数据   -- The third row data
                {
                    data[len + n] = HexStr3[n];
                }
                len = len + n;
            }

            //第四行数据
            data[len] = 0x26; //显示屏第四行命令字  -- The fourth row of command words
            data[len + 1] = (byte)(HexStr4.Length + 1);     //第四行数据内容长度，双字节 -- The length of the fourth row, double bytes
            data[len + 2] = 0x00;
            if (color4 == 0) data[len + 3] = 0x00;
            else if (color4 == 1) data[len + 3] = 0x01;     //第四行颜色   -- The fourth row the color
            len = len + 4;
            if (HexStr4 != null) {
                int m = 0;
                for (m = 0; m < (byte)HexStr4.Length; m++)  //第四行内容数据   -- The fourth row data
                {
                    data[len + m] = HexStr4[m];
                }
                len = len + m;
            }
            data[5] = (byte)(len - 7);//总数据长度  -- total data length

            for (int j = 0; j < len; j++) {
                HexArray[j] = data[j];
            }
            return len;
        }
    }
}
