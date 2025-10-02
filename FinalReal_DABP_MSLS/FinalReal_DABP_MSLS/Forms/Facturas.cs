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

namespace FinalReal_DABP_MSLS.Forms
{
    public partial class Facturas : Form
    {
        public Facturas()
        {
            InitializeComponent();
            dataGridView1.CellClick += dataGridView1_CellClick;
            tbDocumento.KeyDown += TextBox_KeyDown;
            tbFactura.KeyDown += TextBox_KeyDown;
        }

        private void Facturas_Load(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string documentoBuscado = tbDocumento.Text.Trim();
            string facturaBuscada = tbFactura.Text.Trim();

            if (!File.Exists("Facturas.txt"))
            {
                MessageBox.Show("No se encontró el archivo Facturas.txt.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(documentoBuscado) && string.IsNullOrWhiteSpace(facturaBuscada))
            {
                MessageBox.Show("Por favor ingresa un número de documento o número de factura para buscar.", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridView1.Rows.Clear();
            string[] lineasFactura = File.ReadAllLines("Facturas.txt");

            string numeroFactura = "";
            string fecha = "";
            string documento = "";
            string total = "";
            bool seEncontraronResultados = false;

            foreach (string linea in lineasFactura)
            {
                if (linea.StartsWith("Factura N°:"))
                    numeroFactura = linea.Replace("Factura N°:", "").Trim();

                if (linea.StartsWith("Fecha:"))
                    fecha = linea.Replace("Fecha:", "").Trim();

                if (linea.StartsWith("Documento:"))
                    documento = linea.Replace("Documento:", "").Trim();

                if (linea.StartsWith("TOTAL:"))
                    total = linea.Replace("TOTAL:", "").Trim();

                if (linea.StartsWith("--------------------------------------------------"))
                {
                    bool coincideDocumento = !string.IsNullOrEmpty(documentoBuscado) && documento == documentoBuscado;
                    bool coincideFactura = !string.IsNullOrEmpty(facturaBuscada) && numeroFactura == facturaBuscada;


                    if (!string.IsNullOrEmpty(documentoBuscado) && !string.IsNullOrEmpty(facturaBuscada))
                    {
                        if (coincideDocumento && coincideFactura)
                        {
                            dataGridView1.Rows.Add(numeroFactura, documento, fecha, total);
                            seEncontraronResultados = true;
                            break;
                        }
                    }
                    else if (coincideDocumento || coincideFactura)
                    {
                        dataGridView1.Rows.Add(numeroFactura, documento, fecha, total);
                        seEncontraronResultados = true;
                    }

                    numeroFactura = "";
                    fecha = "";
                    documento = "";
                    total = "";
                }
            }

            if (!seEncontraronResultados)
            {
                if (!string.IsNullOrEmpty(documentoBuscado) && !string.IsNullOrEmpty(facturaBuscada))
                {
                    MessageBox.Show("No se encontró ninguna factura que coincida exactamente con el número de factura y el documento ingresados.", "Sin coincidencias", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontraron facturas con los datos proporcionados.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string numeroFacturaSeleccionada = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

            if (!File.Exists("Facturas.txt"))
            {
                MessageBox.Show("El archivo Facturas.txt no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] lineas = File.ReadAllLines("Facturas.txt");
            StringBuilder facturaCompleta = new StringBuilder();
            bool enFactura = false;

            foreach (string linea in lineas)
            {
                if (linea.StartsWith("--------------------------------------------------"))
                {
                    if (enFactura)
                    {
                        facturaCompleta.AppendLine(linea);
                        break;
                    }
                    else
                    {
                        facturaCompleta.Clear();
                        facturaCompleta.AppendLine(linea);
                        enFactura = false;
                    }
                }
                else if (linea.StartsWith("Factura N°:"))
                {
                    string numeroEnLinea = linea.Replace("Factura N°:", "").Trim();
                    if (numeroEnLinea == numeroFacturaSeleccionada)
                    {
                        enFactura = true;
                        facturaCompleta.AppendLine(linea);
                    }
                }
                else if (enFactura)
                {
                    facturaCompleta.AppendLine(linea);
                }
            }

            if (facturaCompleta.Length > 0)
            {
                MessageBox.Show(facturaCompleta.ToString(), $"Factura {numeroFacturaSeleccionada}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se pudo encontrar el detalle de la factura.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                btnBuscar_Click(sender, new EventArgs());
            }
        }

        private void tbDocumento_TextChanged(object sender, EventArgs e)
        {
            string textoOriginal = tbDocumento.Text;
            string soloNumeros = new string(textoOriginal.Where(char.IsDigit).ToArray());

            if (soloNumeros.Length > 12)
                soloNumeros = soloNumeros.Substring(0, 12);

            if (tbDocumento.Text != soloNumeros)
            {
                int posicion = tbDocumento.SelectionStart - (tbDocumento.Text.Length - soloNumeros.Length);
                tbDocumento.Text = soloNumeros;
                tbDocumento.SelectionStart = Math.Max(posicion, 0);
            }
        }

        private void tbFactura_TextChanged(object sender, EventArgs e)
        {
            int pos = tbFactura.SelectionStart;
            string input = tbFactura.Text.ToUpper();
            var sb = new System.Text.StringBuilder(8);

            foreach (char c in input)
            {
                if (sb.Length < 2)
                {
                    if (char.IsLetter(c)) sb.Append(c);
                }
                else if (sb.Length < 8)
                {
                    if (char.IsDigit(c)) sb.Append(c);
                }
                if (sb.Length == 8) break;
            }

            string finalText = sb.ToString();
            if (tbFactura.Text != finalText)
            {
                tbFactura.Text = finalText;
                tbFactura.SelectionStart = Math.Min(pos, finalText.Length);
            }
        }
    }
}
