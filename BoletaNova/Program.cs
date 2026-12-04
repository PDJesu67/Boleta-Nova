using System;
using System.Windows.Forms;

namespace BoletaNova
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal de Boleta Nova.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
