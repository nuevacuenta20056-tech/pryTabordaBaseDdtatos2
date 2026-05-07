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
    public partial class FrmClinica : Form
    {
        // campo: 'conexion' -> instancia de ConexionAccess que maneja la conexión a la base de datos Access
        private ConexionAccess conexion;

        // Constructor del formulario
        public FrmClinica()
        {
            InitializeComponent();
        }

        // Evento Load del formulario
        // parámetros: 'sender' (object) -> control que disparó el evento
        //             'e' (EventArgs) -> información adicional del evento (vacía en Load)
        private void Form1_Load(object sender, EventArgs e)
        {
            // inicializa la conexión indicando el nombre del archivo de la base de datos
            conexion = new ConexionAccess("BaseDdatos.accdb");
        }

        // Evento click del botón 'Examinar'
        // parámetros: 'sender' (object) -> botón que se clickeó
        //             'e' (EventArgs) -> información del evento click
        private void btnExaminar_Click(object sender, EventArgs e)
        {
            // Si no está conectado, intenta conectar
            if (!conexion.EstaConectado())
            {
                // conexion.Conectar() devuelve bool indicando si la conexión fue exitosa
                if (!conexion.Conectar())
                {
                    // Actualiza lblEstado (Label) para indicar estado de conexión
                    lblEstado.Text = "Estado: Desconectado";
                    lblEstado.ForeColor = Color.Red;
                    return;
                }
            }

            // Si llegó aquí, está conectado
            lblEstado.Text = "Estado: Conectado";
            lblEstado.ForeColor = Color.Green;

            // Carga las tablas de la base de datos en el ComboBox
            CargarTablas();
        }

        // Método para cargar nombres de tablas
        private void CargarTablas()
        {
            try
            {
                // Obtiene DataTable con metadatos de las tablas
                DataTable tablas = conexion.ObtenerTablas();
                // Limpia los ítems actuales del ComboBox 'cmbTablas'
                cmbTablas.Items.Clear();

                if (tablas != null)
                {
                    // Recorre las filas del DataTable
                    foreach (DataRow fila in tablas.Rows)
                    {
                        // 'TABLE_NAME' es la columna que contiene el nombre de la tabla
                        string nombreTabla = fila["TABLE_NAME"].ToString();
                        // Filtra las tablas del sistema que empiezan con 'MSys'
                        if (!nombreTabla.StartsWith("MSys"))
                        {
                            cmbTablas.Items.Add(nombreTabla);
                        }
                    }

                    // Si hay tablas, selecciona la primera
                    if (cmbTablas.Items.Count > 0)
                    {
                        cmbTablas.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Muestra mensaje de error si falla la carga
                MessageBox.Show("Error al cargar tablas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento al cambiar la selección del ComboBox de tablas
        // parámetros: 'sender' (object) -> cmbTablas
        //             'e' (EventArgs) -> datos del evento
        private void cmbTablas_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Verifica que haya un ítem seleccionado y la conexión activa
            if (cmbTablas.SelectedItem != null && conexion.EstaConectado())
            {
                // 'tabla' contiene el nombre de la tabla seleccionada (string)
                string tabla = cmbTablas.SelectedItem.ToString();
                // Carga los datos de la tabla seleccionada en el DataGridView
                CargarDatos(tabla);
            }
        }

        // Método para cargar datos de una tabla en el DataGridView
        private void CargarDatos(string tabla)
        {
            try
            {
                // Construye la consulta SQL (SELECT * FROM [tabla])
                string consulta = $"SELECT * FROM [{tabla}]";
                // Ejecuta la consulta y obtiene un DataTable con los resultados
                DataTable datos = conexion.EjecutarConsulta(consulta);

                if (datos != null)
                {
                    // Asigna el DataTable como origen de datos del DataGridView
                    dataGridView1.DataSource = datos;
                }
            }
            catch (Exception ex)
            {
                // Muestra mensaje de error si falla la consulta
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento click del botón 'Agregar' que muestra/oculta el panel de agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Alterna la visibilidad del panel 'pnlAgregar'
            pnlAgregar.Visible = !pnlAgregar.Visible;

            // Si se muestra, limpia los campos para ingresar un nuevo paciente
            if (pnlAgregar.Visible)
            {
                LimpiarCampos();
            }
        }

        // Método que limpia los TextBox del formulario de agregar paciente
        private void LimpiarCampos()
        {
            // Borra el texto de los campos
            txtNombrePaciente.Clear(); // TextBox para el nombre del paciente
            txtCedula.Clear(); // TextBox para la cédula
            txtDiagnostico.Clear(); // TextBox para el diagnóstico
            // Pone el foco en el primer campo
            txtNombrePaciente.Focus();
        }

        // Evento click del botón que guarda el nuevo paciente (en el código original el nombre es btnLimpiar_Click)
        // valida los campos, construye la consulta INSERT y la ejecuta
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Validación: los tres campos no deben estar vacíos
            if (string.IsNullOrWhiteSpace(txtNombrePaciente.Text) || 
                string.IsNullOrWhiteSpace(txtCedula.Text) || 
                string.IsNullOrWhiteSpace(txtDiagnostico.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Asegura que la conexión esté abierta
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
                // Lee los valores ingresados y reemplaza "'" por "''" para evitar errores en la cadena SQL
                string nombre = txtNombrePaciente.Text.Replace("'", "''"); // nombre: valor para la columna Nombre
                string cedula = txtCedula.Text.Replace("'", "''"); // cedula: valor para la columna Cedula
                string diagnostico = txtDiagnostico.Text.Replace("'", "''"); // diagnostico: valor para la columna Diagnostico

                // Construye la consulta INSERT usando los valores escapados
                string consulta = $"INSERT INTO Pacientes (Nombre, Cedula, Diagnostico) VALUES ('{nombre}', '{cedula}', '{diagnostico}')";

                // Ejecuta el comando; EjecutarComando devuelve bool indicando éxito
                if (conexion.EjecutarComando(consulta))
                {
                    MessageBox.Show("Paciente agregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Limpia campos y oculta el panel de agregar
                    LimpiarCampos();
                    pnlAgregar.Visible = false;

                    // Si el ComboBox está mostrando la tabla 'Pacientes', recarga los datos para reflejar el nuevo registro
                    if (cmbTablas.SelectedItem != null && cmbTablas.SelectedItem.ToString() == "Pacientes")
                    {
                        CargarDatos("Pacientes");
                    }
                }
            }
            catch (Exception ex)
            {
                // Muestra mensaje si ocurre un error al insertar
                MessageBox.Show("Error al agregar paciente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
