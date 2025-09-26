using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaInventario.Forms;

namespace SistemaInventario
{
    public partial class Form1 : Form
    {
        private Button btnCategorias, btnProductos, btnClientes, btnCompras, btnReportes, btnSalir;
        private Label label1;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Inventario";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Label título
            label1 = new Label();
            label1.Text = "SISTEMA DE INVENTARIO";
            label1.Font = new Font("Arial", 16, FontStyle.Bold);
            label1.Location = new Point(120, 30);
            label1.Size = new Size(260, 30);
            this.Controls.Add(label1);

            // Botón Categorías
            btnCategorias = new Button();
            btnCategorias.Location = new Point(150, 100);
            btnCategorias.Size = new Size(200, 40);
            btnCategorias.Text = "Gestión de Categorías";
            btnCategorias.Font = new Font("Arial", 10);
            btnCategorias.Click += btnCategorias_Click;
            this.Controls.Add(btnCategorias);

            // Botón Productos
            btnProductos = new Button();
            btnProductos.Location = new Point(150, 150);
            btnProductos.Size = new Size(200, 40);
            btnProductos.Text = "Gestión de Productos";
            btnProductos.Font = new Font("Arial", 10);
            btnProductos.Click += btnProductos_Click;
            this.Controls.Add(btnProductos);

            // Botón Clientes
            btnClientes = new Button();
            btnClientes.Location = new Point(150, 200);
            btnClientes.Size = new Size(200, 40);
            btnClientes.Text = "Gestión de Clientes";
            btnClientes.Font = new Font("Arial", 10);
            btnClientes.Click += btnClientes_Click;
            this.Controls.Add(btnClientes);

            // Botón Compras
            btnCompras = new Button();
            btnCompras.Location = new Point(150, 250);
            btnCompras.Size = new Size(200, 40);
            btnCompras.Text = "Registro de Compras";
            btnCompras.Font = new Font("Arial", 10);
            btnCompras.Click += btnCompras_Click;
            this.Controls.Add(btnCompras);

            // Botón Reportes
            btnReportes = new Button();
            btnReportes.Location = new Point(150, 300);
            btnReportes.Size = new Size(200, 40);
            btnReportes.Text = "Reportes";
            btnReportes.Font = new Font("Arial", 10);
            btnReportes.Click += btnReportes_Click;
            this.Controls.Add(btnReportes);

            // Botón Salir
            btnSalir = new Button();
            btnSalir.Location = new Point(150, 350);
            btnSalir.Size = new Size(200, 40);
            btnSalir.Text = "Salir";
            btnSalir.Font = new Font("Arial", 10);
            btnSalir.BackColor = Color.LightCoral;
            btnSalir.Click += btnSalir_Click;
            this.Controls.Add(btnSalir);
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            FormCategorias form = new FormCategorias();
            form.ShowDialog();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            FormProductos form = new FormProductos();
            form.ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientes form = new FormClientes();
            form.ShowDialog();
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            FormCompras form = new FormCompras();
            form.ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FormReportes form = new FormReportes();
            form.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Estás seguro de salir?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ELIMINA estos métodos duplicados que están vacíos
        // private void btnCompras_Click_1(object sender, EventArgs e) { }
        // private void btnProductos_Click_1(object sender, EventArgs e) { }
        // private void btnClientes_Click_1(object sender, EventArgs e) { }
        // private void btnCategorias_Click_1(object sender, EventArgs e) { }
    }
}