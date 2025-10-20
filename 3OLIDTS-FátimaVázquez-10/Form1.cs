using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _3OLIDTS_FátimaVázquez_10
{
    public partial class Form1 : Form
    {
        private string conexionSQL = "Server=localhost;port=3306;Database=formulario;Uid=root;pwd=root;";

        public Form1()
        {
            InitializeComponent();
            if (btnBuscar != null)
            {
                btnBuscar.Click += btnBuscar_Click;
            }
            CargarRegistrosEnGrid();
            ChecarDatagrid();
        }

        private DataTable ObtenerRegistros(string filtro = null)
        {
            string sql;
            if (string.IsNullOrEmpty(filtro))
            {
                sql = @"SELECT id_usr,Nombre,Apellidos,Telefono,Estatura,Edad,Genero 
                                FROM registro_usuarios ORDER BY id_usr DESC;";
            }
            else
            {
                sql = @"SELECT id_usr,Nombre,Apellidos,Telefono,Estatura,Edad,Genero FROM registro_usuarios 
                                WHERE nombre LIKE @filtro OR Apellidos LIKE @filtro OR Telefono LIKE @filtro ORDER BY id_usr DESC;";
            }
                using (MySqlConnection connection = new MySqlConnection(conexionSQL))
                using (MySqlCommand cmd =  new MySqlCommand(sql, connection))
            {
                if (!string.IsNullOrEmpty(filtro))
                {
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                }
                using(MySqlDataAdapter adapter = new MySqlDataAdapter (cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
                
        }
        private void CargarRegistrosEnGrid()
        {
            try
            {
                DataTable dt = ObtenerRegistros();
                dgvConsultas.DataSource = null;
                dgvConsultas.DataSource = dt;
                if (dgvConsultas.Columns.Contains("id_usr"))
                {
                    dgvConsultas.Columns["id_usr"].Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error" +
                    "BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void ChecarDatagrid()
        {
            if(dgvConsultas == null)
            {
                dgvConsultas = new DataGridView();
                dgvConsultas.Name = "dgvConsultas";
                dgvConsultas.Dock = DockStyle.Fill;
                dgvConsultas.ReadOnly = true;
                dgvConsultas.AllowUserToAddRows = false;
                dgvConsultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                this.Controls.Add(dgvConsultas);

            }
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = tbparametro2.Text.Trim();
            try
            {
                DataTable resultados = ObtenerRegistros(filtro);
                dgvConsultas.DataSource = null;
                dgvConsultas.DataSource = resultados;
                if (resultados.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros con ese criterio", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la busqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
