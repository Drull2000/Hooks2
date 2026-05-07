using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;

namespace Hooks2
{
    public partial class Form1 : Form
    {
        private static IntPtr keyboardHookId = IntPtr.Zero;
        private static LowLevelKeyboardProc keyboardProc;

        private bool logging = false;

        private static IntPtr mouseHookId = IntPtr.Zero;
        private static LowLevelMouseProc mouseProc;

        Random rand = new Random();

        string logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt");

        public Form1()
        {
            InitializeComponent();

            File.WriteAllText(logFile, "Лог запущен:\n");

            keyboardProc = klava;
            keyboardHookId = ystanovklava(keyboardProc);

            mouseProc = mishka;
            mouseHookId = ystanovmishka(mouseProc);

            btnStartStop.Text = "Старт";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            okno(keyboardHookId);
            okno(mouseHookId);

            base.OnFormClosing(e);
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            logging = !logging;

            if (logging)
                btnStartStop.Text = "Стоп";
            else
                btnStartStop.Text = "Старт";
        }

        private IntPtr klava(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && logging)
            {
                int wmKeydown = 0x0100;

                if (wParam == (IntPtr)wmKeydown)
                {
                    int vkCode = Marshal.ReadInt32(lParam);

                    Keys key = (Keys)vkCode;

                    if ((Control.ModifierKeys & Keys.None) == Keys.None)
                    {
                        try
                        {
                            File.AppendAllText(logFile,
                            DateTime.Now.ToLongTimeString()
                            + " : "
                            + key
                            + Environment.NewLine);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
            }

            return sledhook(keyboardHookId, nCode, wParam, lParam);
        }

        private IntPtr mishka(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int wmLButtonDown = 0x0201;

                if (wParam == (IntPtr)wmLButtonDown)
                {
                    MSLLHOOKSTRUCT hook =
                        Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);

                    Point cursor = new Point(hook.pt.x, hook.pt.y);

                    Rectangle buttonRect =
                        new Rectangle(
                            btnRun.PointToScreen(Point.Empty),
                            btnRun.Size
                        );

                    if (buttonRect.Contains(cursor))
                    {
                        this.Invoke(new Action(() =>
                        {
                            int maxX = this.ClientSize.Width - btnRun.Width;
                            int maxY = this.ClientSize.Height - btnRun.Height;

                            btnRun.Left = rand.Next(0, maxX);
                            btnRun.Top = rand.Next(0, maxY);
                        }));

                        return (IntPtr)1;
                    }
                }
            }

            return sledhook(mouseHookId, nCode, wParam, lParam);
        }

        private static IntPtr ystanovklava(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return ystanovokna(
                    13,
                    proc,
                    modyl(curModule.ModuleName),
                    0
                );
            }
        }

        private static IntPtr ystanovmishka(LowLevelMouseProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                return ystanovokna(
                    14,
                    proc,
                    modyl(curModule.ModuleName),
                    0
                );
            }
        }

        private delegate IntPtr LowLevelKeyboardProc(
            int nCode,
            IntPtr wParam,
            IntPtr lParam
        );

        private delegate IntPtr LowLevelMouseProc(
            int nCode,
            IntPtr wParam,
            IntPtr lParam
        );

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public int mouseData;
            public int flags;
            public int time;
            public IntPtr dwExtraInfo;
        }
        [DllImport("user32.dll", EntryPoint = "SetWindowsHookEx")]
        private static extern IntPtr ystanovokna(
            int aydihook,
            Delegate lpfn,
            IntPtr hMod,
            uint dwThreadId
        );

        [DllImport("user32.dll", EntryPoint = "UnhookWindowsHookEx")]
        private static extern bool okno(IntPtr hhk);

        [DllImport("user32.dll", EntryPoint = "CallNextHookEx")]
        private static extern IntPtr sledhook(
            IntPtr hhk,
            int nCode,
            IntPtr wParam,
            IntPtr lParam
        );

        [DllImport("kernel32.dll", EntryPoint = "GetModuleHandle")]
        private static extern IntPtr modyl(string lpModuleName);
    }
}