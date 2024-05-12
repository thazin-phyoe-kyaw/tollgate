namespace IV.WeightBridge {
    using System;
    using System.IO.Ports;
    using System.Reactive.Linq;
    using System.Reactive.Subjects;
    using System.Reactive.Disposables;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class WeightBridgeReader : IDisposable {
        private SerialPort serialPort;
        private IObservable<byte[]> dataStream;
        private IDisposable subscription;
        private byte startByte;
        private byte? stopByte;
        private int packetLength;
        private DataMode dataMode;
        private Func<byte[], bool> validatePacket;

        public WeightBridgeReader(string portName, int baudRate, byte startByte, byte stopByte, Func<byte[], bool> validatePacket) {
            this.startByte = startByte;
            this.stopByte = stopByte;
            this.dataMode = DataMode.StartStop;
            this.validatePacket = validatePacket;
            InitializeSerialPort(portName, baudRate);
        }

        public WeightBridgeReader(string portName, int baudRate, byte startByte, int packetLength, Func<byte[], bool> validatePacket) {
            this.startByte = startByte;
            this.packetLength = packetLength;
            this.dataMode = DataMode.StartLength;
            this.validatePacket = validatePacket;
            InitializeSerialPort(portName, baudRate);
        }

        private void InitializeSerialPort(string portName, int baudRate) {
            serialPort = new SerialPort(portName, baudRate);
            serialPort.Open();

            IObservable<byte> byteStream = Observable.Defer(() =>
                Observable.FromAsync(() => ReadSerialAsync(serialPort)))
                .Repeat()
                .Publish()
                .RefCount();

            dataStream = (dataMode == DataMode.StartStop && stopByte.HasValue)
                ? CreatePacketStreamStartStop(byteStream)
                : CreatePacketStreamStartLength(byteStream);

            dataStream = dataStream
                .Where(validatePacket) // Use external validation function
                .DistinctUntilChanged(new ByteArrayComparer()); // Filter out consecutive duplicate packets
        }

        private IObservable<byte[]> CreatePacketStreamStartStop(IObservable<byte> byteStream) {
            return byteStream
                .Buffer(() => byteStream
                    .StartWith((byte)0)
                    .Where(x => x == startByte || x == stopByte.Value)
                    .DistinctUntilChanged())
                .Select(bytes => bytes.ToArray())
                .Where(packet => packet.Length > 1 && packet[0] == startByte && stopByte.HasValue && packet[^1] == stopByte.Value);
        }

        private IObservable<byte[]> CreatePacketStreamStartLength(IObservable<byte> byteStream) {
            return byteStream
                .Buffer(() => byteStream.Where(x => x == startByte))
                .SelectMany(buffer => {
                    var packets = new List<byte[]>();
                    for (int i = 0; i < buffer.Count; i += packetLength) {
                        byte[] packet = new byte[packetLength];
                        Array.Copy(buffer.ToArray(), i, packet, 0, packetLength);
                        packets.Add(packet);
                    }
                    return packets;
                })
                .Where(packet => packet.Length == packetLength && packet[0] == startByte);
        }

        private async Task<byte> ReadSerialAsync(SerialPort sp) {
            byte[] buffer = new byte[1];
            await sp.BaseStream.ReadAsync(buffer, 0, 1);
            return buffer[0];
        }

        public IObservable<byte[]> GetWeightDataObservable() {
            return dataStream;
        }

        public void Dispose() {
            subscription?.Dispose();
            serialPort.Close();
            serialPort.Dispose();
        }
    }

    class ByteArrayComparer : IEqualityComparer<byte[]> {
        public bool Equals(byte[] x, byte[] y) {
            return x.SequenceEqual(y);
        }

        public int GetHashCode(byte[] obj) {
            return obj.Length; // Simplified, consider a better hashing algorithm for production
        }
    }


}
