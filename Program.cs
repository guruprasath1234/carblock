using System;
using System.Windows.Forms;

namespace CarGame
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize(); // works on .NET 6+
            Application.Run(new Form1());
        }
    }
}
