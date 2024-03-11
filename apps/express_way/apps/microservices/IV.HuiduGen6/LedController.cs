using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;

namespace IV.HuiduGen6; 
//Text style. 0 - 8,
//0x0000 Align upper left,
//0x0001 Align upper center,
//0x0002 Align upper right,
//0x0003 Align left center,
//0x0004 Align horizontal and vertical center,
//0x0005 Align right Center,
//0x0006 Align left lower,
//0x0007 Align lower center,
//0x0008 Align lower right

//Font attributes:
//0x0100 Bold  
//0x0200 Italic 
//0x0400 Underlined
//(font attributes, and alignment can be a combination) 
//for example: 0x0004 | 0x0100 | 0x0200(centered in bold and underlined)

public class LedController {
    private const int _nSendType = 0; // IP
    private readonly IntPtr _pSendParams;
    private readonly Size _size;
    private readonly int _lineHeight;
    private readonly int _screenColor; //Screen color. 0 single color, 1 dual color, 2 tricolor.
    private readonly int _grayLevel; //Gray levels. 1,2,3,4,5,6,7,8 (default is 1)
    private readonly int _cardType;

    /*
    Control card type, the default value is 0.
    Fourth generations cards:
    A40 20, A41 21, A40S 38, A40K 41, Q40 23, Q41 24, U40 26, U41 27,
    X40 28, X41 29, X42 30,  X43  39, X53 43, E40 31, E41 32, E42 33,
    E43 34, E53 37, W40 35,  W40A 42, W42 36

    Sixth generations cards:
    S61 64, S62 45, S63 51, S64 54, S65 61
    E61 65, E62 58, E63 47，E64 50, E65 57, E66 66
    U60 62, U61 52, U62 53, U63 46, U64 63, U6A 48, U6B 60
    W61 56, W62 49, W63 59,W64 55
    */

    public LedController(string ip, Size size, int lineheight, int screenColor = 1, int cardType = 58, int grayLevel = 1) {
        _pSendParams = Marshal.StringToHGlobalUni(ip);
        _size = size;
        _lineHeight = lineheight;
        _screenColor = screenColor;
        _cardType = cardType;
        _grayLevel = grayLevel;
    }

    private void DisplayTextInternal(List<LedLine> ledLines) {
        var pNULL = new IntPtr(0);

        int errorCode = -1;
        // 1. Create a screen
        int nWidth = _size.Width;
        int nHeight = _size.Height;

        int nRe = CSDKExport.Hd_CreateScreen(nWidth, nHeight, _screenColor, _grayLevel, _cardType, pNULL, 0);
        if (nRe != 0) {
            errorCode = CSDKExport.Hd_GetSDKLastError();
            return;
        }

        // 2. Add program to screen
        int nProgramID = CSDKExport.Hd_AddProgram(pNULL, 0, 0, pNULL, 0);
        if (nProgramID == -1) {
            errorCode = CSDKExport.Hd_GetSDKLastError();
            return;
        }
        Debug.WriteLine("Program Id : " + nProgramID);


        var lineHeight = _lineHeight;
        var lineCount = _size.Height / lineHeight;

        var lineCountToDisplay = Math.Min(lineCount, ledLines.Count);


        for (var i = 0; i < lineCountToDisplay; i++) {
            PrepareLine(nProgramID, ledLines[i], i, lineHeight);
        }

        // 5. Send to device 
        nRe = CSDKExport.Hd_SendScreen(_nSendType, _pSendParams, pNULL, pNULL, 0);
        if (nRe != 0) {
            errorCode = CSDKExport.Hd_GetSDKLastError();
        }
    }

    private int PrepareLine(int nProgramID, LedLine line, int lineNo, int lineHeight) {
        var nullPtr = new IntPtr(0);
        int errorCode = -1;
        int x = 0;
        int y = lineNo * lineHeight;
        int nAreaWidth = _size.Width;
        int nAreaHeight = lineHeight;

        // 3. Add Area to program
        var areaId = CSDKExport.Hd_AddArea(nProgramID, x, y, nAreaWidth, nAreaHeight, nullPtr, 0, 0, nullPtr, 0);
        if (areaId == -1) {
            errorCode = CSDKExport.Hd_GetSDKLastError();
            return errorCode;
        }

        var textColor = GetTextColor(line.Color);

        // 4.Add text AreaItem to Area
        IntPtr pText = Marshal.StringToHGlobalUni(line.Text);
        IntPtr pFontName = Marshal.StringToHGlobalUni("Arial");

        var nTextStyle = (int)line.Alignment; // align center - 0x0004, bold - 0x0100
        if (line.IsBold) {
            nTextStyle |= 0x0100;
        }

        var areaItemId = CSDKExport.Hd_AddSimpleTextAreaItem(areaId, pText, textColor, 0, nTextStyle, pFontName, line.FontSize, line.Effect, 30, 201, 3, nullPtr, 0);
        if (areaItemId == -1) {
            Marshal.FreeHGlobal(pText);
            Marshal.FreeHGlobal(pFontName);
            errorCode = CSDKExport.Hd_GetSDKLastError();
            return errorCode;
        }

        Marshal.FreeHGlobal(pText);
        Marshal.FreeHGlobal(pFontName);

        return errorCode;
    }

    private int GetTextColor(LedTextColor textColor) {
        if (textColor == LedTextColor.Red) {
            return CSDKExport.Hd_GetColor(255, 0, 0);
        }

        if (textColor == LedTextColor.Green) {
            return CSDKExport.Hd_GetColor(0, 255, 0);
        }

        if (textColor == LedTextColor.Yellow) {
            return CSDKExport.Hd_GetColor(255, 255, 0);
        }

        //default = red 
        return CSDKExport.Hd_GetColor(255, 0, 0);
    }

    public async void DisplayText(List<LedLine> ledLines) {
        try {
            DisplayTextInternal(ledLines);
        }
        catch (Exception ex) {
            // ignored
        }
    }

    public void SwitchProgram() {
        try {
            var ret = CSDKExport.Cmd_SwitchProgram(_nSendType, _pSendParams, 1, IntPtr.Zero);
        }
        catch (Exception ex) {
            // ignored
        }
    }

    ~LedController() {
        Marshal.FreeHGlobal(_pSendParams);
    }
}