using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalReal_DABP_MSLS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            CrearArchivoAdminSiNoExiste();

            tbID.KeyDown += TextBox_KeyDown;
            tbPass.KeyDown += TextBox_KeyDown;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string idIngresado = tbID.Text.Trim();
            string passIngresado = tbPass.Text.Trim();

            bool accesoPermitido = false;

            if (File.Exists("Admin.txt"))
            {
                string[] lineas = File.ReadAllLines("Admin.txt");

                foreach (string linea in lineas)
                {
                    string[] partes = linea.Split(',');

                    if (partes.Length == 2)
                    {
                        string idArchivo = partes[0];
                        string passArchivo = partes[1];

                        if (idIngresado == idArchivo && passIngresado == passArchivo)
                        {
                            accesoPermitido = true;
                            break;
                        }
                    }
                }

                if (accesoPermitido)
                {
                    Inicio ventanaInicio = new Inicio();
                    ventanaInicio.FormClosed += (s, args) => this.Close();
                    ventanaInicio.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("ID o contraseña incorrectos.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("El archivo de administradores no se encuentra.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tbPass_TextChanged(object sender, EventArgs e)
        {
            if (tbPass.Text.Length > 6)
            {
                tbPass.Text = tbPass.Text.Substring(0, 6);
                tbPass.SelectionStart = tbPass.Text.Length;
            }
        }

        private void tbID_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTicket_Click(object sender, EventArgs e)
        {
            string idIngresado = tbID.Text.Trim();

            if (string.IsNullOrEmpty(idIngresado))
            {
                MessageBox.Show("Por favor, ingresa tu ID antes de generar un ticket.", "ID requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (File.Exists("Admin.txt"))
            {
                bool idEncontrado = false;
                string[] lineas = File.ReadAllLines("Admin.txt");

                foreach (string linea in lineas)
                {
                    string[] partes = linea.Split(',');

                    if (partes.Length == 2)
                    {
                        string idArchivo = partes[0];

                        if (idIngresado == idArchivo)
                        {
                            idEncontrado = true;
                            break;
                        }
                    }
                }

                if (idEncontrado)
                {
                    MessageBox.Show("Se ha generado un ticket al área correspondiente. Pronto nos pondremos en contacto contigo.", "Ticket generado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("El ID ingresado no se encuentra registrado.", "ID no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("El archivo de administradores no se encuentra.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        private void CrearArchivoAdminSiNoExiste()
        {
            string rutaArchivo = "Admin.txt";

            if (!File.Exists(rutaArchivo))
            {
                string[] contenido = {
            "Sof1aaa,123abc",
            "D13g0,abc123"
        };

                File.WriteAllLines(rutaArchivo, contenido);
            }
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                button1_Click(sender, new EventArgs());
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
