using Proyecto_Simulador;
using System;
using System.Windows.Forms;

namespace SimuladorConsumo
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal de la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // En lugar de Application.Run(new Form1()),
            // iniciamos con nuestro formulario de Login.
            Application.Run(new LoginForm());
        }
    }
}