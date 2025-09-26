using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SistemaInventario.Data;

namespace SistemaInventario.Forms
{
    public partial class FormReportes : Form
    {
        private DatabaseHelper dbHelper;
        private DataGridView dataGridViewReportes;
        private DateTimePicker dtpInicio, dtpFin;
        private Button btnVentasPorFecha, btnProductosMasVendidos, btnStockBajo;
        private Label label1, label2;

        public FormReportes()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Reportes del Sistema";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Labels
            label1 = new Label();
            label1.Text = "Fecha Inicio:";
            label1.Location = new Point(20, 30);
            label1.Size = new Size(80, 20);
            this.Controls.Add(label1);

            label2 = new Label();
            label2.Text = "Fecha Fin:";
            label2.Location = new Point(220, 30);
            label2.Size = new Size(80, 20);
            this.Controls.Add(label2);

            // DateTimePickers
            dtpInicio = new DateTimePicker();
            dtpInicio.Location = new Point(100, 30);
            dtpInicio.Size = new Size(100, 20);
            dtpInicio.Format = DateTimePickerFormat.Short;
            dtpInicio.Value = DateTime.Now.AddDays(-30);
            this.Controls.Add(dtpInicio);

            dtpFin = new DateTimePicker();
            dtpFin.Location = new Point(300, 30);
            dtpFin.Size = new Size(100, 20);
            dtpFin.Format = DateTimePickerFormat.Short;
            dtpFin.Value = DateTime.Now;
            this.Controls.Add(dtpFin);

            // Botones
            btnVentasPorFecha = new Button();
            btnVentasPorFecha.Location = new Point(420, 28);
            btnVentasPorFecha.Size = new Size(120, 25);
            btnVentasPorFecha.Text = "Ventas por Fecha";
            btnVentasPorFecha.BackColor = Color.LightBlue;
            btnVentasPorFecha.Click += btnVentasPorFecha_Click;
            this.Controls.Add(btnVentasPorFecha);

            btnProductosMasVendidos = new Button();
            btnProductosMasVendidos.Location = new Point(550, 28);
            btnProductosMasVendidos.Size = new Size(120, 25);
            btnProductosMasVendidos.Text = "Productos Más Vendidos";
            btnProductosMasVendidos.BackColor = Color.LightGreen;
            btnProductosMasVendidos.Click += btnProductosMasVendidos_Click;
            this.Controls.Add(btnProductosMasVendidos);

            btnStockBajo = new Button();
            btnStockBajo.Location = new Point(680, 28);
            btnStockBajo.Size = new Size(100, 25);
            btnStockBajo.Text = "Stock Bajo";
            btnStockBajo.BackColor = Color.LightCoral;
            btnStockBajo.Click += btnStockBajo_Click;
            this.Controls.Add(btnStockBajo);

            // DataGridView
            dataGridViewReportes = new DataGridView();
            dataGridViewReportes.Location = new Point(20, 70);
            dataGridViewReportes.Size = new Size(750, 380);
            dataGridViewReportes.ReadOnly = true;
            dataGridViewReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(dataGridViewReportes);

            dbHelper = new DatabaseHelper();
        }

        private void btnVentasPorFecha_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT c.Fecha_compra, cl.Nombre + ' ' + cl.Apellido as Cliente,
                                COUNT(d.Id_detalle) as TotalProductos,
                                SUM(d.Cantidad * d.Precio_unitario) as TotalVenta
                                FROM Compras c
                                INNER JOIN Clientes cl ON c.Id_cliente = cl.Id_cliente
                                INNER JOIN Detalle_Venta d ON c.Id_compra = d.Id_compra
                                WHERE c.Fecha_compra BETWEEN @FechaInicio AND @FechaFin
                                GROUP BY c.Id_compra, c.Fecha_compra, cl.Nombre, cl.Apellido
                                ORDER BY c.Fecha_compra DESC";

                SqlParameter[] parameters = {
                    new SqlParameter("@FechaInicio", dtpInicio.Value.Date),
                    new SqlParameter("@FechaFin", dtpFin.Value.Date.AddDays(1))
                };

                DataTable dt = dbHelper.ExecuteQuery(query, parameters);
                dataGridViewReportes.DataSource = dt;

                MessageBox.Show($"Reporte generado: {dt.Rows.Count} ventas encontradas");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generando reporte: " + ex.Message);
            }
        }

        private void btnProductosMasVendidos_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT p.Nombre, c.Nombre_categoria as Categoria,
                                SUM(d.Cantidad) as TotalVendido,
                                SUM(d.Cantidad * d.Precio_unitario) as TotalIngresos
                                FROM Detalle_Venta d
                                INNER JOIN Productos p ON d.Id_producto = p.Id_producto
                                INNER JOIN Categorias c ON p.Id_categoria = c.Id_categoria
                                GROUP BY p.Id_producto, p.Nombre, c.Nombre_categoria
                                ORDER BY TotalVendido DESC";

                DataTable dt = dbHelper.ExecuteQuery(query);
                dataGridViewReportes.DataSource = dt;

                MessageBox.Show($"Reporte generado: {dt.Rows.Count} productos encontrados");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generando reporte: " + ex.Message);
            }
        }

        private void btnStockBajo_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT p.Nombre, c.Nombre_categoria as Categoria, p.Stock
                                FROM Productos p
                                INNER JOIN Categorias c ON p.Id_categoria = c.Id_categoria
                                WHERE p.Stock < 10
                                ORDER BY p.Stock ASC";

                DataTable dt = dbHelper.ExecuteQuery(query);
                dataGridViewReportes.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("¡Excelente! No hay productos con stock bajo");
                }
                else
                {
                    MessageBox.Show($"Alerta: {dt.Rows.Count} productos con stock bajo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generando reporte: " + ex.Message);
            }
        }
    }
}