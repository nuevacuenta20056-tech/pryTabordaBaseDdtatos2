using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTabordaBaseDdtatos
{
    public partial class Form1 : Form
    {
        private ConexionAccess conexion;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conexion = new ConexionAccess("BaseDdatos.accdb");
        }

        private void btnExaminar_Click(object sender, EventArgs e)
        {
            if (!conexion.EstaConectado())
            {
                if (!conexion.Conectar())
                {
                    lblEstado.Text = "Estado: Desconectado";
                    lblEstado.ForeColor = Color.Red;
                    return;
                }
            }

            lblEstado.Text = "Estado: Conectado";
            lblEstado.ForeColor = Color.Green;

            CargarTablas();
        }

        private void CargarTablas()
        {
            try
            {
                DataTable tablas = conexion.ObtenerTablas();
                cmbTablas.Items.Clear();

                if (tablas != null)
                {
                    foreach (DataRow fila in tablas.Rows)
                    {
                        string nombreTabla = fila["TABLE_NAME"].ToString();
                        if (!nombreTabla.StartsWith("MSys"))
                        {
                            cmbTablas.Items.Add(nombreTabla);
                        }
                    }

                    if (cmbTablas.Items.Count > 0)
                    {
                        cmbTablas.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tablas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbTablas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTablas.SelectedItem != null && conexion.EstaConectado())
            {
                string tabla = cmbTablas.SelectedItem.ToString();
                CargarDatos(tabla);
            }
        }

        private void CargarDatos(string tabla)
        {
            try
            {
                string consulta = $"SELECT * FROM [{tabla}]";
                DataTable datos = conexion.EjecutarConsulta(consulta);

                if (datos != null)
                {
                    dataGridView1.DataSource = datos;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            pnlAgregar.Visible = !pnlAgregar.Visible;

            if (pnlAgregar.Visible)
            {
                LimpiarCampos();
            }
        }

        private void LimpiarCampos()
        {
            txtNombrePaciente.Clear();
            txtCedula.Clear();
            txtDiagnostico.Clear();
            txtNombrePaciente.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombrePaciente.Text) || 
                string.IsNullOrWhiteSpace(txtCedula.Text) || 
                string.IsNullOrWhiteSpace(txtDiagnostico.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!conexion.EstaConectado())
            {
                if (!conexion.Conectar())
                {
                    MessageBox.Show("No se pudo conectar a la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            try
            {
                string nombre = txtNombrePaciente.Text.Replace("'", "''");
                string cedula = txtCedula.Text.Replace("'", "''");
                string diagnostico = txtDiagnostico.Text.Replace("'", "''");

                string consulta = $"INSERT INTO Pacientes (Nombre, Cedula, Diagnostico) VALUES ('{nombre}', '{cedula}', '{diagnostico}')";

                if (conexion.EjecutarComando(consulta))
                {
                    MessageBox.Show("Paciente agregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    pnlAgregar.Visible = false;

                    if (cmbTablas.SelectedItem != null && cmbTablas.SelectedItem.ToString() == "Pacientes")
                    {
                        CargarDatos("Pacientes");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar paciente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
