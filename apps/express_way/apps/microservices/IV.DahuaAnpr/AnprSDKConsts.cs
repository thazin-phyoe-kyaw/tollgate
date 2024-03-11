using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.DahuaAnpr {
    internal static class AnprSDKConsts {
        public const int MAX_LOG_PATH_LEN = 260;
        public const int MAX_PLATENUMBER_LEN = 64;
        public const int DH_SERIALNO_LEN = 48;
        public const int RESERVED_TYPE_FOR_PATH = 0x00000100;
        public const int MAX_PIC_PATH_NUM = 16;

        // the type of intelligent analysis event
        public const int EVENT_IVS_ALL = 0x00000001; // subscription all event
    }
}
