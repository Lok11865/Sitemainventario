using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SistemaInventario.Data;

namespace SistemaInventario.Forms
{
    public partial class FormCategorias : Form
    {
        private DatabaseHelper dbHelper;
        private DataGridView dataGridViewCategorias;
        private TextBox txtNombre;
        private Button btnAgregar, btnEliminar;
        private Label label1;

        public FormCategorias()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Categorías";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Label
            label1 = new Label();
            label1.Text = "Nombre:";
            label1.Location = new Point(20, 35);
            label1.Size = new Size(60, 20);
            this.Controls.Add(label1);

            // TextBox
            txtNombre = new TextBox();
            txtNombre.Location = new Point(80, 32);
            txtNombre.Size = new Size(200, 20);
            this.Controls.Add(txtNombre);

            // Botón Agregar
            btnAgregar = new Button();
            btnAgregar.Location = new Point(300, 30);
            btnAgregar.Size = new Size(75, 25);
            btnAgregar.Text = "Agregar";
            btnAgregar.BackColor = Color.LightGreen;
            btnAgregar.Click += btnAgregar_Click;
            this.Controls.Add(btnAgregar);

            // Botón Eliminar
            btnEliminar = new Button();
            btnEliminar.Location = new Point(385, 30);
            btnEliminar.Size = new Size(75, 25);
            btnEliminar.Text = "Eliminar";
            btnEliminar.BackColor = Color.LightCoral;
            btnEliminar.Click += btnEliminar_Click;
            this.Controls.Add(btnEliminar);

            // DataGridView
            dataGridViewCategorias = new DataGridView();
            dataGridViewCategorias.Location = new Point(20, 80);
            dataGridViewCategorias.Size = new Size(550, 320);
            dataGridViewCategorias.ReadOnly = true;
            dataGridViewCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(dataGridViewCategorias);

            dbHelper = new DatabaseHelper();
            LoadCategorias();
        }

        private void LoadCategorias()
        {
            try
            {
                string query = "SELECT Id_categoria, Nombre_categoria FROM Categorias ORDER BY Nombre_categoria";
                DataTable dt = dbHelper.ExecuteQuery(query);
                dataGridViewCategorias.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando categorías: " + ex.Message);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre para la categoría");
                return;
            }

            try
            {
                string query = "INSERT INTO Categorias (Nombre_categoria) VALUES (@Nombre)";
                SqlParameter[] parameters = {
                    new SqlParameter("@Nombre", txtNombre.Text.Trim())
                };

                int result = dbHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Categoría agregada correctamente");
                    txtNombre.Clear();
                    LoadCategorias();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error agregando categoría: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridViewCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para eliminar");
                return;
            }

            int id = Convert.ToInt32(dataGridViewCategorias.CurrentRow.Cells["Id_categoria"].Value);
            string nombre = dataGridViewCategorias.CurrentRow.Cells["Nombre_categoria"].Value.ToString();

            if (MessageBox.Show($"¿Está seguro de eliminar la categoría '{nombre}'?",
                "Confirmar eliminación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Categorias WHERE Id_categoria = @Id";
                    SqlParameter[] parameters = {
                        new SqlParameter("@Id", id)
                    };

                    int result = dbHelper.ExecuteNonQuery(query, parameters);
                    if (result > 0)
                    {
                        MessageBox.Show("Categoría eliminada correctamente");
                        LoadCategorias();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error eliminando categoría: " + ex.Message);
                }
            }
        }
    }
}