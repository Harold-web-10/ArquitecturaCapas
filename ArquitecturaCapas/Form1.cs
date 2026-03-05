using CapaDatos;
using CapaEntidad;
using System.Data;
using System.Windows.Forms;


namespace ArquitecturaCapas
{
    public partial class Form1 : Form
    {
        CECita ocita = new CECita();
       
        public Form1()
        {
            InitializeComponent();
        }

        private void conectar_Click(object sender, EventArgs e)
        {
            try
            {
                Conexion con = new Conexion();
                var cn = con.conectar("ConexionDB");

                if (cn.State == System.Data.ConnectionState.Open)
                {
                    MessageBox.Show("✅ Conexión exitosa a la base de datos!",
                                    "Conexión", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al conectar: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCita_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos
                if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" ||
                    textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "")
                {
                    MessageBox.Show("⚠ Debe llenar todos los campos");
                    return;
                }

                CECita ocita = new CECita();

                ocita.Cod_cita = int.Parse(textBox1.Text);
                ocita.Fecha = Convert.ToDateTime(textBox2.Text);
                ocita.Hora = TimeSpan.Parse(textBox3.Text);
                ocita.Id_paciente = int.Parse(textBox4.Text);
                ocita.Id_medico = int.Parse(textBox5.Text);
                ocita.Valor = int.Parse(textBox6.Text);
                ocita.Diagnostico = textBox7.Text;
                ocita.Nom_acompanante = textBox8.Text;
                ocita.Activo = 1;

                CDCita ocd = new CDCita();

                bool resultado = ocd.Guardar_cita(ocita);

                if (resultado)
                {
                    MessageBox.Show("✅ Cita creada correctamente");

                    // Limpiar campos
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox6.Clear();
                    textBox7.Clear();
                    textBox8.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }
        }

        private void actualizar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que los campos obligatorios no estén vacíos
                if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                    string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox3.Text) ||
                    string.IsNullOrWhiteSpace(textBox4.Text) ||
                    string.IsNullOrWhiteSpace(textBox5.Text) ||
                    string.IsNullOrWhiteSpace(textBox6.Text))
                {
                    MessageBox.Show("⚠ Debe llenar todos los campos obligatorios (Código, Fecha, Hora, Paciente, Médico, Valor).",
                                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear objeto CECita
                CECita ocita = new CECita();

                // Asignar datos de los TextBox
                ocita.Cod_cita = int.Parse(textBox1.Text.Trim());                 // int
                ocita.Fecha = DateTime.Parse(textBox2.Text.Trim());               // DateTime
                ocita.Hora = TimeSpan.Parse(textBox3.Text.Trim());                // TimeSpan
                ocita.Id_paciente = int.Parse(textBox4.Text.Trim());              // int
                ocita.Id_medico = int.Parse(textBox5.Text.Trim());                // int

                // Convertir Valor y validar
                if (!int.TryParse(textBox6.Text.Trim(), out int valor))
                {
                    MessageBox.Show("⚠ Ingrese un valor numérico válido para la cita.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ocita.Valor = valor;

                // Otros campos opcionales
                ocita.Diagnostico = textBox7.Text.Trim();
                ocita.Nom_acompanante = textBox8.Text.Trim();
                ocita.Activo = 1;

                // Llamar al método de actualización
                CDCita ocd = new CDCita();
                bool resultado = ocd.Actualizar_cita(ocita);

                if (resultado)
                {
                    MessageBox.Show("✅ Cita actualizada correctamente!",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Limpiar TextBox si deseas
                    // textBox1.Clear(); textBox2.Clear(); ... textBox8.Clear();
                }
            }
            catch (FormatException fe)
            {
                MessageBox.Show("❌ Error de formato en Fecha, Hora o Valor: " + fe.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void anular_Click(object sender, EventArgs e)
        {
            try
            {
                CECita ocita = new CECita();
                ocita.Cod_cita = 1;

                CDCita ocd = new CDCita();
                bool resultado = ocd.Anular_cita(ocita);

                if (resultado)
                {
                    MessageBox.Show("✅ Cita anulada correctamente!",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void consulta_Click(object sender, EventArgs e)
        {
            Dataset ds = new Dataset();
            ocita.Cod_cita
        }
    }
}
