using App2_ArregloMultidimensional.Forms;

namespace App2_ArregloMultidimensional
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmMatriz());
        }
    }
}
