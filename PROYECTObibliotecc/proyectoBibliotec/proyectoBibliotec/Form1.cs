using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace ProyectoBibliotec
{
    public partial class Form1 : Form
    {
        SqlConnection conexion = new SqlConnection("Server=COIN_COMPUTERS\\SQLEXPRESS;Database=BibliotecDB;Trusted_Connection=True;TrustServerCertificate=True;");


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarLibros();
        }

        private void CargarCategorias()
        {
            try
            {
                cmbCategoria.DataSource = null; 
                SqlDataAdapter da = new SqlDataAdapter("SELECT DISTINCT Nombre, IdCategoria FROM Categorias", conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbCategoria.DataSource = dt;
                cmbCategoria.DisplayMember = "Nombre";
                cmbCategoria.ValueMember = "IdCategoria";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
            }
        }



        private void CargarLibros()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("EXEC MostrarLibros", conexion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLibros.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar libros: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtID.Clear();
            txtTitulo.Clear();
            txtAutor.Clear();
            txtEditorial.Clear();
            chkDisponible.Checked = false;
            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if (txtTitulo.Text == "" || txtAutor.Text == "" || txtEditorial.Text == "")
            {
                MessageBox.Show("Complete todos los campos antes de grabar.");
                return;
            }

            try
            {
                SqlCommand cmd = new SqlCommand("InsertarLibro", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Titulo", txtTitulo.Text);
                cmd.Parameters.AddWithValue("@Autor", txtAutor.Text);
                cmd.Parameters.AddWithValue("@Editorial", txtEditorial.Text);
                cmd.Parameters.AddWithValue("@Disponible", chkDisponible.Checked);
                cmd.Parameters.AddWithValue("@IdCategoria", cmbCategoria.SelectedValue);

                conexion.Open();
                cmd.ExecuteNonQuery();
                conexion.Close();

                MessageBox.Show("📗 Libro agregado correctamente.");
                CargarLibros();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al grabar: " + ex.Message);
                conexion.Close();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Seleccione un libro para eliminar.");
                return;
            }

            if (!int.TryParse(txtID.Text, out int idLibro))
            {
                MessageBox.Show("El ID debe ser un número válido.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "¿Está seguro que desea eliminar este libro?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
                return;

            try
            {
                SqlCommand cmd = new SqlCommand("EliminarLibro", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdLibro", idLibro);

                conexion.Open();
                cmd.ExecuteNonQuery();
                conexion.Close();

                MessageBox.Show("🗑️ Libro eliminado correctamente.");
                CargarLibros();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
                conexion.Close();
            }
        }



        private void dgvLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvLibros.Rows[e.RowIndex].Cells["IdLibro"].Value != null)
            {
                txtID.Text = dgvLibros.Rows[e.RowIndex].Cells["IdLibro"].Value.ToString();
                txtTitulo.Text = dgvLibros.Rows[e.RowIndex].Cells["Titulo"].Value.ToString();
                txtAutor.Text = dgvLibros.Rows[e.RowIndex].Cells["Autor"].Value.ToString();
                txtEditorial.Text = dgvLibros.Rows[e.RowIndex].Cells["Editorial"].Value.ToString();
                chkDisponible.Checked = Convert.ToBoolean(dgvLibros.Rows[e.RowIndex].Cells["Disponible"].Value);
                cmbCategoria.Text = dgvLibros.Rows[e.RowIndex].Cells["Categoria"].Value.ToString();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("🖨️ Función de impresión aún no implementada.");
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten números en el ID.");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}

