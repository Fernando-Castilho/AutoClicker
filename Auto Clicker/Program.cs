using System.Runtime.InteropServices;

namespace Auto_Clicker
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, IntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Thread activator = new Thread(Activator);
            activator.IsBackground = true;
            activator.Start();

            Thread clicker = new Thread(Clicker);
            clicker.IsBackground = true;
            clicker.Start();
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        static void MouseClick()
        {
            mouse_event(Vars.ClickLeftDown, 0, 0, 0, IntPtr.Zero);

            mouse_event(Vars.ClickLeftUp, 0, 0, 0, IntPtr.Zero);
        }

        static void Activator()
        {
            while (true)
            {
                if (GetAsyncKeyState(Vars.ActivateButton) < 0)
                {
                    Vars.Enabled = !Vars.Enabled;
                    Thread.Sleep(300);
                }
            }
        }

        static void Clicker()
        {
            while (true)
            {
                if (Vars.Enabled)
                {
                    MouseClick();
                    Thread.Sleep(Vars.ClickInterval);
                }
            }
        }
    }
}