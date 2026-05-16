using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; // Agrega esta línea para usar System.Data.SqlClient
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestor_TiendaCacao
{
    public partial class Form1 : Form
    {
        SqlConnection conexion = new SqlConnection("Server=LAPTOP-7O60SOUV\\SQLEXPRESS; Database=TiendaCacao; Integrated Security=True;");


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        public void CargarProductos()
        {
            try
            {
                conexion.Open();
                string consulta = "SELECT ID_Productos, Nombre_Producto, Descripcion, Categoria, Precio, Stock FROM PRODUCTOS";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                SqlDataAdapter adaptador = new SqlDataAdapter(comando);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dgvProductos.DataSource = tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos: " + ex.Message);

            }
            finally
            {
                conexion.Close();
            }
        }

        private void BotonCargarProductos_Click(object sender, EventArgs e)
        {
            CargarProductos();
        }
    }
}
