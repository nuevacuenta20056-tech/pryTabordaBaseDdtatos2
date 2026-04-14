using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace pryTabordaBaseDdtatos
{
    public class ConexionAccess
    {
        private OleDbConnection conexion;
        private string rutaBaseDatos;

        public ConexionAccess(string ruta = "BaseDdatos.accdb")
        {
            rutaBaseDatos = ruta;
        }

        public bool Conectar()
        {
            try
            {
                string cadenaConexion = ObtenerCadenaConexion();
                conexion = new OleDbConnection(cadenaConexion);
                conexion.Open();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message + "\n\nSolución: Asegúrate de tener instalado 'Microsoft Access Database Engine 2016 Redistributable'",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private string ObtenerCadenaConexion()
        {
            // Intentar con ACE (Access 2007 y posteriores)
            if (rutaBaseDatos.EndsWith(".accdb", StringComparison.OrdinalIgnoreCase))
            {
                return $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={Path.GetFullPath(rutaBaseDatos)}";
            }
            // Intentar con Jet (Access 2000-2003)
            else if (rutaBaseDatos.EndsWith(".mdb", StringComparison.OrdinalIgnoreCase))
            {
                return $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={Path.GetFullPath(rutaBaseDatos)}";
            }
            else
            {
                return $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={Path.GetFullPath(rutaBaseDatos)}";
            }
        }

        public void Desconectar()
        {
            if (conexion != null && conexion.State == ConnectionState.Open)
            {
                conexion.Close();
                conexion.Dispose();
            }
        }

        public DataTable ObtenerTablas()
        {
            try
            {
                DataTable tablas = conexion.GetSchema("Tables");
                return tablas;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener tablas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public DataTable EjecutarConsulta(string consulta)
        {
            try
            {
                OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                return tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar consulta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public bool EjecutarComando(string comando)
        {
            try
            {
                OleDbCommand cmd = new OleDbCommand(comando, conexion);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar comando: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public OleDbConnection ObtenerConexion()
        {
            return conexion;
        }

        public bool EstaConectado()
        {
            return conexion != null && conexion.State == ConnectionState.Open;
        }
    }
}
