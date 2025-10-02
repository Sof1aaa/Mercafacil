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
using System.Globalization;

namespace FinalReal_DABP_MSLS.Forms
{
    public partial class RegistrarVenta : Form
    {
        public RegistrarVenta()
        {
            InitializeComponent();
            tbDocumento.KeyPress += tbDocumento_KeyPress;
            this.Load += FacturasyProductos;
            dtpFecha.Value = DateTime.Today;
            dtpFecha.MinDate = DateTime.Today;
            numericUpDown1.Value = 1;
            tbDocumento.KeyDown += TextBox_KeyDown;
            tbNombre.KeyDown += TextBox_KeyDown;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string productoSeleccionado = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(productoSeleccionado))
            {
                MessageBox.Show("Por favor seleccione un producto.");
                return;
            }

            int cantidad = (int)numericUpDown1.Value;
            if (cantidad == 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.");
                return;
            }

            string[] lineasProductos = File.ReadAllLines("Productos.txt");

            string codigo = "";
            decimal valorUnitario = 0;

            foreach (string linea in lineasProductos)
            {
                string[] datos = linea.Split(',');
                if (datos.Length < 3) continue;

                if (datos[1].Trim() == productoSeleccionado.Trim())
                {
                    codigo = datos[0].Trim();
                    valorUnitario = decimal.Parse(datos[2].Trim());
                    break;
                }
            }

            if (string.IsNullOrEmpty(codigo))
            {
                MessageBox.Show("Producto no encontrado.");
                return;
            }

            string[] lineasExistencias = File.ReadAllLines("Existencias.txt");
            int existenciaDisponible = 0;
            bool encontradoExistencia = false;
            for (int i = 0; i < lineasExistencias.Length; i++)
            {
                string[] datosExist = lineasExistencias[i].Split(',');
                if (datosExist[0].Trim() == codigo)
                {
                    existenciaDisponible = int.Parse(datosExist[1].Trim());
                    encontradoExistencia = true;
                    break;
                }
            }

            if (!encontradoExistencia)
            {
                MessageBox.Show("No se encontró la existencia para el producto.");
                return;
            }

            if (cantidad > existenciaDisponible)
            {
                MessageBox.Show($"No hay suficiente cantidad. Solo se agregarán {existenciaDisponible} unidades.");
                cantidad = existenciaDisponible;
            }

            if (cantidad == 0)
            {
                MessageBox.Show("No hay unidades disponibles para agregar.");
                return;
            }

            decimal subtotal = cantidad * valorUnitario;

            if (dataGridView1.Rows.Count > 0 && dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[0].Value != null)
            {
                string celda = dataGridView1.Rows[dataGridView1.Rows.Count - 1].Cells[0].Value.ToString();
                if (celda == "TOTAL")
                {
                    dataGridView1.Rows.RemoveAt(dataGridView1.Rows.Count - 1);
                }
            }

