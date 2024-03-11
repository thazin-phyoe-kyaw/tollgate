using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.DahuaAnpr {
    public enum EM_LOGIN_SPAC_CAP_TYPE {
        EM_LOGIN_SPEC_CAP_TCP = 0,    // TCP login, default
        EM_LOGIN_SPEC_CAP_ANY = 1,    // No criteria login
        EM_LOGIN_SPEC_CAP_SERVER_CONN = 2,    // auto sign up login
        EM_LOGIN_SPEC_CAP_MULTICAST = 3,    // multicast login, default
        EM_LOGIN_SPEC_CAP_UDP = 4,    // UDP method login
        EM_LOGIN_SPEC_CAP_MAIN_CONN_ONLY = 6,    // only main connection login
        EM_LOGIN_SPEC_CAP_SSL = 7,    // SSL encryption login

        EM_LOGIN_SPEC_CAP_INTELLIGENT_BOX = 9,    // login IVS box remote device
        EM_LOGIN_SPEC_CAP_NO_CONFIG = 10,   // login device do not config
        EM_LOGIN_SPEC_CAP_U_LOGIN = 11,   // USB key device login
        EM_LOGIN_SPEC_CAP_LDAP = 12,   // LDAP login
        EM_LOGIN_SPEC_CAP_AD = 13,   // AD, ActiveDirectory,  login
        EM_LOGIN_SPEC_CAP_RADIUS = 14,   // Radius  login 
        EM_LOGIN_SPEC_CAP_SOCKET_5 = 15,   // Socks5 login
        EM_LOGIN_SPEC_CAP_CLOUD = 16,   // cloud login
        EM_LOGIN_SPEC_CAP_AUTH_TWICE = 17,   // dual authentication loin
        EM_LOGIN_SPEC_CAP_TS = 18,   // TS stream client login
        EM_LOGIN_SPEC_CAP_P2P = 19,   // web private login
        EM_LOGIN_SPEC_CAP_MOBILE = 20,   // mobile client login
        EM_LOGIN_SPEC_CAP_TLS_ADAPTER = 21,   // adapter tls login
        EM_LOGIN_SPEC_CAP_TLS_COMPEL = 22,   // compel tls login
        EM_LOGIN_SPEC_CAP_TLS_MAIN_ONLY = 23,   // Partial TLS encryption
        EM_LOGIN_SPEC_CAP_INVALID                   // invalid login
    }

    public enum EM_SCREEN_TEXT_TYPE {
        EM_SCREEN_TEXT_TYPE_UNKNOWN = -1,   // Unknown
        EM_SCREEN_TEXT_TYPE_ORDINARY,       // Ordinary
        EM_SCREEN_TEXT_TYPE_LOCAL_TIME,     // Local time
        EM_SCREEN_TEXT_TYPE_QR_CODE,        // Qr code
        EM_SCREEN_TEXT_TYPE_RESOURCE,       // RESOURCE
    }

    public enum EM_SCREEN_TEXT_COLOR {
        EM_SCREEN_TEXT_COLOR_UNKNOWN = -1,  // Unknown
        EM_SCREEN_TEXT_COLOR_GREEN,         // Green
        EM_SCREEN_TEXT_COLOR_RED,           // Red
        EM_SCREEN_TEXT_COLOR_YELLOW,        // Yellow
        EM_SCREEN_TEXT_COLOR_WHITE,         // White
    }

    public enum EM_SCREEN_TEXT_ROLL_MODE {
        EM_SCREEN_TEXT_ROLL_MODE_UNKNOWN = -1,  // Unknown
        EM_SCREEN_TEXT_ROLL_MODE_NO,            // No scrolling
        EM_SCREEN_TEXT_ROLL_MODE_LEFT_RIGHT,    // Scroll left and right
        EM_SCREEN_TEXT_ROLL_MODE_UP_DOWN,       // Page up and down
    }

    public enum EM_BROADCAST_TEXT_TYPE {
        EM_BROADCAST_TEXT_TYPE_UNKNOWN = -1,    // Unknown 
        EM_BROADCAST_TEXT_TYPE_ORDINARY,        // Ordinary
        EM_BROADCAST_TEXT_TYPE_PLATE_NUMBER,    // Plate number
        EM_BROADCAST_TEXT_TYPE_TIME,            // Time
        EM_BROADCAST_TEXT_TYPE_NUMBER_STRING,   // Number string
    }

    public enum CtrlType {
        DH_CTRL_REBOOT = 0,                         // Reboot device	
        DH_CTRL_SHUTDOWN,                           // Shut down device
        DH_CTRL_DISK,                               // HDD management
        DH_KEYBOARD_POWER = 3,                      // Network keyboard
        DH_KEYBOARD_ENTER,
        DH_KEYBOARD_ESC,
        DH_KEYBOARD_UP,
        DH_KEYBOARD_DOWN,
        DH_KEYBOARD_LEFT,
        DH_KEYBOARD_RIGHT,
        DH_KEYBOARD_BTN0,
        DH_KEYBOARD_BTN1,
        DH_KEYBOARD_BTN2,
        DH_KEYBOARD_BTN3,
        DH_KEYBOARD_BTN4,
        DH_KEYBOARD_BTN5,
        DH_KEYBOARD_BTN6,
        DH_KEYBOARD_BTN7,
        DH_KEYBOARD_BTN8,
        DH_KEYBOARD_BTN9,
        DH_KEYBOARD_BTN10,
        DH_KEYBOARD_BTN11,
        DH_KEYBOARD_BTN12,
        DH_KEYBOARD_BTN13,
        DH_KEYBOARD_BTN14,
        DH_KEYBOARD_BTN15,
        DH_KEYBOARD_BTN16,
        DH_KEYBOARD_SPLIT,
        DH_KEYBOARD_ONE,
        DH_KEYBOARD_NINE,
        DH_KEYBOARD_ADDR,
        DH_KEYBOARD_INFO,
        DH_KEYBOARD_REC,
        DH_KEYBOARD_FN1,
        DH_KEYBOARD_FN2,
        DH_KEYBOARD_PLAY,
        DH_KEYBOARD_STOP,
        DH_KEYBOARD_SLOW,
        DH_KEYBOARD_FAST,
        DH_KEYBOARD_PREW,
        DH_KEYBOARD_NEXT,
        DH_KEYBOARD_JMPDOWN,
        DH_KEYBOARD_JMPUP,
        DH_KEYBOARD_10PLUS,
        DH_KEYBOARD_SHIFT,
        DH_KEYBOARD_BACK,
        DH_KEYBOARD_LOGIN,                         // new network keyboard function
        DH_KEYBOARD_CHNNEL,                        // switch video channel
        DH_TRIGGER_ALARM_IN = 100,                  // Activate alarm input
        DH_TRIGGER_ALARM_OUT,                       // Activate alarm output 
        DH_CTRL_MATRIX,                             // Matrix control 
        DH_CTRL_SDCARD,                             // SD card control(for IPC series). Please refer to HDD control
        DH_BURNING_START,                           // Burner control:begin burning 
        DH_BURNING_STOP,                            // Burner control:stop burning 
        DH_BURNING_ADDPWD,                          // Burner control:overlay password(The string ended with '\0'. Max length is 8 bits. )
        DH_BURNING_ADDHEAD,                         // Burner control:overlay head title(The string ended with '\0'. Max length is 1024 bytes. Use '\n' to Enter.)
        DH_BURNING_ADDSIGN,                         // Burner control:overlay dot to the burned information(No parameter) 
        DH_BURNING_ADDCURSTOMINFO,                  // Burner control:self-defined overlay (The string ended with '\0'. Max length is 1024 bytes. Use '\n' to Enter)
        DH_CTRL_RESTOREDEFAULT,                     // restore device default setup 
        DH_CTRL_CAPTURE_START,                      // Activate device snapshot
        DH_CTRL_CLEARLOG,                           // Clear log
        DH_TRIGGER_ALARM_WIRELESS = 200,            // Activate wireless alarm (IPC series)
        DH_MARK_IMPORTANT_RECORD,                   // Mark important record
        DH_CTRL_DISK_SUBAREA,                       // Network hard disk partition	
        DH_BURNING_ATTACH,                          // Annex burning
        DH_BURNING_PAUSE,                           // Burn Pause
        DH_BURNING_CONTINUE,                        // Burn Resume
        DH_BURNING_POSTPONE,                        // Burn Postponed
        DH_CTRL_OEMCTRL,                            // OEM control
        DH_BACKUP_START,                            // Start to device backup
        DH_BACKUP_STOP,                             // Stop to device backup
        DH_VIHICLE_WIFI_ADD,                        // Add WIFI configuration manually for car device
        DH_VIHICLE_WIFI_DEC,                        // Delete WIFI configuration manually for car device
        DH_BUZZER_START,                            // Start to buzzer control 
        DH_BUZZER_STOP,                             // Stop to buzzer control
        DH_REJECT_USER,                             // Reject User
        DH_SHIELD_USER,                             // Shield User
        DH_RAINBRUSH,                               // Rain Brush 
        DH_MANUAL_SNAP,                             // manual snap (struct MANUAL_SNAP_PARAMETER)
        DH_MANUAL_NTP_TIMEADJUST,                   // manual ntp time adjust
        DH_NAVIGATION_SMS,                          // navigation info and note
        DH_CTRL_ROUTE_CROSSING,                     // route info
        DH_BACKUP_FORMAT,                           // backup device format
        DH_DEVICE_LOCALPREVIEW_SLIPT,               // local preview split(struct DEVICE_LOCALPREVIEW_SLIPT_PARAMETER)    
        DH_CTRL_INIT_RAID,                          // RAID init
        DH_CTRL_RAID,                               // RAID control
        DH_CTRL_SAPREDISK,                          // sapredisk control
        DH_WIFI_CONNECT,                            // wifi connect(struct WIFI_CONNECT)
        DH_WIFI_DISCONNECT,                         // wifi disconnect(struct WIFI_CONNECT)
        DH_CTRL_ARMED,                              // Arm/disarm operation 
        DH_CTRL_IP_MODIFY,                          // IP modify(struct DHCTRL_IPMODIFY_PARAM)                     
        DH_CTRL_WIFI_BY_WPS,                        // wps connect wifi(struct DHCTRL_CONNECT_WIFI_BYWPS)
        DH_CTRL_FORMAT_PATITION,                    // format pattion (struct DH_FORMAT_PATITION)
        DH_CTRL_EJECT_STORAGE,                      // eject storage device(struct DH_EJECT_STORAGE_DEVICE)
        DH_CTRL_LOAD_STORAGE,                       // load storage device(struct DH_LOAD_STORAGE_DEVICE)
        DH_CTRL_CLOSE_BURNER,                       // close burner(struct NET_CTRL_BURNERDOOR) need wait 6s
        DH_CTRL_EJECT_BURNER,                       // eject burner(struct NET_CTRL_BURNERDOOR) need wait 4s
        DH_CTRL_CLEAR_ALARM,                        // alarm elimination (corresponding structure NET_CTRL_CLEAR_ALARM)
        DH_CTRL_MONITORWALL_TVINFO,                 // TV wall information display (corresponding structure NET_CTRL_MONITORWALL_TVINFO)
        DH_CTRL_START_VIDEO_ANALYSE,                //  start Intelligent VIDEO analysis (corresponding structure NET_CTRL_START_VIDEO_ANALYSE)
        DH_CTRL_STOP_VIDEO_ANALYSE,                 // STOP intelligent VIDEO analysis (corresponding structure NET_CTRL_STOP_VIDEO_ANALYSE)
        DH_CTRL_UPGRADE_DEVICE,                     // Controlled start equipment upgrades, independently complete the upgrade process by the equipment do not need to upgrade file
        DH_CTRL_MULTIPLAYBACK_CHANNALES,            // Multi-channel preview playback channel switching (corresponding structure NET_CTRL MULTIPLAYBACK CHANNALES)
        DH_CTRL_SEQPOWER_OPEN,                      // Turn on the switch power supply timing device output (corresponding NET_CTRL SEQPOWER PARAM)
        DH_CTRL_SEQPOWER_CLOSE,                     // Close the switch power supply timing device output (corresponding NET_CTRL SEQPOWER PARAM)
        DH_CTRL_SEQPOWER_OPEN_ALL,                  // Power timing group open the switch quantity output (corresponding NET_CTRL SEQPOWER PARAM)
        DH_CTRL_SEQPOWER_CLOSE_ALL,                 // Power sequence set close the switch quantity output (corresponding NET_CTRL SEQPOWER PARAM)
        DH_CTRL_PROJECTOR_RISE,                     // PROJECTOR up (corresponding NET_CTRL_PROJECTOR PARAM)
        DH_CTRL_PROJECTOR_FALL,                     // PROJECTOR drop (corresponding to NET_CTRL_PROJECTOR PARAM)
        DH_CTRL_PROJECTOR_STOP,                     // PROJECTOR stop (corresponding to the NET_CTRL_PROJECTOR PARAM)
        DH_CTRL_INFRARED_KEY,                       // INFRARED buttons (corresponding to the NET_CTRL_INFRARED KEY PARAM)
        DH_CTRL_START_PLAYAUDIO,                    // Device START playback of audio file corresponding structure NET_CTRL START PLAYAUDIO)
        DH_CTRL_STOP_PLAYAUDIO,                     // Equipment stop playback of audio file
        DH_CTRL_START_ALARMBELL,                    // open alarm (Corresponding to NET_CTRL_ALARMBELL)
        DH_CTRL_STOP_ALARMBELL,                     // Close the warning signal (corresponding structure NET_CTRL ALARMBELL)
        DH_CTRL_ACCESS_OPEN,                        // OPEN ACCESS control (corresponding structure NET_CTRL_ACCESS_OPEN)	
        DH_CTRL_SET_BYPASS,                         // By pass (Corresponding to NET_CTRL_SET_BYPASS)
        DH_CTRL_RECORDSET_INSERT,                   // Add records to record set number (corresponding to the NET_CTRL_RECORDSET_INSERT_PARAM)
        DH_CTRL_RECORDSET_UPDATE,                   // Update a record of the number (corresponding to the NET_CTRL_RECORDSET_PARAM)
        DH_CTRL_RECORDSET_REMOVE,                   // According to the record set number to delete a record (corresponding to the NET_CTRL_RECORDSET_PARAM)
        DH_CTRL_RECORDSET_CLEAR,                    // Remove all RECORDSET information (corresponding to the NET_CTRL_RECORDSET_PARAM)
        DH_CTRL_ACCESS_CLOSE,                       // Entrance guard control - CLOSE corresponding structure NET_CTRL_ACCESS_CLOSE)
        DH_CTRL_ALARM_SUBSYSTEM_ACTIVE_SET,         // Alarm sub system activation setup(corresponding structure NET_CTRL_ALARM_SUBSYSTEM_SETACTIVE)
        DH_CTRL_FORBID_OPEN_STROBE,                 // Disable device open gateway(corresponding to structure  NET_CTRL_FORBID_OPEN_STROBE)
        DH_CTRL_OPEN_STROBE,                        // Enable gateway(corresponding to structure  NET_CTRL_OPEN_STROBE)
        DH_CTRL_TALKING_REFUSE,                     // Talk no response(corresponding to structure  NET_CTRL_TALKING_REFUSE)
        DH_CTRL_ARMED_EX,                           // arm-disarm operation(corresponding to structure CTRL_ARM_DISARM_PARAM_EX), CTRL_ARM_DISARM_PARAM upgrade, recommended
        DH_CTRL_REMOTE_TALK,                        // Remote talk control(corresponding to structure NET_CTRL_REMOTETALK_PARAM)
        DH_CTRL_NET_KEYBOARD = 400,                 // Net keyboard control(corresponding to structure  DHCTRL_NET_KEYBOARD)
        DH_CTRL_AIRCONDITION_OPEN,                  // Open air conditioner(corresponding to structure  NET_CTRL_OPEN_AIRCONDITION)
        DH_CTRL_AIRCONDITION_CLOSE,                 // Close air-conditioner(corresponding to structure  NET_CTRL_CLOSE_AIRCONDITION)
        DH_CTRL_AIRCONDITION_SET_TEMPERATURE,       // Set temperature (corresponding to structure  NET_CTRL_SET_TEMPERATURE)
        DH_CTRL_AIRCONDITION_ADJUST_TEMPERATURE,    // Adjust temperature(corresponding to structure  NET_CTRL_ADJUST_TEMPERATURE)
        DH_CTRL_AIRCONDITION_SETMODE,               // Set air work mode(corresponding to structure  NET_CTRL_ADJUST_TEMPERATURE)
        DH_CTRL_AIRCONDITION_SETWINDMODE,           // Set fan mode(corresponding to structure  NET_CTRL_AIRCONDITION_SETMODE)
        DH_CTRL_RESTOREDEFAULT_EX,                 // Recover device default and set new protocol(corresponding to structure NET_CTRL_RESTORE_DEFAULT)
                                                   // Recover config and use this enumeration first, if port failed,
                                                   // and CLIENT_GetLastError return NET_UNSUPPORTED, try again DH_CTRL_RESTOREDEFAULT restore config
        DH_CTRL_NOTIFY_EVENT,                       // send event to device (corresponding to  structure  NET_NOTIFY_EVENT_DATA)
        DH_CTRL_SILENT_ALARM_SET,                   // mute alarm setup
        DH_CTRL_START_PLAYAUDIOEX,                  // device start sound report(corresponding to  structure  NET_CTRL_START_PLAYAUDIOEX)
        DH_CTRL_STOP_PLAYAUDIOEX,                   // device stop sound report
        DH_CTRL_CLOSE_STROBE,                       // close gateway(corresponding to  structure  NET_CTRL_CLOSE_STROBE)
        DH_CTRL_SET_ORDER_STATE,                    // set parking reservation status (corresponding to  structure  NET_CTRL_SET_ORDER_STATE)
        DH_CTRL_RECORDSET_INSERTEX,                 // add fingerprint record get record collection no.(corresponding to NET_CTRL_RECORDSET_INSERT_PARAM)
        DH_CTRL_RECORDSET_UPDATEEX,                 // update finger print record set no record(corresponding to NET_CTRL_RECORDSET_PARAM)
        DH_CTRL_CAPTURE_FINGER_PRINT,               // fingerprint collection (corresponding to structure NET_CTRL_CAPTURE_FINGER_PRINT)
        DH_CTRL_ECK_LED_SET,                           // Parking lot entrance/exit controller LED setup(corresponding structure  NET_CTRL_ECK_LED_SET_PARAM)
        DH_CTRL_ECK_IC_CARD_IMPORT,                    // Intelligent parking system in/out device IC card info import (corresponding structure  NET_CTRL_ECK_IC_CARD_IMPORT_PARAM)
        DH_CTRL_ECK_SYNC_IC_CARD,                      // Intelligent parking system in/out device IC card info sync command, receive this command, device will delete original IC card info(corresponding structure  NET_CTRL_ECK_SYNC_IC_CARD_PARAM)
        DH_CTRL_LOWRATEWPAN_REMOVE,                    // Delete specific wireless device(corresponding structure  NET_CTRL_LOWRATEWPAN_REMOVE)
        DH_CTRL_LOWRATEWPAN_MODIFY,                    // Modify wireless device info(corresponding structure  NET_CTRL_LOWRATEWPAN_MODIFY)	
        DH_CTRL_ECK_SET_PARK_INFO,                     // Set up the vehicle spot information of the machine at the passageway of the intelligent parking system (corresponding to  NET_CTRL_ECK_SET_PARK_INFO_PARAM)
        DH_CTRL_VTP_DISCONNECT,                        // hang up the video phone (corresponding to NET_CTRL_VTP_DISCONNECT)
        DH_CTRL_UPDATE_FILES,                          // the update of the remote multimedia files (corresponding to NET_CTRL_UPDATE_FILES)
        DH_CTRL_MATRIX_SAVE_SWITCH,                    // Save up the relationship between the hyponymy matrixes (corresponding to NET_CTRL_MATRIX_SAVE_SWITCH)
        DH_CTRL_MATRIX_RESTORE_SWITCH,                 // recover the relationship between the hyponymy matrixes (corresponding to NET_CTRL_MATRIX_RESTORE_SWITCH)
        DH_CTRL_VTP_DIVERTACK,                         // video talk phone divert ack(corresponding to NET_CTRL_VTP_DIVERTACK)
        DH_CTRL_RAINBRUSH_MOVEONCE,                    // Rain-brush brush one time, efficient when set as manual mode(corresponding to NET_CTRL_RAINBRUSH_MOVEONCE)
        DH_CTRL_RAINBRUSH_MOVECONTINUOUSLY,            // Rain-brush brush cyclic, efficient when set as manal mode(corresponding to NET_CTRL_RAINBRUSH_MOVECONTINUOUSLY)
        DH_CTRL_RAINBRUSH_STOPMOVE,                    // Rain-brush stop, efficient when set as manal mode(corresponding to NET_CTRL_RAINBRUSH_STOPMOVE)
        DH_CTRL_ALARM_ACK,                             // affirm the alarm event(corresponding to NET_CTRL_ALARM_ACK)                                                   // DH_CTRL_ALARM_ACK DO NOT call this method in callback interface
        DH_CTRL_RECORDSET_IMPORT,                      // Batch import record set info (Corresponding to NET_CTRL_RECORDSET_PARAM)
        DH_CTRL_DELIVERY_FILE,                         // Delivery file to the video output port, building intercom use, run at the same time(Corresponding to NET_CTRL_DELIVERY_FILE)
        DH_CTRL_FORCE_BREAKING,                        // Force breaking rule(Corresponding to NET_CTRL_FORCE_BREAKING)
        DH_CTRL_RESTORE_EXCEPT,                        // Restore the configuration except the prescribed config(Corresponding to NET_CTRL_RESTORE_EXCEPT)
        DH_CTRL_SET_PARK_INFO,                         // Set park info, platform is set to camera,the content is used for the dot matrix display(corresponding to NET_CTRL_SET_PARK_INFO)
        DH_CTRL_CLEAR_SECTION_STAT,                    // clear the statistics for the period and start again from 0 (Corresponding to NET_CTRL_CLEAR_SECTION_STAT_INFO)
        DH_CTRL_DELIVERY_FILE_BYCAR,                   // Send video and image files to video output, Used by car, The ad time is served separately(Corresponding NET_CTRL_DELIVERY_FILE_BYCAR)
        DH_CTRL_ECK_GUIDINGPANEL_CONTENT,              // set guiding panel content( NET_CTRL_ECK_GUIDINGPANEL_CONTENT )
        DH_CTRL_SET_SAFE_LEVEL,                        // set safe level(pInBuf= NET_IN_SET_SAFE_LEVEL*, pOutBuf= NET_OUT_SET_SAFE_LEVEL * )
        DH_CTRL_VTP_INVITEACK,                         // video talk peer invite ack(corresponding to NET_CTRL_VTP_INVITEACK)
        DH_CTRL_ACCESS_RESET_PASSWORD,                 // access control - reset password (corresponding to structure NET_CTRL_ACCESS_RESET_PASSWORD)
        DH_CTRL_ACCESS_CALL_LIFT,                      // access control - call lift(corresponding to structure NET_CTRL_ACCESS_CALL_LIFT)
        DH_CTRL_RECORDSET_REMOVEEX,                    // Batch delete recordset parameters(orresponding to structure NET_CTRL_RECORDSET_PARAM)
                                                       // The following commands are only for  CLIENT_ControlDeviceEx 
        DH_CTRL_THERMO_GRAPHY_ENSHUTTER = 0x10000,     // Enable or disable thermal shutter, pInBuf= NET_IN_THERMO_EN_SHUTTER*, pOutBuf= NET_OUT_THERMO_EN_SHUTTER * 
        DH_CTRL_RADIOMETRY_SETOSDMARK,                 // NET_IN_RADIOMETRY_SETOSDMARK*, pOutBuf= NET_OUT_RADIOMETRY_SETOSDMARK *    
        DH_CTRL_AUDIO_REC_START_NAME,                  // Enable audio record and get audio name, pInBuf = NET_IN_AUDIO_REC_MNG_NAME *, pOutBuf = NET_OUT_AUDIO_REC_MNG_NAME *
        DH_CTRL_AUDIO_REC_STOP_NAME,                   // Close audio file and return file name, pInBuf ,NET_IN_AUDIO_REC_MNG_NAME *, pOutBuf = NET_OUT_AUDIO_REC_MNG_NAME *
        DH_CTRL_SNAP_MNG_SNAP_SHOT,                    // Manual snap, pInBuf = NET_IN_SNAP_MNG_SHOT *, pOutBuf = NET_OUT_SNAP_MNG_SHOT *
        DH_CTRL_LOG_STOP,                              // Forcedly sync buffer data to the database and close the database, pInBuf = NET_IN_LOG_MNG_CTRL *, pOutBuf = NET_OUT_LOG_MNG_CTRL *
        DH_CTRL_LOG_RESUME,                            // Resume database, pInBuf = NET_IN_LOG_MNG_CTRL *, pOutBuf = NET_OUT_LOG_MNG_CTRL *
        DH_CTRL_POS_ADD,                               // Add a POS device, pInBuf = NET_IN_POS_ADD *, pOutBuf = NET_OUT_POS_ADD *
        DH_CTRL_POS_REMOVE,                            // Del a POS device, pInBuf = NET_IN_POS_REMOVE *, pOutBuf = NET_OUT_POS_REMOVE *
        DH_CTRL_POS_REMOVE_MULTI,                      // Del several POS device, pInBuf = NET_IN_POS_REMOVE_MULTI *, pOutBuf = NET_OUT_POS_REMOVE_MULTI *
        DH_CTRL_POS_MODIFY,                            // Modify a POS device, pInBuf = NET_IN_POS_ADD *, pOutBuf = NET_OUT_POS_ADD *
        DH_CTRL_SET_SOUND_ALARM,                       // Trigger alarm with sound, pInBuf = NET_IN_SOUND_ALARM *, pOutBuf = NET_OUT_SOUND_ALARM *
        DH_CTRL_AUDIO_MATRIX_SILENCE,                  // audiomatrix silence,pInBuf = NET_IN_AUDIO_MATRIX_SILENCE*,  pOutBuf =  NET_OUT_AUDIO_MATRIX_SILENCE*
        DH_CTRL_MANUAL_UPLOAD_PICTURE,                 // manual upload picture, pInBuf = NET_IN_MANUAL_UPLOAD_PICTURE *, pOutBUf = NET_OUT_MANUAL_UPLOAD_PICTURE *
        DH_CTRL_REBOOT_NET_DECODING_DEV,               // reboot network decoding device, pInBuf = NET_IN_REBOOT_NET_DECODING_DEV *, pOutBuf = NET_OUT_REBOOT_NET_DECODING_DEV *
        DH_CTRL_SET_IC_SENDER,                         // ParkingControl about setting IC Sender, pInBuf = NET_IN_SET_IC_SENDER *, pOutBuf = NET_OUT_SET_IC_SENDER * 
        DH_CTRL_SET_MEDIAKIND,                         // set the media type ,e.g. audio only,video only , audio & video ,pInBuf = NET_IN_SET_MEDIAKIND *, pOutBuf = NET_OUT_SET_MEDIAKIND *
        DH_CTRL_LOWRATEWPAN_ADD,                       // Add wireless device info(pInBuf = NET_CTRL_LOWRATEWPAN_ADD *, pOutBUf = NULL)
        DH_CTRL_LOWRATEWPAN_REMOVEALL,                 // remove all the wireless device info(pInBuf = NET_CTRL_LOWRATEWPAN_REMOVEALL *, pOutBUf = NULL)
        DH_CTRL_SET_DOOR_WORK_MODE,                    // Set the work mode of door( pInBuf = NET_IN_CTRL_ACCESS_SET_DOOR_WORK_MODE *, pOutBUf = NULL)
        DH_CTRL_TEST_MAIL,                             // Test Mail(pInBuf = NET_IN_TEST_MAIL *, pOutBUf = NET_OUT_TEST_MAIL *)
        DH_CTRL_CONTROL_SMART_SWITCH,                  // Control smart switch pInBuf = NET_IN_CONTROL_SMART_SWITCH *, pOutBUf = NET_OUT_CONTROL_SMART_SWITCH *
        DH_CTRL_LOWRATEWPAN_SETWORKMODE,               // Set the work mode of the detector(pInBuf = NET_IN_CTRL_LOWRATEWPAN_SETWORKMODE *, pOutBUf = NULL)
        DH_CTRL_COAXIAL_CONTROL_IO,                    // send coaxial IO control command(pInBuf = NET_IN_CONTROL_COAXIAL_CONTROL_IO*, pOutBUf = NET_OUT_CONTROL_COAXIAL_CONTROL_IO*)
        DH_CTRL_START_REMOTELOWRATEWPAN_ALARMBELL,      // start wireless alarmbell (pInBuf = NET_IN_START_REMOTELOWRATEWPAN_ALARMBELL*, pOutBUf = NET_OUT_START_REMOTELOWRATEWPAN_ALARMBELL*)
        DH_CTRL_STOP_REMOTELOWRATEWPAN_ALARMBELL,       // stop wireless alarmbell (pInBuf = NET_IN_STOP_REMOTELOWRATEWPAN_ALARMBELL*, pOutBUf = NET_OUT_STOP_REMOTELOWRATEWPAN_ALARMBELL*)
        DH_CTRL_THERMO_DO_FFC,                          // Thermo FFC calibration(pInBuf = NET_IN_THERMO_DO_FFC *,pOutBuf = NET_OUT_THERMO_DO_FFC *)
        DH_CTRL_THERMO_FIX_FOCUS,                       // Thermo stereo fix focus(pInBuf = NET_IN_THERMO_FIX_FOCUS *,pOutBuf = NET_OUT_THERMO_FIX_FOCUS *)
        DH_CTRL_SET_THIRD_CALLSTATUS,                   // Set call status(pInBuf = NET_IN_VTP_THIRDCALL_STATUS*, pOutBuf = NET_OUT_VTP_THIRDCALL_STATUS*)
        DH_CTRL_ACCESS_CLEAR_STATUS,                    // access control - clear out status  (pInBuf = NET_IN_ACCESS_CLEAR_STATUS*, pOutBuf = NET_OUT_ACCESS_CLEAR_STATUS *)
        DH_CTRL_ACCESS_DEAL_RECORD,                     // access control - operate user entry or exit records (pInBuf = NET_IN_ACCESS_DEAL_RECORD*, pOutBuf = NET_OUT_ACCESS_DEAL_RECORD*)
        DH_CTRL_QUERY_DELIVERED_FILE,                   // Inquire advertising information from the video output port, and use building intercom£¬ (correspond to NET_CTRL_QUERY_DELIVERY_FILE)
        DH_CTRL_SET_PARK_CONTROL_INFO,                  // Set Park control info(Control of dot matrix screen and voice broadcast)(pInBuf = NET_IN_SET_PARK_CONTROL_INFO*, pOutBuf = NET_OUT_SET_PARK_CONTROL_INFO*)

        /**********LowRateWPAN Control(0x10100-0x10150)**********************************************************************************/
        DH_CTRL_LOWRATEWPAN_GETWIRELESSDEVSIGNAL = 0x10100,      // get Wireless Device Signal(pInBuf = NET_IN_CTRL_LOWRATEWPAN_GETWIRELESSDEVSIGNAL *,pOutBuf = NET_OUT_CTRL_LOWRATEWPAN_GETWIRELESSDEVSIGNAL *)	
    }

    public enum EM_OPEN_STROBE_TYPE {
        EM_OPEN_STROBE_TYPE_UNKNOWN,	// unknown
	    EM_OPEN_STROBE_TYPE_NORMAL,		// Normal
	    EM_OPEN_STROBE_TYPE_TEST,		// Test
	    EM_OPEN_STROBE_TYPE_MANUAL,		// Manual
    }

    // image storage path mode
    public enum EM_PATH_MODE {
        EM_PATH_MODE_UNKNOWN = -1,                // unknown
        EM_PATH_MODE_ASYNC,                       // async
        EM_PATH_MODE_SYNC,                        // sync
    }

    // image data type
    public enum EM_FILTER_IMAGE_TYPE {
        EM_FILTER_IMAGE_UNKNOWN,            // unknown
        EM_FILTER_IMAGE_OBJECT,             // object image
        EM_FILTER_IMAGE_SCENE,              // scene image
    }

    public enum NET_PICTURE_PATH_TYPE {
        NET_PATH_LOCAL_PATH     ,   // writing path for loacl disk or sd card
        NET_PATH_FTP_PATH       ,   // ftp path
        NET_PATH_VIDEO_PATH     ,   // ftp path for assocated video
    }
}
