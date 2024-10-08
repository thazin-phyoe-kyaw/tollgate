using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.ZKAnpr {

    // Text~Color~Bold~Alignment~FontSize|Text~Color~Bold~Alignment~FontSize
    // Full~Red~B~Center~12
    // Color -> Red, Green, Yellow
    // Bold -> B - bold, N - normal
    // Alignment -> Left, Right, Center

    public class LedMessage {
        public string Topic { get; }
        public string Message { get; }
        public List<LedLine> LedLines { get; }

        public LedMessage(string topic, string message) {
            Topic = topic;// msg.Topic;
            Message = message; //msg.ConvertPayloadToString();
            LedLines = new List<LedLine>();
            ParseMessage();
        }

        private void ParseMessage() {
            foreach (var msg in Message.Split("|")) {
                var msgParts = msg.Split("~");
                var text = msgParts[0];

                var ledLine = new LedLine(text);

                for (var i = 1; i < msgParts.Length; i++) {
                    var msgPart = msgParts[i];

                    switch (i) {
                        case 1: {
                                if (Enum.TryParse(msgPart, out LedTextColor color)) {
                                    ledLine.Color = color;
                                }
                                break;
                            }
                        case 2: {
                                var part3 = msgPart.ToUpper();
                                ledLine.IsBold = part3 == "B" | part3 == "BOLD";
                                break;
                            }
                        case 3: {
                                if (Enum.TryParse(msgPart, out LedTextAlignment alignment)) {
                                    ledLine.Alignment = alignment;
                                }
                                break;
                            }
                        case 4: {
                                if (int.TryParse(msgPart, out var size)) {
                                    ledLine.FontSize = size;
                                }
                                break;
                            }
                    }
                }
                LedLines.Add(ledLine);
            }
            Console.WriteLine(LedLines);
        }
    }
}
