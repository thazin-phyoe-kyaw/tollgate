using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

class SerialPortOverlapped {
    // Win32 API Constants
    private const uint GENERIC_READ = 0x80000000;
    private const uint GENERIC_WRITE = 0x40000000;
    private const uint OPEN_EXISTING = 3;
    private const uint FILE_FLAG_OVERLAPPED = 0x40000000;
    private const uint INVALID_HANDLE_VALUE = 0xFFFFFFFF;

    // Win32 API Structures
    [StructLayout(LayoutKind.Sequential)]
    private struct DCB {
        public uint DCBlength;
        public uint BaudRate;
        public uint Flags;
        public ushort wReserved;
        public ushort XonLim;
        public ushort XoffLim;
        public byte ByteSize;
        public byte Parity;
        public byte StopBits;
        public byte XonChar;
        public byte XoffChar;
        public byte ErrorChar;
        public byte EofChar;
        public byte EvtChar;
        public ushort wReserved1;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct COMMTIMEOUTS {
        public uint ReadIntervalTimeout;
        public uint ReadTotalTimeoutMultiplier;
        public uint ReadTotalTimeoutConstant;
        public uint WriteTotalTimeoutMultiplier;
        public uint WriteTotalTimeoutConstant;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct OVERLAPPED {
        public IntPtr Internal;
        public IntPtr InternalHigh;
        public uint Offset;
        public uint OffsetHigh;
        public IntPtr hEvent;
    }

    // Win32 API Functions
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr CreateFile(
        string lpFileName,
        uint dwDesiredAccess,
        uint dwShareMode,
        IntPtr lpSecurityAttributes,
        uint dwCreationDisposition,
        uint dwFlagsAndAttributes,
        IntPtr hTemplateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetCommState(IntPtr hFile, ref DCB lpDCB);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetCommState(IntPtr hFile, [In] ref DCB lpDCB);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetCommTimeouts(IntPtr hFile, out COMMTIMEOUTS lpCommTimeouts);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetCommTimeouts(IntPtr hFile, [In] ref COMMTIMEOUTS lpCommTimeouts);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, ref OVERLAPPED lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToWrite, out uint lpNumberOfBytesWritten, ref OVERLAPPED lpOverlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetOverlappedResult(IntPtr hFile, ref OVERLAPPED lpOverlapped, out uint lpNumberOfBytesTransferred, bool bWait);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr CreateEvent(IntPtr lpEventAttributes, bool bManualReset, bool bInitialState, string lpName);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr hObject);

    private static bool keepReading = true;

    static void Main(string[] args) {
        // Open the serial port
        IntPtr hSerial = CreateFile(
            "\\\\.\\COM4",
            GENERIC_READ | GENERIC_WRITE,
            0,
            IntPtr.Zero,
            OPEN_EXISTING,
            FILE_FLAG_OVERLAPPED,
            IntPtr.Zero);

        if (hSerial == (IntPtr)INVALID_HANDLE_VALUE) {
            Console.WriteLine("Error opening serial port");
            return;
        }

        // Configure the serial port
        DCB dcbSerialParams = new DCB();
        dcbSerialParams.DCBlength = (uint)Marshal.SizeOf(typeof(DCB));
        if (!GetCommState(hSerial, ref dcbSerialParams)) {
            Console.WriteLine("Error getting serial port state");
            CloseHandle(hSerial);
            return;
        }

        dcbSerialParams.BaudRate = 9600;
        dcbSerialParams.ByteSize = 8;
        dcbSerialParams.StopBits = 1;
        dcbSerialParams.Parity = 0;

        if (!SetCommState(hSerial, ref dcbSerialParams)) {
            Console.WriteLine("Error setting serial port state");
            //CloseHandle(hSerial);
            //return;
        }

        // Set timeouts
        COMMTIMEOUTS timeouts = new COMMTIMEOUTS();
        timeouts.ReadIntervalTimeout = 50;
        timeouts.ReadTotalTimeoutConstant = 50;
        timeouts.ReadTotalTimeoutMultiplier = 10;
        timeouts.WriteTotalTimeoutConstant = 50;
        timeouts.WriteTotalTimeoutMultiplier = 10;

        if (!SetCommTimeouts(hSerial, ref timeouts)) {
            Console.WriteLine("Error setting timeouts");
            CloseHandle(hSerial);
            return;
        }

        // Create overlapped structure for reading
        OVERLAPPED osReader = new OVERLAPPED();
        osReader.hEvent = CreateEvent(IntPtr.Zero, true, false, null);

        if (osReader.hEvent == IntPtr.Zero) {
            Console.WriteLine("Error creating event for reading");
            CloseHandle(hSerial);
            return;
        }

        // Start a thread to continuously read from the serial port
        Thread readThread = new Thread(() => ReadSerialPort(hSerial, osReader));
        readThread.Start();

        // Simulate doing other work in the main thread
        Console.WriteLine("Press Enter to stop reading...");
        Console.ReadLine();
        keepReading = false;

        // Wait for the read thread to exit
        readThread.Join();

        // Clean up
        CloseHandle(hSerial);
        CloseHandle(osReader.hEvent);
    }

    private static void ReadSerialPort(IntPtr hSerial, OVERLAPPED osReader) {
        byte[] readBuffer = new byte[100];
        uint bytesRead;

        while (keepReading) {
            // Reset the overlapped event
            ResetEvent(osReader.hEvent);

            // Initiate the read operation
            if (!ReadFile(hSerial, readBuffer, (uint)readBuffer.Length, out bytesRead, ref osReader)) {
                if (Marshal.GetLastWin32Error() == 997) // ERROR_IO_PENDING
                {
                    // Wait for the read operation to complete
                    if (GetOverlappedResult(hSerial, ref osReader, out bytesRead, true)) {
                        ProcessReceivedData(readBuffer, bytesRead);
                    }
                    else {
                        Console.WriteLine("GetOverlappedResult failed");
                        break;
                    }
                }
                else {
                    Console.WriteLine("ReadFile failed");
                    break;
                }
            }
            else {
                // Read completed immediately
                ProcessReceivedData(readBuffer, bytesRead);
            }

            Thread.Sleep(10); // To prevent CPU overuse
        }
    }

    private static void ProcessReceivedData(byte[] data, uint bytesRead) {
        if (bytesRead > 0) {
            //string receivedText = Encoding.ASCII.GetString(data, 0, (int)bytesRead);
            string receivedText = ByteArrayToHexString(data, (int)bytesRead);
            Console.WriteLine("Received: {0}", receivedText);
        }
    }

    private static string ByteArrayToHexString(byte[] byteArray, int? numberOfBytesToDisplay = null) {
        //StringBuilder hexString = new StringBuilder(byteArray.Length * 2);
        //foreach (byte b in byteArray) {
        //    hexString.AppendFormat("{0:X2}", b);
        //}
        //return hexString.ToString();


        if (byteArray == null)
            throw new ArgumentNullException(nameof(byteArray));

        int bytesToDisplay = numberOfBytesToDisplay ?? byteArray.Length;

        if (bytesToDisplay > byteArray.Length)
            bytesToDisplay = byteArray.Length;

        StringBuilder hexString = new StringBuilder(bytesToDisplay * 2);
        for (int i = 0; i < bytesToDisplay; i++) {
            hexString.AppendFormat("{0:X2}", byteArray[i]);
        }

        return hexString.ToString();
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ResetEvent(IntPtr hEvent);
}
