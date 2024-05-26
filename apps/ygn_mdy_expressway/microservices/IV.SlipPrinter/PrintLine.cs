using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.SlipPrinter {
    public class PrintLine {
        public string LeftSideText { get; }
        public string RightSideText { get; }
        public string CenterText { get; }
        public string Separator { get; }
        public FontType FontType { get; set; }
        public int FontSize { get; set; }
        public bool IsBold { get; set; }
        public PrintLineType PrintLineType { get; }

        public PrintLine() {
            PrintLineType = PrintLineType.Line;
        }

        public PrintLine(string leftSideText) : this(leftSideText, "") {
        }

        public PrintLine(string leftSideText, string rightSideText, string separator = " ", FontType fontType = FontType.BarlowCondensed) {
            LeftSideText = leftSideText;
            RightSideText = rightSideText ?? "";
            FontType = fontType;

            FontSize = FontType == FontType.BarlowCondensed ? 9 : 8;
            IsBold = FontType == FontType.PyiHtaungSu;

            PrintLineType = PrintLineType.Text;
            Separator = separator;
        }
    }

    public enum PrintLineType {
        Text,
        Line,
        QR
    }
}
