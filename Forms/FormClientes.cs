using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SistemaInventario.Data;

namespace SistemaInventario.Forms
{
    public partial class FormClientes : Form
    {
        private DatabaseHelper dbHelper;
        private DataGridView dataGridViewClientes;
        private TextBox txtNIT, txtNombre, txtApellido, txtTelefono, txtDireccion;
        private Button btnAgregar;
        private Label label1, label2, label3, label4, label5;

        public FormClientes()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Clientes";
            this.Size = new Size(750, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Labels
            label1 = new Label();
            label1.Text = "NIT:";
            label1.Location = new Point(20, 30);
            label1.Size = new Size(60, 20);
            this.Controls.Add(label1);

            label2 = new Label();
            label2.Text = "Nombre:";
            label2.Location = new Point(20, 60);
            label2.Size = new Size(60, 20);
            this.Controls.Add(label2);

            label3 = new Label();
            label3.Text = "Apellido:";
            label3.Location = new Point(20, 90);
            label3.Size = new Size(60, 20);
            this.Controls.Add(label3);

            label4 = new Label();
            label4.Text = "Teléfono:";
            label4.Location = new Point(300, 30);
            label4.Size = new Size(60, 20);
            this.Controls.Add(label4);

            label5 = new Label();
            label5.Text = "Dirección:";
            label5.Location = new Point(300, 60);
            label5.Size = new Size(60, 20);
            this.Controls.Add(label5);

            // TextBoxes
            txtNIT = new TextBox();
            txtNIT.Location = new Point(80, 27);
            txtNIT.Size = new Size(200, 20);
            this.Controls.Add(txtNIT);

            txtNombre = new TextBox();
            txtNombre.Location = new Point(80, 57);
            txtNombre.Size = new Size(200, 20);
            this.Controls.Add(txtNombre);

            txtApellido = new TextBox();
            txtApellido.Location = new Point(80, 87);
            txtApellido.Size = new Size(200, 20);
            this.Controls.Add(txtApellido);

            txtTelefono = new TextBox();
            txtTelefono.Location = new Point(370, 27);
            txtTelefono.Size = new Size(200, 20);
            this.Controls.Add(txtTelefono);

            txtDireccion = new TextBox();
            txtDireccion.Location = new Point(370, 57);
            txtDireccion.Size = new Size(200, 50);
            txtDireccion.Multiline = true;
            txtDireccion.Height = 50;
            this.Controls.Add(txtDireccion);

            // Botón
            btnAgregar = new Button();
            btnAgregar.Location = new Point(600, 40);
            btnAgregar.Size = new Size(100, 30);
            btnAgregar.Text = "Agregar Cliente";
            btnAgregar.BackColor = Color.LightGreen;
            btnAgregar.Click += btnAgregar_Click;
            this.Controls.Add(btnAgregar);

            // DataGridView
            dataGridViewClientes = new DataGridView();
            dataGridViewClientes.Location = new Point(20, 150);
            dataGridViewClientes.Size = new Size(700, 350);
            dataGridViewClientes.ReadOnly = true;
            dataGridViewClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(dataGridViewClientes);

            dbHelper = new DatabaseHelper();
            LoadClientes();
        }

        private void LoadClientes()
        {
            try
            {
                string query = @"SELECT c.Id_cliente, c.NIT, c.Nombre, c.Apellido, c.Fecha_registro,
                                STRING_AGG(t.Telefono, ', ') as Telefonos,
                                STRING_AGG(d.Direccion, ', ') as Direcciones
                                FROM Clientes c
                                LEFT JOIN Telefonos_Cliente t ON c.Id_cliente = t.Id_cliente
                                LEFT JOIN Direcciones_Cliente d ON c.Id_cliente = d.Id_cliente
                                GROUP BY c.Id_cliente, c.NIT, c.Nombre, c.Apellido, c.Fecha_registro
                                ORDER BY c.Nombre, c.Apellido";

                DataTable dt = dbHelper.ExecuteQuery(query);
                dataGridViewClientes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando clientes: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Complete los campos obligatorios (Nombre y Apellido)");
                return;
            }

            try
            {
                string queryCliente = @"INSERT INTO Clientes (NIT, Nombre, Apellido) 
                                      VALUES (@NIT, @Nombre, @Apellido);
                                      SELECT SCOPE_IDENTITY();";

                SqlParameter[] parametersCliente = {
                    new SqlParameter("@NIT", string.IsNullOrEmpty(txtNIT.Text) ? DBNull.Value : (object)txtNIT.Text.Trim()),
                    new SqlParameter("@Nombre", txtNombre.Text.Trim()),
                    new SqlParameter("@Apellido", txtApellido.Text.Trim())
                };

                int idCliente = Convert.ToInt32(dbHelper.ExecuteScalar(queryCliente, parametersCliente));

                if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
                {
                    string queryTelefono = "INSERT INTO Telefonos_Cliente (Id_cliente, Telefono) VALUES (@IdCliente, @Telefono)";
                    SqlParameter[] parametersTelefono = {
                        new SqlParameter("@IdCliente", idCliente),
                        new SqlParameter("@Telefono", txtTelefono.Text.Trim())
                    };
                    dbHelper.ExecuteNonQuery(queryTelefono, parametersTelefono);
                }

                if (!string.IsNullOrWhiteSpace(txtDireccion.Text))
                {
                    string queryDireccion = "INSERT INTO Direcciones_Cliente (Id_cliente, Direccion) VALUES (@IdCliente, @Direccion)";
                    SqlParameter[] parametersDireccion = {
                        new SqlParameter("@IdCliente", idCliente),
                        new SqlParameter("@Direccion", txtDireccion.Text.Trim())
                    };
                    dbHelper.ExecuteNonQuery(queryDireccion, parametersDireccion);
                }

                MessageBox.Show("Cliente agregado correctamente");
                LimpiarCampos();
                LoadClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error agregando cliente: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtNIT.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
        }
    }
}