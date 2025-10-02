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
    public partial class AgregarProducto : Form
    {
        public AgregarProducto()
        {
            InitializeComponent();
            tbCodigo.MaxLength = 8;
            this.tbCodigo.TextChanged += new System.EventHandler(this.tbCodigo_TextChanged);
            tbNombre.TextChanged += tbNombre_TextChanged;
            numericUpDown1.Value = 1;
            tbCodigo.KeyDown += TextBox_KeyDown;
            tbNombre.KeyDown += TextBox_KeyDown;
            tbValor.KeyDown += TextBox_KeyDown;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string codigo = tbCodigo.Text.Trim().ToUpper();
            string nombre = tbNombre.Text.Trim();
            int cantidad = (int)numericUpDown1.Value;
            string valorTexto = tbValor.Text.Trim();

            if (!int.TryParse(valorTexto, out int valor) || valor <= 0)
            {
                MessageBox.Show("Ingrese un valor numérico válido para el precio del producto.", "Valor inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string productosPath = "Productos.txt";
            string existenciasPath = "Existencias.txt";

            bool codigoYNombreCoinciden = false;
            bool soloCodigoCoincide = false;
            bool soloNombreCoincide = false;

            string[] lineasProductos = File.Exists(productosPath) ? File.ReadAllLines(productosPath) : new string[0];
            List<string> nuevasLineasProductos = new List<string>();

            foreach (string linea in lineasProductos)
            {
                string[] datos = linea.Split(',');
                if (datos.Length >= 3)
                {
                    string codigoArchivo = datos[0].Trim();
                    string nombreArchivo = datos[1].Trim();
                    string valorArchivo = datos[2].Trim();

                    if (codigoArchivo.Equals(codigo, StringComparison.OrdinalIgnoreCase) && nombreArchivo.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                    {
                        nuevasLineasProductos.Add($"{codigo},{nombre},{valor}");
                        codigoYNombreCoinciden = true;
                    }
                    else if (codigoArchivo.Equals(codigo, StringComparison.OrdinalIgnoreCase) && !nombreArchivo.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                    {
                        soloCodigoCoincide = true;
                        nuevasLineasProductos.Add(linea);
                    }
                    else if (!codigoArchivo.Equals(codigo, StringComparison.OrdinalIgnoreCase) && nombreArchivo.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                    {
                        soloNombreCoincide = true;
                        nuevasLineasProductos.Add(linea);
                    }
                    else
                    {
                        nuevasLineasProductos.Add(linea);
                    }
                }
            }

            if (soloCodigoCoincide)
            {
                MessageBox.Show("El código ya está registrado con otro producto.", "Código en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (soloNombreCoincide)
            {
                MessageBox.Show("Este producto ya está registrado con otro código.", "Producto duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!codigoYNombreCoinciden)
            {
                nuevasLineasProductos.Add($"{codigo},{nombre},{valor}");
                MessageBox.Show("Producto nuevo registrado correctamente.", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("El producto ya existía. Se actualizó el valor y se realizó un pedido por la cantidad solicitada.", "Producto actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            File.WriteAllLines(productosPath, nuevasLineasProductos);

            string[] lineasExistencias = File.Exists(existenciasPath) ? File.ReadAllLines(existenciasPath) : new string[0];
            bool encontrado = false;

            for (int i = 0; i < lineasExistencias.Length; i++)
            {
                string[] datos = lineasExistencias[i].Split(',');
                if (datos.Length >= 2 && datos[0].Trim().Equals(codigo, StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(datos[1], out int actual))
                    {
                        actual += cantidad;
                        lineasExistencias[i] = $"{codigo},{actual}";
                        encontrado = true;
                        break;
                    }
                }
            }

            if (!encontrado)
            {
                List<string> listaActualizada = lineasExistencias.ToList();
                listaActualizada.Add($"{codigo},{cantidad}");
                lineasExistencias = listaActualizada.ToArray();
            }

            File.WriteAllLines(existenciasPath, lineasExistencias);

            LimpiarCampos();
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

        private void tbNombre_TextChanged(object sender, EventArgs e)
        {
            int selStart = tbNombre.SelectionStart;
            int selLength = tbNombre.SelectionLength;

            string textoFormateado = CapitalizarIniciales(tbNombre.Text);

            if (tbNombre.Text != textoFormateado)
            {
                tbNombre.Text = textoFormateado;
                tbNombre.SelectionStart = selStart;
                tbNombre.SelectionLength = selLength;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            tbCodigo.Clear();
            tbNombre.Clear();
            tbValor.Clear();
            numericUpDown1.Value = 1;
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                btnGuardar_Click(sender, new EventArgs());
            }
        }
    }
}
