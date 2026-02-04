using System;
using System.Windows.Forms;
using SupportSystem.Desktop.Forms;

namespace SupportSystem.Desktop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}