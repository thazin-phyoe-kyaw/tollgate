using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.ZKAnpr {
    public class LedLine {
        public string Text { get; set; }
        public LedTextColor Color { get; set; }
        public LedTextAlignment Alignment { get; set; }
        public bool IsBold { get; set; }

        public int FontSize { get; set; }
        public int Effect { get; set; }

        public LedLine(string text) {
            Text = text;
            Color = LedTextColor.Red;
            Alignment = LedTextAlignment.Center;
            IsBold = false;
            FontSize = 18;
            Effect = 0;
        }
    }

    public enum LedTextColor {
        Red = 0,
        Green = 1,
        Yellow = 2
    }

    public enum LedTextAlignment {
        Left = 0x0003,
        Right = 0x0005,
        Center = 0x0004
    }
}
