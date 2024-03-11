using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static IV.DahuaAnpr.AnprSDKConsts;

namespace IV.DahuaAnpr
{
    public static class AnprSDK
    {
        public delegate void fSDKLogCallBack(string szLogBuffer, uint nLogSize, long dwUser);
        public delegate void fDisConnectCallback(long lLoginID, string pchDVRIP, int nDVRPort, long dwUser);
        public delegate void fHaveReConnectCallback(long lLoginID, string pchDVRIP, int nDVRPort, long dwUser);
        public delegate int fAnalyzerDataCallBack(long lAnalyzerHandle, uint dwAlarmType, IntPtr pAlarmInfo, ref byte[]pBuffer, uint dwBufSize, ulong dwUser, int nSequence, IntPtr reserved);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct LOG_SET_PRINT_INFO
        {
            public uint dwSize;
            public bool bSetFilePath;                  // reset log path
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_LOG_PATH_LEN)]
            public string szLogFilePath;               // log path(default"./sdk_log/sdk_log.log")
            public bool bSetFileSize;                  // reset log size
            public uint nFileSize;                     // each log file size(default size 10240), unit:KB
            public bool bSetFileNum;                   // reset log file number
            public uint nFileNum;                      // log file quantity(default size 10)
            public bool bSetPrintStrategy;             // reset log print strategy
            public uint nPrintStrategy;                // log out strategy, 0: output to file(defualt); 1:output to window
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] byReserved;				   // Byte alignment
	        public fSDKLogCallBack?	cbSDKLogCallBack;  // log callback, (default NULL)
	        public long dwUser;                        // UserData
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_DEVICEINFO_Ex
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=DH_SERIALNO_LEN)]
            public byte[]              sSerialNumber;              	       // serial number
            public int	               nAlarmInPortNum;                    // count of DVR alarm input
            public int	               nAlarmOutPortNum;                   // count of DVR alarm output
            public int	               nDiskNum;                           // number of DVR disk
            public int	               nDVRType;                           // DVR type, refer to NET_DEVICE_TYPE
            public int                 nChanNum;                           // number of DVR channel
            public byte                byLimitLoginTime;                   // Online Timeout, Not Limited Access to 0, not 0 Minutes Limit Said
            public byte                byLeftLogTimes;                     // When login failed due to password error, notice user via this parameter, remaining login times, is 0 means this parameter is invalid
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=2)]
            public byte[]              bReserved;                          // keep bytes, bytes aligned
            public int                 nLockLeftTime;                      // when log in failed, the left time for users to unlock (seconds), -1 indicate the device haven't set the parameter 
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst=24)]
            public string              Reserved;                           // reserved
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_IN_LOGIN_WITH_HIGHLEVEL_SECURITY
        {
            public uint                        dwSize;              // struct size 
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
	        public string                       szIP;			    // IP
	        public int							nPort;				// port
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
	        public string                       szUserName;		    // user name
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
	        public string                       szPassword;		    // passwd
	        public EM_LOGIN_SPAC_CAP_TYPE		emSpecCap;			// login mode
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=4)]
	        public byte[]                       byReserved;		    // byte alignment
	        public IntPtr 						pCapParam;			// see the relationship between pCapParam and nSpecCap in CLIENT_LoginEx
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_OUT_LOGIN_WITH_HIGHLEVEL_SECURITY
        {
            public uint                         dwSize;             // struct size 
	        public NET_DEVICEINFO_Ex			stuDeviceInfo;		// device info
	        public int							nError;				// error code , see error in CLIENT_Login
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=132)]
	        public byte[]                       byReserved;         // byte alignment
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_PARAM
        {
	        public int					nWaittime;			    // Waiting time(unit is ms), 0:default 5000ms.
	        public int					nConnectTime;			// Connection timeout value(Unit is ms), 0:default 1500ms.
	        public int					nConnectTryNum;			// Connection trial times, 0:default 1.
	        public int					nSubConnectSpaceTime;	// Sub-connection waiting time(Unit is ms), 0:default 10ms.
	        public int					nGetDevInfoTime;		// Access to device information timeout, 0:default 1000ms.
	        public int					nConnectBufSize;		// Each connected to receive data buffer size(Bytes), 0:default 250*1024
	        public int					nGetConnInfoTime;		// Access to sub-connect information timeout(Unit is ms), 0:default 1000ms.
	        public int                  nSearchRecordTime;       // Timeout value of search video (unit ms), default 3000ms
	        public int                  nsubDisconnetTime;       // dislink disconnect time,0:default 60000ms
	        public byte				    byNetType;				    // net type, 0-LAN, 1-WAN
	        public byte                 byPlaybackBufSize;       // playback data from the receive buffer size(m),when value = 0,default 4M
            public byte                 bDetectDisconnTime;      // Pulse detect offline time(second) .When it is 0, the default setup is 60s, and the min time is 2s 
            public byte                 bKeepLifeInterval;       // Pulse send out interval(second). When it is 0, the default setup is 10s, the min internal is 2s. 
	        public int                  nPicBufSize;             // actual pictures of the receive buffer size(byte)when value = 0,default 2*1024*1024
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=4)]
	        public byte[]				bReserved;			    // reserved

        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_SCREEN_SHOW_INFO
        {
	        public uint					    nScreenNo;			// Screen no
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst=256)]
	        public string					szText;		    // Display text (time format for text type EM_SCREEN_TEXT_TYPE_LOCAL_TIME,
												            //			%Y Year
												            //			%M months
												            //			%D day
												            //			%H 24-hour mechanism
												            //			%h 12 hours
												            //			%m min
												            //			%S seconds
												            //			%W week
												            //			%T  shows morning or afternoon
												            //			%X means to display normal text content
	        public EM_SCREEN_TEXT_TYPE		emTextType;	//	Text type
	        public EM_SCREEN_TEXT_COLOR	    emTextColor;		//	Text color
	        public EM_SCREEN_TEXT_ROLL_MODE emTextRollMode;	//	Text roll mode
	        public uint					    nRollSpeed;		//	Text scrolling speed is divided into 1 ~ 5 from slow to fast
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=252)]
	        public byte[]				    byReserved;	//	Reserved
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_BROADCAST_INFO
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst=256)]
	        public string			szText; 			    // Voice text
	        EM_BROADCAST_TEXT_TYPE	emTextType;				// Text type
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=252)]
	        public byte[]					byReserved;		        // Reserved
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_IN_SET_PARK_CONTROL_INFO
        {
            public uint					    dwSize;					// Struct size
	        public int						nScreenShowInfoNum;		// Number of screen control information
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=16)]
	        public NET_SCREEN_SHOW_INFO[]	stuScreenShowInfo;  	// Screen control information
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=4)]
	        public byte[]					byReserved; 			// Byte completion
	        public int						nBroadcastInfoNum;		// Number of broadcast control information
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=16)]
	        public NET_BROADCAST_INFO[]	stuBroadcastInfo;   	    // Broadcast control information
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_OUT_SET_PARK_CONTROL_INFO
        {
            public uint					dwSize;					// Struct size
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_CTRL_OPEN_STROBE
        {
            public uint					dwSize;				// Struct size
            public int					nChannelId;			// channel no., when nChannelId is -1,denotes unused channel no. and single channel device
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = MAX_PLATENUMBER_LEN)]
            public string				szPlateNumber;		// plate no.
	        public EM_OPEN_STROBE_TYPE	emOpenType;         // open strobe type
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_CTRL_CLOSE_STROBE
        {
            public uint 				dwSize;					// Struct size
            public int                  nChannelId;             // channel no.
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_RESERVED_COMMON
        {
	        public uint            		dwStructSize;
	        public IntPtr 	            pIntelBox;    			// include RESERVED_TYPE_FOR_INTEL_BOX //ReservedDataIntelBox
	        public uint            		dwSnapFlagMask;			// snap flags(by bit),0bit:"*",1bit:"Timing",2bit:"Manual",3bit:"Marked",4bit:"Event",5bit:"Mosaic",6bit:"Cutout"
	        public IntPtr       		pstuOfflineParam;		// Offline parameter //NET_OFFLINE_PARAM
	        public IntPtr       		pstuPath;				// include RESERVED_TYPE_FOR_PATH
            public EM_PATH_MODE         emPathMode;             // image storage path mode
            public IntPtr               pImageType;             // image data type //EM_FILTER_IMAGE_TYPE
            public int                  nImageTypeNum;          // pImageType valid num
        }
        
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct ReservedDataIntelBox
        {
	        public uint  dwEventCount;	        //Event count
	        public IntPtr dwPtrEventType;	    //Point to continuous value of event type, user should request and fr,apply to sizeof(DWORD)*dwEventCount //DWORD* dwPtrEventType;
            public uint  dwInternalTime;        //picture upload interval time, unit:second
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=1020)]
	        public byte[]   bReserved;	        //Reserved
        }
        
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_OFFLINE_PARAM
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=20)]
	        public char[]					szClientID;			// Client id

            [MarshalAs(UnmanagedType.ByValArray, SizeConst=108)]
	        public byte[]					byReserved;		    // Reserved
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct NET_RESERVED_PATH
        {
            public int                     nMaxPathNum;                        //picture path count, device will use default path if 0
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=MAX_PIC_PATH_NUM)]
            public NET_PICTURE_PATH_TYPE[]   emPictruePaths;   //picture path type
        }
        


        private const string dllname = "dhnetsdk.dll";
        
        
        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern bool CLIENT_Init(fDisConnectCallback cbDisConnect, long dwUser);


        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern bool CLIENT_LogOpen(ref LOG_SET_PRINT_INFO pstLogPrintInfo);

        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern bool CLIENT_SetAutoReconnect(fHaveReConnectCallback cbAutoConnect, long dwUser);

        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void CLIENT_SetNetworkParam(ref NET_PARAM pNetParam);


        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern long CLIENT_LoginWithHighLevelSecurity(ref NET_IN_LOGIN_WITH_HIGHLEVEL_SECURITY pstInParam, ref NET_OUT_LOGIN_WITH_HIGHLEVEL_SECURITY pstOutParam);

        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern bool CLIENT_ControlDeviceEx(long lLoginID, CtrlType emType, [In] IntPtr pInBuf, [Out] IntPtr pOutBuf = default, int nWaitTime = 1000);

        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern ulong CLIENT_GetLastError();

        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void CLIENT_Cleanup();

        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void CLIENT_Logout(long lLoginID);

        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern long CLIENT_RealLoadPictureEx(long lLoginID, int nChannelID, uint dwAlarmType, bool bNeedPicFile, fAnalyzerDataCallBack cbAnalyzerData, long dwUser, IntPtr Reserved);

        [DllImport(dllname, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern bool CLIENT_StopLoadPic(long lAnalyzerHandle);
    }
}
