using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SistemaInventario.Data;  // ← CORREGIDO: "SistemaInventario.Data"

namespace SistemaInventario.Forms  // ← CORREGIDO: "SistemaInventario.Forms"
{
    public partial class FormProductos : Form
    {
        private DatabaseHelper dbHelper;  // ← SIMPLIFICADO
        private DataGridView dataGridViewProductos;
        private TextBox txtNombre, txtStock, txtPrecio;
        private ComboBox cmbCategoria;
        private Button btnAgregar;
        private Label label1, label2, label3, label4;

        public FormProductos()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Productos";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Labels
            label1 = new Label();
            label1.Text = "Nombre:";
            label1.Location = new Point(20, 30);
            label1.Size = new Size(60, 20);
            this.Controls.Add(label1);

            label2 = new Label();
            label2.Text = "Categoría:";
            label2.Location = new Point(20, 60);
            label2.Size = new Size(60, 20);
            this.Controls.Add(label2);

            label3 = new Label();
            label3.Text = "Stock:";
            label3.Location = new Point(300, 30);
            label3.Size = new Size(60, 20);
            this.Controls.Add(label3);

            label4 = new Label();
            label4.Text = "Precio:";
            label4.Location = new Point(300, 60);
            label4.Size = new Size(60, 20);
            this.Controls.Add(label4);

            // TextBoxes
            txtNombre = new TextBox();
            txtNombre.Location = new Point(80, 27);
            txtNombre.Size = new Size(200, 20);
            this.Controls.Add(txtNombre);

            txtStock = new TextBox();
            txtStock.Location = new Point(360, 27);
            txtStock.Size = new Size(100, 20);
            this.Controls.Add(txtStock);

            txtPrecio = new TextBox();
            txtPrecio.Location = new Point(360, 57);
            txtPrecio.Size = new Size(100, 20);
            this.Controls.Add(txtPrecio);

            // ComboBox
            cmbCategoria = new ComboBox();
            cmbCategoria.Location = new Point(80, 57);
            cmbCategoria.Size = new Size(200, 20);
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cmbCategoria);

            // Botón
            btnAgregar = new Button();
            btnAgregar.Location = new Point(500, 40);
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.Text = "Agregar Producto";
            btnAgregar.BackColor = Color.LightGreen;
            btnAgregar.Click += btnAgregar_Click;
            this.Controls.Add(btnAgregar);

            // DataGridView
            dataGridViewProductos = new DataGridView();
            dataGridViewProductos.Location = new Point(20, 100);
            dataGridViewProductos.Size = new Size(650, 350);
            dataGridViewProductos.ReadOnly = true;
            dataGridViewProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(dataGridViewProductos);

            dbHelper = new DatabaseHelper();
            LoadCategorias();
            LoadProductos();
        }

        private void LoadCategorias()
        {
            try
            {
                string query = "SELECT Id_categoria, Nombre_categoria FROM Categorias ORDER BY Nombre_categoria";
                DataTable dt = dbHelper.ExecuteQuery(query);
                cmbCategoria.DataSource = dt;
                cmbCategoria.DisplayMember = "Nombre_categoria";
                cmbCategoria.ValueMember = "Id_categoria";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando categorías: " + ex.Message);
            }
        }

        private void LoadProductos()
        {
            try
            {
                string query = @"SELECT p.Id_producto, p.Nombre, p.Stock, c.Nombre_categoria, 
                                hp.Precio_unitario as Precio_actual
                                FROM Productos p
                                INNER JOIN Categorias c ON p.Id_categoria = c.Id_categoria
                                LEFT JOIN Historial_Precios hp ON p.Id_producto = hp.Id_producto 
                                AND hp.Fecha_fin IS NULL
                                ORDER BY p.Nombre";

                DataTable dt = dbHelper.ExecuteQuery(query);
                dataGridViewProductos.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando productos: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            try
            {
                // Insertar producto
                string queryProducto = @"INSERT INTO Productos (Id_categoria, Nombre, Stock) 
                                       VALUES (@IdCategoria, @Nombre, @Stock);
                                       SELECT SCOPE_IDENTITY();";

                SqlParameter[] parametersProducto = {
                    new SqlParameter("@IdCategoria", cmbCategoria.SelectedValue),
                    new SqlParameter("@Nombre", txtNombre.Text.Trim()),
                    new SqlParameter("@Stock", Convert.ToInt32(txtStock.Text))
                };

                int idProducto = Convert.ToInt32(dbHelper.ExecuteScalar(queryProducto, parametersProducto));

                // Insertar precio en historial
                string queryPrecio = @"INSERT INTO Historial_Precios (Id_producto, Precio_unitario) 
                                     VALUES (@IdProducto, @Precio)";

                SqlParameter[] parametersPrecio = {
                    new SqlParameter("@IdProducto", idProducto),
                    new SqlParameter("@Precio", Convert.ToDecimal(txtPrecio.Text))
                };

                dbHelper.ExecuteNonQuery(queryPrecio, parametersPrecio);

                MessageBox.Show("Producto agregado correctamente");
                LimpiarCampos();
                LoadProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error agregando producto: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtStock.Clear();
            txtPrecio.Clear();
        }
    }
}