using System;
using System.Windows.Forms;

namespace Perfil
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Habilitar estilos visuales de Windows
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Iniciar la aplicación con Form1
            // Puedes pasar un ID de servicio como parámetro si lo deseas
            Application.Run(new Form1(1)); // Ejemplo: cargar servicio con ID = 1
        }
    }
}