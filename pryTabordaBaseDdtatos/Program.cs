using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTabordaBaseDdtatos
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Verificar si la base de datos existe, si no, crearla
            if (!File.Exists("BaseDdatos.accdb"))
            {
                GeneradorBaseDatos.CrearBaseDatos("BaseDdatos.accdb");
            }

            Application.Run(new FrmClinica());
        }
    }
}
