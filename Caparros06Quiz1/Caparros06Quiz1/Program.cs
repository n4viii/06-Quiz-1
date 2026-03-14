using System;
using System.Windows.Forms;

namespace WindowsFormsAppArrays
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start on Part 1 (you can change to Part 2 or 3 anytime)
            Application.Run(new FormPart1());
        }
    }
}