            bool productoExiste = false;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value.ToString() == codigo)
                {
                    int cantidadActual = int.Parse(row.Cells[2].Value.ToString());
                    int nuevaCantidad = cantidadActual + cantidad;
                    row.Cells[2].Value = nuevaCantidad;

                    decimal nuevoSubtotal = nuevaCantidad * valorUnitario;
                    row.Cells[4].Value = nuevoSubtotal.ToString("N0");

                    productoExiste = true;
                    break;
                }
            }

            if (!productoExiste)
            {
                dataGridView1.Rows.Add(codigo, productoSeleccionado, cantidad, valorUnitario.ToString("N0"), subtotal.ToString("N0"));
            }

            ActualizarTotal();
        }

        private void FacturasyProductos(object sender, EventArgs e)
        {
            if (!File.Exists("Facturas.txt"))
            {
                File.Create("Facturas.txt").Close();
            }

            if (!File.Exists("Productos.txt"))
            {
                string[] productos = new string[]
                {
            "VXG-2938,Whisky Old Times,95000",
            "QLM-8721,Manzanas Rojas,3500",
            "BNX-5023,Arequipe Artesanal,4500",
            "HTK-8810,Aguardiente Premium,53000",
            "RMD-6645,Queso Campesino,12000",
            "ZPL-9012,Piña Miel,4500",
            "GLR-7788,Leche Entera 1L,4000",
            "MWR-3310,Café Gourmet 250g,18000",
            "TXQ-5509,Pan Integral,3800",
            "VNZ-2247,Uvas Verdes,5200",
            "BVP-7116,Jamón de Pavo,8500",
            "XTA-4403,Cerveza Artesanal,8900",
            "CWB-6391,Sandía Entera,9000",
            "LGF-7008,Aceitunas Negras 200g,7000",
            "PYX-9112,Carne Res Premium kg,37000"
                };

                File.WriteAllLines("Productos.txt", productos);
            }

            if (!File.Exists("Existencias.txt"))
            {
                string[] lineasProductos = File.ReadAllLines("Productos.txt");
                List<string> existenciasIniciales = new List<string>();

                foreach (string linea in lineasProductos)
                {
                    string[] datos = linea.Split(',');
                    if (datos.Length >= 3)
                    {
                        string codigo = datos[0];
                        int cantidadInicial = 100;
                        existenciasIniciales.Add($"{codigo},{cantidadInicial}");
                    }
                }

                File.WriteAllLines("Existencias.txt", existenciasIniciales);
            }

            CargarProductosComboBox();

            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Codigo", "Código");
            dataGridView1.Columns.Add("Producto", "Producto");
            dataGridView1.Columns.Add("Cantidad", "Cantidad");
            dataGridView1.Columns.Add("ValorUnitario", "Valor Unitario");
            dataGridView1.Columns.Add("Subtotal", "Subtotal");

            dataGridView1.AllowUserToAddRows = false;
        }

        private void CargarProductosComboBox()
        {
            if (File.Exists("Productos.txt"))
            {
                string[] lineas = File.ReadAllLines("Productos.txt");

                comboBox1.Items.Clear();

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');
                    if (datos.Length >= 3)
                    {
                        comboBox1.Items.Add(datos[1]);
                    }
                }
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ActualizarTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                decimal subtotal;
                if (decimal.TryParse(row.Cells[4].Value?.ToString().Replace(".", ""), out subtotal))
                {
                    total += subtotal;
                }
            }

            int index = dataGridView1.Rows.Add();
            dataGridView1.Rows[index].Cells[0].Value = "TOTAL";
            dataGridView1.Rows[index].Cells[4].Value = total.ToString("N0");

            dataGridView1.Rows[index].DefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = CapitalizarNombre(tbNombre.Text.Trim());
            string documento = tbDocumento.Text.Trim();
            string fecha = dtpFecha.Value.ToString("dd/MM/yyyy");
            string metodoPago = "";
            double totalCompra = 0;

            if (rbEfectivo.Checked) metodoPago = "Efectivo";
            else if (rbDebito.Checked) metodoPago = "Tarjeta Débito";
            else if (rbCredito.Checked) metodoPago = "Tarjeta Crédito";
            else if (rbPSE.Checked) metodoPago = "Transferencia PSE";

            if (string.IsNullOrWhiteSpace(tbNombre.Text) || string.IsNullOrWhiteSpace(tbDocumento.Text))
            {
                MessageBox.Show("Debe completar los campos de Nombre y Documento antes de registrar la compra.",
                                "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool hayProductosValidos = false;

            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (fila.IsNewRow) continue;

                var codigoObj = fila.Cells[0].Value;
                if (codigoObj == null) continue;

                string codigo = codigoObj.ToString().Trim();
                if (string.IsNullOrEmpty(codigo)) continue;
                if (codigo.Equals("TOTAL", StringComparison.OrdinalIgnoreCase)) continue;

                var cantObj = fila.Cells[2].Value;
                var valorObj = fila.Cells[3].Value;
                if (cantObj == null || valorObj == null) continue;

                if (int.TryParse(cantObj.ToString().Trim(), out int cantidad) && cantidad > 0 &&
                    double.TryParse(valorObj.ToString().Trim().Replace(".", "").Replace(",", "."),
                                    NumberStyles.Any, CultureInfo.InvariantCulture,
                                    out double valorUnitario) && valorUnitario > 0)
                {
                    hayProductosValidos = true;
                    break;
                }
            }

            if (!hayProductosValidos)
            {
                MessageBox.Show("No se ha agregado ningún producto válido para registrar la venta.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (File.Exists("Existencias.txt"))
            {
                string[] lineasExistencias = File.ReadAllLines("Existencias.txt");
                Dictionary<string, int> existenciasDict = lineasExistencias
                    .Select(linea => linea.Split(','))
                    .Where(partes => partes.Length >= 2)
                    .ToDictionary(partes => partes[0], partes => int.Parse(partes[1]));

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (row.Cells[0].Value == null) continue;

                    string codigo = row.Cells[0].Value.ToString();
                    if (codigo.Equals("TOTAL", StringComparison.OrdinalIgnoreCase)) continue;

                    if (!int.TryParse(row.Cells[2].Value?.ToString(), out int cantidad)) continue;

                    if (existenciasDict.ContainsKey(codigo))
                        existenciasDict[codigo] = Math.Max(0, existenciasDict[codigo] - cantidad);
                }

                File.WriteAllLines("Existencias.txt",
                    existenciasDict.Select(kvp => $"{kvp.Key},{kvp.Value}"));
            }

            string numeroFactura = GenerarNumeroFacturaUnico();
            CultureInfo cultura = new CultureInfo("es-CO");

            using (StreamWriter sw = File.AppendText("Facturas.txt"))
            {
                sw.WriteLine("--------------------------------------------------");
                sw.WriteLine($"Factura N°: {numeroFactura}");
                sw.WriteLine($"Fecha: {fecha}");
                sw.WriteLine($"Cliente: {nombre}");
                sw.WriteLine($"Documento: {documento}");
                sw.WriteLine($"Método de Pago: {metodoPago}");
                sw.WriteLine("Productos:");

                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    if (fila.IsNewRow) continue;
                    if (fila.Cells[0].Value == null) continue;

                    string codigo = fila.Cells[0].Value.ToString();
                    if (codigo.Equals("TOTAL", StringComparison.OrdinalIgnoreCase)) continue;

                    string producto = fila.Cells[1].Value.ToString();
                    int cantidad = int.Parse(fila.Cells[2].Value.ToString());
                    double vUnitario = double.Parse(fila.Cells[3].Value.ToString().Replace(".", "").Replace(",", "."),
                                                    NumberStyles.Any, CultureInfo.InvariantCulture);

                    double subtotal = cantidad * vUnitario;
                    totalCompra += subtotal;

                    sw.WriteLine($"  {producto}  x{cantidad}  @ {vUnitario.ToString("C", cultura)}  = {subtotal.ToString("C", cultura)}");

                    ActualizarRegistroVentas(producto, cantidad, vUnitario);
                }

                sw.WriteLine($"TOTAL: {totalCompra.ToString("C", cultura)}");
                sw.WriteLine("--------------------------------------------------");
            }

            string mensaje =
                $"Método de pago: {metodoPago}\n" +
                $"Total de la compra: {totalCompra.ToString("C", new CultureInfo("es-CO"))}\n";

            mensaje += dtpFecha.Value.Date == DateTime.Today
                ? "Gracias por su compra."
                : $"Su pedido estará listo para el {fecha}.";

            MessageBox.Show(mensaje, "Factura Registrada",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            dataGridView1.Rows.Clear();
            comboBox1.SelectedIndex = -1;
            tbDocumento.Clear();
            tbNombre.Clear();
            numericUpDown1.Value = 1;
            dtpFecha.Value = DateTime.Today;
        }

        private string GenerarNumeroFacturaUnico()
        {
            string prefijo = "FA";
            string ultimoNumero = "FA000000";

            if (File.Exists("Facturas.txt"))
            {
                var lineas = File.ReadAllLines("Facturas.txt");
                for (int i = lineas.Length - 1; i >= 0; i--)
                {
                    if (lineas[i].StartsWith("Factura N°: "))
                    {
                        ultimoNumero = lineas[i].Replace("Factura N°: ", "").Trim();
                        break;
                    }
                }
            }

            string numeros = ultimoNumero.Substring(2);
            char[] digitos = numeros.ToCharArray();
            int[] posicionesIncremento = { 0, 2, 4 };
            foreach (int pos in posicionesIncremento)
            {
                int valorActual = digitos[pos] - '0';
                valorActual = (valorActual + 1) % 10;
                digitos[pos] = (char)('0' + valorActual);
            }

            int sumaIncrementados = posicionesIncremento.Sum(p => digitos[p] - '0');

            int[] posicionesDerivadas = { 1, 3, 5 };
            foreach (int pos in posicionesDerivadas)
            {
                int valorActual = digitos[pos] - '0';
                int nuevoValor = (valorActual + sumaIncrementados) % 10;
                digitos[pos] = (char)('0' + nuevoValor);
            }

            string nuevoNumero = new string(digitos);

            return prefijo + nuevoNumero;
        }

        private void tbDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            if (tbDocumento.Text.Length >= 12 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        string CapitalizarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return nombre;
            var palabras = nombre.ToLower().Split(' ');
            for (int i = 0; i < palabras.Length; i++)
            {
                if (palabras[i].Length > 0)
                    palabras[i] = char.ToUpper(palabras[i][0]) + palabras[i].Substring(1);
            }
            return string.Join(" ", palabras);
        }

        private string CapitalizarIniciales(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            string[] palabras = texto.ToLower().Split(' ');
            for (int i = 0; i < palabras.Length; i++)
            {
                if (palabras[i].Length > 0)
                {
                    palabras[i] = char.ToUpper(palabras[i][0]) + palabras[i].Substring(1);
                }
            }
            return string.Join(" ", palabras);
        }

        private void tbNombre_Leave(object sender, EventArgs e)
        {
            tbNombre.Text = CapitalizarIniciales(tbNombre.Text);
        }

        private void ActualizarRegistroVentas(string nombreProducto, int cantidadVendida, double precioUnitario)
        {
            string ruta = "Registros.txt";
            List<string> lineas = File.Exists(ruta) ? File.ReadAllLines(ruta).ToList() : new List<string>();

            bool encontrado = false;

            for (int i = 0; i < lineas.Count; i++)
            {
                var partes = lineas[i].Split(',');

                if (partes.Length < 4)
                    continue;

                string nombre = partes[0].Trim();

                if (nombre.Equals(nombreProducto, StringComparison.OrdinalIgnoreCase))
                {
                    if (!int.TryParse(partes[1], out int cantidadActual))
                    {
                        MessageBox.Show($"Error al convertir la cantidad del producto {nombreProducto}. Verifique que la cantidad sea válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!double.TryParse(partes[2], out double precioGuardado))
                    {
                        MessageBox.Show($"Error al convertir el precio unitario del producto {nombreProducto}. Verifique que el precio sea válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!int.TryParse(partes[3], out int totalVendido))
                    {
                        MessageBox.Show($"Error al convertir el total vendido del producto {nombreProducto}. Verifique que el total vendido sea válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    cantidadActual += cantidadVendida;
                    totalVendido += cantidadVendida;

                    double nuevoPrecio = precioGuardado != precioUnitario ? precioUnitario : precioGuardado;
                    double nuevoValorTotal = nuevoPrecio * totalVendido;

                    lineas[i] = $"{nombreProducto},{cantidadActual},{nuevoPrecio},{nuevoValorTotal}";
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                double valorTotal = precioUnitario * cantidadVendida;
                lineas.Add($"{nombreProducto},{cantidadVendida},{precioUnitario},{valorTotal}");
            }

            File.WriteAllLines(ruta, lineas);
        }


        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                btnRegistrar_Click(sender, new EventArgs());
            }
        }
    }
}
