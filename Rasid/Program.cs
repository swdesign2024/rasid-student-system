using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Rasid
{
    class Program
    {
        [DllImport("kernel32.dll")]
        static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        const int SW_HIDE = 0; // لإخفاء النافذة
        const int SW_SHOW = 5; // لإظهار النافذة (إذا أردت لاحقًا)

        [STAThread]
        static void Main(string[] args)
        {
            // إخفاء نافذة الـ Console
            IntPtr handle = GetConsoleWindow();
            if (handle != IntPtr.Zero)
            {
                ShowWindow(handle, SW_HIDE);
            }

            // تشغيل واجهة التطبيق
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SplashScreenForm());
        }
    }
}
