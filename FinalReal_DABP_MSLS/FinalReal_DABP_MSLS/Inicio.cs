using FinalReal_DABP_MSLS.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace FinalReal_DABP_MSLS
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
            if (!File.Exists("Clientes.txt"))
            {
                CrearArchivoClientes();
            }
        }

        private void MostrarFormularioEnPanel(Form formulario)
        {
            pnPrincipal.Controls.Clear();

            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            pnPrincipal.Controls.Add(formulario);
            pnPrincipal.Tag = formulario;

            formulario.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RegistrarVenta ventanaRegistrarVenta = new RegistrarVenta();
            MostrarFormularioEnPanel(ventanaRegistrarVenta);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Facturas ventanaFacturas = new Facturas();
            MostrarFormularioEnPanel(ventanaFacturas);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Inventario ventanaInventario = new Inventario();
            MostrarFormularioEnPanel(ventanaInventario);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AgregarProducto ventanaAgregarProducto = new AgregarProducto();
            MostrarFormularioEnPanel(ventanaAgregarProducto);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SolicitarProductos ventanaSolicitarProductos = new SolicitarProductos();
            MostrarFormularioEnPanel(ventanaSolicitarProductos);
        }

        private void CrearArchivoClientes()
        {
            string[] clientes = new string[]
            {
        "Carlos Mendoza, 123456789",
        "Ana Gutierrez, 9876543210",
        "Luis Fernandez, 456789123",
        "TechNova Solutions S.A., 9001234567",
        "GreenFields Agroindustrial Ltda., 8309876543",
        "InnovaSoft Technologies, 9108765432"
            };

            File.WriteAllLines("Clientes.txt", clientes);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }
    }
}
