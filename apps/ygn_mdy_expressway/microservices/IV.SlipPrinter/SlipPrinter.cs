using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IV.LocalFont;
using Serilog;

namespace IV.SlipPrinter {
    public class SlipPrinter {
        private readonly StringFormat _centerFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        private readonly StringFormat _leftAlignFormat = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
        private readonly StringFormat _rightAlignFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        private readonly Brush _textBrush = Brushes.Black;

        private float _paperWidth = 280.0F;
        private Font _phs10B = FontLib.Instance.GetPyiHtaungSuFont(10, FontStyle.Bold);
        private Font _blc11 = FontLib.Instance.GetBarlowCondensedFont(11);
        private Font _courier10 = new Font("Courier New", 11);
        private readonly Font[] _fonts;

        private const string _line = "--------------------------------";

        private readonly List<PrintLine> _printLines;
        private readonly string _qrText;
        private readonly Bitmap _logo;
        private readonly string _printer_name;

        private float _currentY = 0;
        private Graphics _graphics;

        public SlipPrinter(List<PrintLine> printLines, int printerType, Bitmap logo = null, string printer_name = "") {
            _printLines = printLines;
            _logo = logo;
            _printer_name = printer_name;

            if (printerType == 2) {
                _paperWidth = 180.0F;
                _phs10B = FontLib.Instance.GetPyiHtaungSuFont(8, FontStyle.Bold);
                _blc11 = FontLib.Instance.GetBarlowCondensedFont(8);
                _courier10 = new Font("Courier New", 8);
            }

            var qrTextLine = _printLines.Find(pl => pl.LeftSideText == "_QR_");
            if (qrTextLine != null) {
                _qrText = qrTextLine.RightSideText;
                _printLines.Remove(qrTextLine);
            }

            _fonts = new[] { _phs10B, _blc11, _courier10 };
        }

        public void PrintAsync() {
            Task.Run(Print);
        }

        public void Print() {
            try {
                var doc = new PrintDocument();
                if (!string.IsNullOrEmpty(_printer_name)) {
                    doc.PrinterSettings.PrinterName = _printer_name;
                }

                doc.PrintPage += (o, args) => PrintSlip(args);
                doc.Print();
            }
            catch (Exception ex) {
                Log.Error(ex, ex.Message);
            }
        }

        private void PrintSlip(PrintPageEventArgs args) {
            try {
                _graphics = args.Graphics;
                var font = _fonts[0];
                foreach (var printLine in _printLines) {
                    if (printLine.PrintLineType == PrintLineType.Text) {
                        var f = new Font(font.Name, printLine.FontSize, printLine.IsBold ? FontStyle.Bold : FontStyle.Regular );
                        if (string.IsNullOrWhiteSpace(printLine.LeftSideText) && string.IsNullOrWhiteSpace(printLine.RightSideText)) {
                            DrawString(printLine, f, "");
                        }
                        else if (string.IsNullOrWhiteSpace(printLine.LeftSideText) && !string.IsNullOrWhiteSpace(printLine.RightSideText)) {
                            var lines = printLine.RightSideText.Split(Environment.NewLine);
                            foreach (var line in lines) {
                                DrawString(printLine, f, line);
                            }
                        }
                        else if (!string.IsNullOrWhiteSpace(printLine.LeftSideText) && string.IsNullOrWhiteSpace(printLine.RightSideText)) {
                            var lines = printLine.LeftSideText.Split(Environment.NewLine);
                            foreach (var line in lines) {
                                DrawString(printLine, f, line);
                            }
                        }
                        else {
                            DrawString(printLine, f, printLine.LeftSideText, printLine.RightSideText, printLine.Separator);
                        }
                    }
                    else if (printLine.PrintLineType == PrintLineType.Line) {
                        DrawLine();
                    }
                }

                if (!string.IsNullOrWhiteSpace(_qrText)) {
                    DrawQRCode(_qrText, _logo);
                    DrawString(null, font, "ပျောက်ဆုံး ပျက်စီးပါက ထပ်မံပေးဆောင်ရမည်");
                    //DrawString(font, "ထပ်မံပေးဆောင်ရမည်");
                }
            }
            catch (Exception ex) {
                Log.Error(ex, ex.Message);
            }
            finally {
                _graphics = null;
                _currentY = 0;
            }
        }

