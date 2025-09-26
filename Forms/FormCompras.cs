using Sistemainventario.Models;
using SistemaInventario.Data;
    
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaInventario.Forms
{
    public partial class FormCompras : Form
    {
        private DatabaseHelper dbHelper;
        private List<DetalleVenta> detalles;
        private DataGridView dataGridViewDetalles;
        private ComboBox cmbCliente, cmbProducto;
        private TextBox txtCantidad;
        private Label lblTotal, label1, label2, label3, label4;
        private Button btnAgregarProducto, btnRealizarCompra;

        public FormCompras()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Registro de Compras";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Labels
            label1 = new Label();
            label1.Text = "Cliente:";
            label1.Location = new Point(20, 30);
            label1.Size = new Size(60, 20);
            this.Controls.Add(label1);

            label2 = new Label();
            label2.Text = "Producto:";
            label2.Location = new Point(20, 70);
            label2.Size = new Size(60, 20);
            this.Controls.Add(label2);

            label3 = new Label();
            label3.Text = "Cantidad:";
            label3.Location = new Point(20, 110);
            label3.Size = new Size(60, 20);
            this.Controls.Add(label3);

            label4 = new Label();
            label4.Text = "Total:";
            label4.Location = new Point(520, 470);
            label4.Size = new Size(60, 25);
            label4.Font = new Font("Arial", 12, FontStyle.Bold);
            this.Controls.Add(label4);

            // ComboBoxes
            cmbCliente = new ComboBox();
            cmbCliente.Location = new Point(100, 30);
            cmbCliente.Size = new Size(250, 20);
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cmbCliente);

            cmbProducto = new ComboBox();
            cmbProducto.Location = new Point(100, 70);
            cmbProducto.Size = new Size(250, 20);
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cmbProducto);

            // TextBox
            txtCantidad = new TextBox();
            txtCantidad.Location = new Point(100, 110);
            txtCantidad.Size = new Size(100, 20);
            this.Controls.Add(txtCantidad);

            // Label Total
            lblTotal = new Label();
            lblTotal.Location = new Point(580, 470);
            lblTotal.Size = new Size(150, 25);
            lblTotal.Text = "$0.00";
            lblTotal.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTotal.ForeColor = Color.Green;
            this.Controls.Add(lblTotal);

            // Botones
            btnAgregarProducto = new Button();
            btnAgregarProducto.Location = new Point(220, 110);
            btnAgregarProducto.Size = new Size(120, 25);
            btnAgregarProducto.Text = "Agregar Producto";
            btnAgregarProducto.BackColor = Color.LightBlue;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            this.Controls.Add(btnAgregarProducto);

            btnRealizarCompra = new Button();
            btnRealizarCompra.Location = new Point(600, 520);
            btnRealizarCompra.Size = new Size(150, 35);
            btnRealizarCompra.Text = "Realizar Compra";
            btnRealizarCompra.BackColor = Color.LightGreen;
            btnRealizarCompra.Font = new Font("Arial", 10, FontStyle.Bold);
            btnRealizarCompra.Click += btnRealizarCompra_Click;
            this.Controls.Add(btnRealizarCompra);

            // DataGridView
            dataGridViewDetalles = new DataGridView();
            dataGridViewDetalles.Location = new Point(20, 150);
            dataGridViewDetalles.Size = new Size(750, 300);
            dataGridViewDetalles.ReadOnly = true;
            dataGridViewDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewDetalles.Columns.Add("Producto", "Producto");
            dataGridViewDetalles.Columns.Add("Cantidad", "Cantidad");
            dataGridViewDetalles.Columns.Add("Precio", "Precio Unitario");
            dataGridViewDetalles.Columns.Add("Subtotal", "Subtotal");

            this.Controls.Add(dataGridViewDetalles);

            dbHelper = new DatabaseHelper();
            detalles = new List<DetalleVenta>();
            LoadClientes();
            LoadProductos();
        }

        private void LoadClientes()
        {
            try
            {
                string query = "SELECT Id_cliente, Nombre + ' ' + Apellido as NombreCompleto FROM Clientes ORDER BY Nombre";
                DataTable dt = dbHelper.ExecuteQuery(query);
                cmbCliente.DataSource = dt;
                cmbCliente.DisplayMember = "NombreCompleto";
                cmbCliente.ValueMember = "Id_cliente";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando clientes: " + ex.Message);
            }
        }

        private void LoadProductos()
        {
            try
            {
                string query = @"SELECT p.Id_producto, p.Nombre, p.Stock, hp.Precio_unitario
                                FROM Productos p
                                LEFT JOIN Historial_Precios hp ON p.Id_producto = hp.Id_producto 
                                AND hp.Fecha_fin IS NULL
                                WHERE p.Stock > 0
                                ORDER BY p.Nombre";

                DataTable dt = dbHelper.ExecuteQuery(query);
                cmbProducto.DataSource = dt;
                cmbProducto.DisplayMember = "Nombre";
                cmbProducto.ValueMember = "Id_producto";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando productos: " + ex.Message);
            }
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedValue == null || string.IsNullOrWhiteSpace(txtCantidad.Text))
            {
                MessageBox.Show("Seleccione un producto y cantidad");
                return;
            }

            int cantidad = Convert.ToInt32(txtCantidad.Text);
            DataRowView selectedProduct = (DataRowView)cmbProducto.SelectedItem;

            if (cantidad > Convert.ToInt32(selectedProduct["Stock"]))
            {
                MessageBox.Show("Cantidad excede el stock disponible");
                return;
            }

            DetalleVenta detalle = new DetalleVenta
            {
                Id_producto = Convert.ToInt32(selectedProduct["Id_producto"]),
                Nombre_producto = selectedProduct["Nombre"].ToString(),
                Cantidad = cantidad,
                Precio_unitario = Convert.ToDecimal(selectedProduct["Precio_unitario"]),
                Subtotal = cantidad * Convert.ToDecimal(selectedProduct["Precio_unitario"])
            };

            detalles.Add(detalle);
            ActualizarDetalles();
            CalcularTotal();
            txtCantidad.Clear();
        }

        private void ActualizarDetalles()
        {
            dataGridViewDetalles.Rows.Clear();
            foreach (var detalle in detalles)
            {
                dataGridViewDetalles.Rows.Add(
                    detalle.Nombre_producto,
                    detalle.Cantidad,
                    detalle.Precio_unitario.ToString("C2"),
                    detalle.Subtotal.ToString("C2")
                );
            }
        }

        private void CalcularTotal()
        {
            decimal total = 0;
            foreach (var detalle in detalles)
            {
                total += detalle.Subtotal;
            }
            lblTotal.Text = total.ToString("C2");
        }

        private void btnRealizarCompra_Click(object sender, EventArgs e)
        {
            if (detalles.Count == 0 || cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Agregue productos y seleccione un cliente");
                return;
            }

            try
            {
                string queryCompra = @"INSERT INTO Compras (Id_cliente, Fecha_compra) 
                                     VALUES (@IdCliente, GETDATE());
                                     SELECT SCOPE_IDENTITY();";

                SqlParameter[] parametersCompra = {
                    new SqlParameter("@IdCliente", cmbCliente.SelectedValue)
                };

                int idCompra = Convert.ToInt32(dbHelper.ExecuteScalar(queryCompra, parametersCompra));

                foreach (var detalle in detalles)
                {
                    string queryDetalle = @"INSERT INTO Detalle_Venta (Id_compra, Id_producto, Cantidad, Precio_unitario)
                                          VALUES (@IdCompra, @IdProducto, @Cantidad, @Precio)";

                    SqlParameter[] parametersDetalle = {
                        new SqlParameter("@IdCompra", idCompra),
                        new SqlParameter("@IdProducto", detalle.Id_producto),
                        new SqlParameter("@Cantidad", detalle.Cantidad),
                        new SqlParameter("@Precio", detalle.Precio_unitario)
                    };

                    dbHelper.ExecuteNonQuery(queryDetalle, parametersDetalle);

                    string queryUpdateStock = "UPDATE Productos SET Stock = Stock - @Cantidad WHERE Id_producto = @IdProducto";
                    SqlParameter[] parametersStock = {
                        new SqlParameter("@Cantidad", detalle.Cantidad),
                        new SqlParameter("@IdProducto", detalle.Id_producto)
                    };
                    dbHelper.ExecuteNonQuery(queryUpdateStock, parametersStock);
                }

                MessageBox.Show("Compra realizada correctamente");
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error realizando compra: " + ex.Message);
            }
        }

        private void LimpiarFormulario()
        {
            detalles.Clear();
            dataGridViewDetalles.Rows.Clear();
            lblTotal.Text = "$0.00";
            txtCantidad.Clear();
            LoadProductos();
        }
    }
}