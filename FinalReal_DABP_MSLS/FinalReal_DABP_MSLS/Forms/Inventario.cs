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
    public partial class Inventario : Form
    {
        public Inventario()
        {
            InitializeComponent();
            tbBuscar.KeyDown += TextBox_KeyDown;
            this.Load += Inventario_Load;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarProducto agregarForm = new AgregarProducto();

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

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            string filtro = tbBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(filtro))
            {
                CargarInventario();
                return;
            }

            if (filtro.Length < 3)
            {
                MessageBox.Show("Por favor ingrese al menos 3 caracteres para realizar la búsqueda.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

 
            CargarInventario(filtro);
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                btnActualizar_Click(sender, new EventArgs());
            }
        }

        private void Inventario_Load(object sender, EventArgs e)
        {
            CargarInventario();
            VerificarExistenciasBajas();
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void CargarInventario(string filtro = "")
        {
            dataGridView1.Rows.Clear();

            if (!File.Exists("Productos.txt") || !File.Exists("Existencias.txt"))
            {
                MessageBox.Show("No se encontraron los archivos Productos.txt o Existencias.txt.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Dictionary<string, string> existencias = File.ReadAllLines("Existencias.txt")
                .Where(linea => linea.Contains(","))
                .Select(linea => linea.Split(','))
                .ToDictionary(partes => partes[0].Trim(), partes => partes[1].Trim());

            var lineasProductos = File.ReadAllLines("Productos.txt");
            bool encontrado = false;

            filtro = filtro.Trim().ToLower();
            bool aplicarFiltro = filtro.Length >= 3;

            foreach (string linea in lineasProductos)
            {
                var partes = linea.Split(',');
                if (partes.Length < 3) continue;

                string codigo = partes[0].Trim();
                string nombre = partes[1].Trim();
                string precio = partes[2].Trim();
                string cantidad = existencias.ContainsKey(codigo) ? existencias[codigo] : "0";

                if (aplicarFiltro)
                {
                    string codigoLower = codigo.ToLower();
                    string nombreLower = nombre.ToLower();

                    if (!(codigoLower.Contains(filtro) || nombreLower.Contains(filtro)))
                    {
                        continue;
                    }
                }

                dataGridView1.Rows.Add(codigo, nombre, cantidad, precio);
                encontrado = true;
            }

            if (!encontrado && aplicarFiltro)
            {
                MessageBox.Show("No se encontró ningún producto que coincida con la búsqueda.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void VerificarExistenciasBajas()
        {
            if (!File.Exists("Productos.txt") || !File.Exists("Existencias.txt"))
                return;

            var productos = File.ReadAllLines("Productos.txt")
                                .Select(linea => linea.Split(','))
                                .Where(p => p.Length >= 3)
                                .ToDictionary(p => p[0].Trim(), p => p[1].Trim());

            var existencias = File.ReadAllLines("Existencias.txt")
                                  .Select(linea => linea.Split(','))
                                  .Where(e => e.Length >= 2)
                                  .ToDictionary(e => e[0].Trim(), e => int.Parse(e[1].Trim()));

            List<string> productosBajos = new List<string>();

            foreach (var existencia in existencias)
            {
                string codigo = existencia.Key;
                int cantidad = existencia.Value;

                if (cantidad < 11 && productos.ContainsKey(codigo))
                {
                    string nombreProducto = productos[codigo];
                    productosBajos.Add($"- {nombreProducto}: {cantidad} unidades");
                }
            }

            if (productosBajos.Count > 0)
            {
                string mensaje = "Los siguientes productos tienen pocas existencias:\n\n" +
                                 string.Join("\n", productosBajos) +
                                 "\n\n¿Desea solicitar más unidades ahora?";

                DialogResult resultado = MessageBox.Show(
                    mensaje,
                    "Advertencia de Inventario",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (resultado == DialogResult.Yes)
                {
                    Form formularioPadre = this.ParentForm;

                    while (formularioPadre != null && !(formularioPadre is Inicio))
                    {
                        formularioPadre = formularioPadre.ParentForm;
                    }

                    if (formularioPadre is Inicio inicio)
                    {
                        SolicitarProductos formSolicitar = new SolicitarProductos();
                        inicio.Invoke(new Action(() => {
                            inicio.GetType()
                                  .GetMethod("MostrarFormularioEnPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                                  ?.Invoke(inicio, new object[] { formSolicitar });
                        }));
                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string codigo = dataGridView1.Rows[e.RowIndex].Cells[0].Value?.ToString();
                string nombre = dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString();
                string precio = dataGridView1.Rows[e.RowIndex].Cells[3].Value?.ToString();

                string archivoRegistros = "Registros.txt";
                bool encontrado = false;

                if (File.Exists(archivoRegistros))
                {
                    var lineas = File.ReadAllLines(archivoRegistros);
                    foreach (var linea in lineas)
                    {
                        var partes = linea.Split(',');
                        if (partes.Length >= 4 && partes[0].Trim().Equals(nombre, StringComparison.OrdinalIgnoreCase))
                        {
                            string mensaje = $"Producto: {partes[0]}\n" +
                                             $"Total de Ventas: {partes[1]}\n" +
                                             $"Valor del Artículo: {partes[2]}\n" +
                                             $"Total Vendido: {partes[3]}";

                            MessageBox.Show(mensaje, "Información del Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            encontrado = true;
                            break;
                        }
                    }
                }

                if (!encontrado)
                {
                    string nuevaLinea = $"{nombre},0,{precio},0";
                    File.AppendAllText(archivoRegistros, nuevaLinea + Environment.NewLine);
                    MessageBox.Show("El producto no tenía un registro previo. Se ha creado un nuevo registro con ventas en 0.",
                                    "Registro Nuevo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
