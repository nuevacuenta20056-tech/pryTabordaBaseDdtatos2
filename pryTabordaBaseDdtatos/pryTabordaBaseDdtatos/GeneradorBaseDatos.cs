using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace pryTabordaBaseDdtatos
{
    public class GeneradorBaseDatos
    {
        public static void CrearBaseDatos(string rutaBaseDatos)
        {
            try
            {
                string cadenaConexion = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={rutaBaseDatos}";
                
                using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
                {
                    conexion.Open();

                    // Crear tabla Pacientes
                    string crearTabla = @"
                        CREATE TABLE Pacientes (
                            ID AUTOINCREMENT PRIMARY KEY,
                            Nombre TEXT(100) NOT NULL,
                            Cedula TEXT(20) NOT NULL,
                            Diagnostico MEMO,
                            FechaRegistro DATE DEFAULT Now()
                        )
                    ";

                    OleDbCommand cmd = new OleDbCommand(crearTabla, conexion);
                    cmd.ExecuteNonQuery();

                    // Insertar datos de ejemplo
                    string[] ejemplosPacientes = new string[]
                    {
                        "INSERT INTO Pacientes (Nombre, Cedula, Diagnostico) VALUES ('Juan Pérez', '12345678', 'Hipertensión Arterial')",
                        "INSERT INTO Pacientes (Nombre, Cedula, Diagnostico) VALUES ('María García', '87654321', 'Diabetes Tipo 2')",
                        "INSERT INTO Pacientes (Nombre, Cedula, Diagnostico) VALUES ('Carlos López', '11111111', 'Infección Respiratoria')",
                        "INSERT INTO Pacientes (Nombre, Cedula, Diagnostico) VALUES ('Ana Martínez', '22222222', 'Gastritis Crónica')",
                        "INSERT INTO Pacientes (Nombre, Cedula, Diagnostico) VALUES ('Roberto Sánchez', '33333333', 'Artritis Reumatoide')"
                    };

                    foreach (string insert in ejemplosPacientes)
                    {
                        cmd = new OleDbCommand(insert, conexion);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Base de datos creada exitosamente con datos de ejemplo.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
