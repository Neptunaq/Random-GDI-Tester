using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Threading;

class Program
{
    [DllImport("user32.dll")]
    static extern IntPtr GetDC(IntPtr hWnd);

    [DllImport("user32.dll")]
    static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

    [DllImport("gdi32.dll")]
    static extern bool PatBlt(IntPtr hdc, int x, int y, int w, int h, int rop);

    [DllImport("gdi32.dll")]
    static extern bool BitBlt(
        IntPtr hdcDest, int xDest, int yDest, int w, int h,
        IntPtr hdcSrc, int xSrc, int ySrc, int rop);

    const int DSTINVERT = 0x00550009;
    const int SRCCOPY  = 0x00CC0020;

    [STAThread]
    static void Main()
    {
        // Original dialog
        DialogResult result = MessageBox.Show(
            "This application tests basic gdi32.dll functions and will close automatically after these 3 GDI Payloads",
            "Quick warning",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.None,
            MessageBoxDefaultButton.Button1
        );

        if (result != DialogResult.OK)
            return; // Exit if Cancel or closed

        Thread.Sleep(800);

        IntPtr hdc = GetDC(IntPtr.Zero);
        int w = Screen.PrimaryScreen.Bounds.Width;
        int h = Screen.PrimaryScreen.Bounds.Height;

        // Payload 1: invert screen
        PatBlt(hdc, 0, 0, w, h, DSTINVERT);
        Thread.Sleep(500);

        // Payload 2: slight shift copy
        BitBlt(hdc, 8, 8, w - 16, h - 16, hdc, 0, 0, SRCCOPY);
        Thread.Sleep(500);

        // Payload 3: invert again
        PatBlt(hdc, 0, 0, w, h, DSTINVERT);
        Thread.Sleep(500);

        ReleaseDC(IntPtr.Zero, hdc);
    }
}
