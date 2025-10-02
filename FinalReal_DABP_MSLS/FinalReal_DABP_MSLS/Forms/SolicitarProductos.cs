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
    public partial class SolicitarProductos : Form
    {
        public SolicitarProductos()
        {
            InitializeComponent();
            tbCodigo.MaxLength = 8;
            this.tbCodigo.TextChanged += new System.EventHandler(this.tbCodigo_TextChanged);
            tbProducto.TextChanged += tbProducto_TextChanged;
            numericUpDown1.Value = 1;
            tbCodigo.KeyDown += TextBox_KeyDown;
            tbProducto.KeyDown += TextBox_KeyDown;
            tbMotivo.KeyDown += TextBox_KeyDown;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            string codigoIngresado = tbCodigo.Text.Trim();
            string productoIngresado = tbProducto.Text.Trim();
            int cantidadSolicitada = (int)numericUpDown1.Value;
            string motivo = tbMotivo.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigoIngresado) || string.IsNullOrWhiteSpace(productoIngresado) || string.IsNullOrWhiteSpace(motivo))
            {
                MessageBox.Show("Por favor, completa todos los campos antes de enviar.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(codigoIngresado, @"^[A-Z]{3}-\d{4}$"))
            {
                MessageBox.Show("El código debe tener el formato ABC-1234.", "Formato incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string productosPath = "Productos.txt";
            string existenciasPath = "Existencias.txt";

            bool codigoYProductoCoinciden = false;
            bool soloNombreCoincide = false;
            bool soloCodigoCoincide = false;

            string[] lineasProductos = File.ReadAllLines(productosPath);

            foreach (string linea in lineasProductos)
            {
                string[] datos = linea.Split(',');
                if (datos.Length >= 2)
                {
                    string codigo = datos[0].Trim();
                    string nombre = datos[1].Trim();

                    if (codigo.Equals(codigoIngresado, StringComparison.OrdinalIgnoreCase) && nombre.Equals(productoIngresado, StringComparison.OrdinalIgnoreCase))
                    {
                        codigoYProductoCoinciden = true;
                        break;
                    }
                    else if (!codigo.Equals(codigoIngresado, StringComparison.OrdinalIgnoreCase) && nombre.Equals(productoIngresado, StringComparison.OrdinalIgnoreCase))
                    {
                        soloNombreCoincide = true;
                    }
                    else if (codigo.Equals(codigoIngresado, StringComparison.OrdinalIgnoreCase) && !nombre.Equals(productoIngresado, StringComparison.OrdinalIgnoreCase))
                    {
                        soloCodigoCoincide = true;
                    }
                }
            }

            if (codigoYProductoCoinciden)
            {
                string[] lineasExistencias = File.ReadAllLines(existenciasPath);
                bool codigoEncontrado = false;

                for (int i = 0; i < lineasExistencias.Length; i++)
                {
                    string[] datos = lineasExistencias[i].Split(',');
                    if (datos.Length >= 2)
                    {
                        string codigo = datos[0].Trim();
                        int cantidad;

                        if (codigo.Equals(codigoIngresado, StringComparison.OrdinalIgnoreCase))
                        {
                            if (int.TryParse(datos[1], out cantidad))
                            {
                                cantidad += cantidadSolicitada;
                                lineasExistencias[i] = $"{codigo},{cantidad}";
                                codigoEncontrado = true;
                                break;
                            }
                        }
                    }
                }

                if (!codigoEncontrado)
                {
                    List<string> listaExistencias = lineasExistencias.ToList();
                    listaExistencias.Add($"{codigoIngresado},{cantidadSolicitada}");
                    lineasExistencias = listaExistencias.ToArray();
                }

                File.WriteAllLines(existenciasPath, lineasExistencias);

                MessageBox.Show($"Solicitud realizada:\n\nCódigo: {codigoIngresado}\nProducto: {productoIngresado}\nCantidad: {cantidadSolicitada}\nMotivo: {motivo}", "Solicitud exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
            }
            else if (soloNombreCoincide)
            {
                MessageBox.Show("El código ingresado no es correcto para ese producto.", "Código incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (soloCodigoCoincide)
            {
                MessageBox.Show("Ese código ya está asignado a otro producto.", "Código en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DialogResult resultado = MessageBox.Show(
                    "El producto ingresado no existe. ¿Desea agregarlo ahora?",
                    "Producto no encontrado",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado == DialogResult.Yes)
                {
                    AgregarProducto agregarForm = new AgregarProducto();

                    var tbCodigoControl = agregarForm.Controls.Find("tbCodigo", true).FirstOrDefault() as TextBox;
                    var tbNombreControl = agregarForm.Controls.Find("tbNombre", true).FirstOrDefault() as TextBox;
                    var numericControl = agregarForm.Controls.Find("numericUpDown1", true).FirstOrDefault() as NumericUpDown;

                    if (tbCodigoControl != null) tbCodigoControl.Text = codigoIngresado;
                    if (tbNombreControl != null) tbNombreControl.Text = productoIngresado;
                    if (numericControl != null) numericControl.Value = cantidadSolicitada;

                    Form formularioPadre = this.ParentForm;

                    while (formularioPadre != null && !(formularioPadre is Inicio))
                    {
                        formularioPadre = formularioPadre.ParentForm;
                    }

                    if (formularioPadre is Inicio inicio)
                    {
                        inicio.Invoke(new Action(() =>
                        {
                            inicio.GetType()
                                  .GetMethod("MostrarFormularioEnPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                                  ?.Invoke(inicio, new object[] { agregarForm });
                        }));
                    }
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            tbCodigo.Clear();
            tbProducto.Clear();
            tbMotivo.Clear();
            numericUpDown1.Value = 1;
        }

        private void tbCodigo_TextChanged(object sender, EventArgs e)
        {
            string textoOriginal = tbCodigo.Text;
            int cursorPosOriginal = tbCodigo.SelectionStart;

            string limpio = new string(textoOriginal.Where(char.IsLetterOrDigit).ToArray()).ToUpper();

            if (limpio.Length > 7)
                limpio = limpio.Substring(0, 7);

            string formateado;
            if (limpio.Length > 3)
                formateado = limpio.Insert(3, "-");
            else
                formateado = limpio;

            if (tbCodigo.Text != formateado)
            {
                int nuevaPos = cursorPosOriginal;

                if (cursorPosOriginal == 4 && !textoOriginal.Contains("-") && limpio.Length >= 4)
                    nuevaPos++;

                tbCodigo.Text = formateado;
                tbCodigo.SelectionStart = Math.Min(nuevaPos, tbCodigo.Text.Length);
            }
        }

        private string CapitalizarIniciales(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return texto;

            var palabras = texto.Split(' ');
            for (int i = 0; i < palabras.Length; i++)
            {
                if (palabras[i].Length > 0)
                {
                    palabras[i] = char.ToUpper(palabras[i][0]) + palabras[i].Substring(1).ToLower();
                }
            }

            return string.Join(" ", palabras);
        }

        private void tbProducto_Leave(object sender, EventArgs e)
        {
            tbProducto.Text = CapitalizarIniciales(tbProducto.Text);
        }

        private void tbProducto_TextChanged(object sender, EventArgs e)
        {
            int selStart = tbProducto.SelectionStart;
            int selLength = tbProducto.SelectionLength;

            string textoFormateado = CapitalizarIniciales(tbProducto.Text);

            if (tbProducto.Text != textoFormateado)
            {
                tbProducto.Text = textoFormateado;
                tbProducto.SelectionStart = selStart;
                tbProducto.SelectionLength = selLength;
            }
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                btnEnviar_Click(sender, new EventArgs());
            }
        }
    }
}