        private void DrawString(PrintLine? printLine, Font font, string text) {
            var lineHeight = font.GetHeight();
            if (printLine?.FontType == FontType.PyiHtaungSu) {
                lineHeight = lineHeight * 1.5F;
            }
            else {
                lineHeight = lineHeight * 1.2F;
            }
            var textRect = new RectangleF(0, _currentY, _paperWidth, lineHeight);
            _graphics.DrawString(text, font, _textBrush, textRect, _centerFormat);
            _currentY += lineHeight;
        }

        private void DrawString(PrintLine? printLine, Font font, string text1, string text2, string separator = " :") {
            var lineHeight = font.GetHeight();
            if (printLine?.FontType == FontType.PyiHtaungSu) {
                lineHeight = lineHeight * 1.5F;
            }
            else {
                lineHeight = lineHeight * 1.2F;
            }

            // Measure the width of the left-side text
            var text1Width = _graphics.MeasureString($"{text1}{separator}", font).Width;

            // Calculate the width of the right-side text
            var text2Width = _graphics.MeasureString(text2, font).Width;

            // Calculate the available width for the left-side text
            var availableWidth = _paperWidth - text2Width - 10; // 10 is for spacing

            // Limit the width of the left-side text to the available width
            var leftRectWidth = Math.Min(availableWidth, text1Width);
            var rightRectWidth = _paperWidth - leftRectWidth;

            var textRect = new RectangleF(0, _currentY, leftRectWidth, lineHeight);
            _graphics.DrawString($"{text1}{separator}", font, _textBrush, textRect, _leftAlignFormat);

            textRect = new RectangleF(leftRectWidth, _currentY, rightRectWidth, lineHeight);
            _graphics.DrawString(text2, font, _textBrush, textRect, _rightAlignFormat);

            _currentY += lineHeight;
        }

        //private void DrawString2(Font font, string text1, string text2, string text3, string separator = " :") {
        //    var lineHeight = font.GetHeight();

        //    // Measure the width of the left-side text
        //    var text1Width = _graphics.MeasureString($"{text1}{separator}", font).Width;

        //    // Measure the width of the center text
        //    var text3Width = _graphics.MeasureString(text3, font).Width;

        //    // Calculate the width of the right-side text
        //    var text2Width = _graphics.MeasureString(text2, font).Width;

        //    // Calculate the available width for the left-side text
        //    var availableWidth = _paperWidth - text2Width - text3Width - 20; // 20 is for spacing

        //    // Limit the width of the left-side text to the available width
        //    var leftRectWidth = Math.Min(availableWidth, text1Width);
        //    var centerRectWidth = text3Width;
        //    var rightRectWidth = _paperWidth - leftRectWidth - centerRectWidth;

        //    var textRect = new RectangleF(0, _currentY, leftRectWidth, lineHeight);
        //    _graphics.DrawString($"{text1}{separator}", font, _textBrush, textRect, _leftAlignFormat);

        //    textRect = new RectangleF(leftRectWidth, _currentY, centerRectWidth, lineHeight);
        //    _graphics.DrawString(text3, font, _textBrush, textRect, _centerFormat);

        //    textRect = new RectangleF(leftRectWidth + centerRectWidth, _currentY, rightRectWidth, lineHeight);
        //    _graphics.DrawString(text2, font, _textBrush, textRect, _rightAlignFormat);

        //    _currentY += lineHeight;
        //}

        private void DrawLine() {
            var lineHeight = _courier10.GetHeight() / 2;
            var textRect = new RectangleF(0, _currentY, _paperWidth, lineHeight);
            _graphics.DrawString(_line, _courier10, _textBrush, textRect, _centerFormat);
            _currentY += lineHeight;
        }

        private void DrawQRCode(string qrText, Bitmap logo = null) {
            var qrCodeImage = QRCodeCreator.GetQRCode(qrText, logo);
            _graphics.DrawImage(qrCodeImage, 80, _currentY, 100, 100);
            _currentY += 105;
        }
    }
}
