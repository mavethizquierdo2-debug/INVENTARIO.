using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace Inventario
{
    public partial class Form1 : Form
    {
        string conexionString = "Data Source=DESKTOP-RF1N9IL;Initial Catalog=Inventario;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string CodigoP = txtCodigo.Text;
            string NombreP = txtNombre.Text;
            string DescripcionP = txtDescripcion.Text;
            string PrecioVenta = txtPrecioV.Text;
            string PrecioCompra = txtPrecioC.Text;

            using (SqlConnection conexion = new SqlConnection(conexionString))
            {
                string query = "INSERT INTO Productos(CodigoP, NombreP, DescripcionP, PrecioVenta, PrecioCompra) VALUES (@CodigoP, @NombreP, @DescripcionP, @PrecioVenta, @PrecioCompra)";
                SqlCommand comando = new SqlCommand(query, conexion);

                comando.Parameters.AddWithValue("@CodigoP", CodigoP);
                comando.Parameters.AddWithValue("@NombreP", NombreP);
                comando.Parameters.AddWithValue("@DescripcionP", DescripcionP);
                comando.Parameters.AddWithValue("@PrecioVenta", PrecioVenta);
                comando.Parameters.AddWithValue("@PrecioCompra", PrecioCompra);

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    MessageBox.Show("Datos guardados correctamente");
                    txtCodigo.Clear();
                    txtNombre.Clear();
                    txtDescripcion.Clear();
                    txtPrecioV.Clear();
                    txtPrecioC.Clear();

                    CargarDatos();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar");
                }
            }
        }
                private void CargarDatos()
                {
                    using (SqlConnection conexion = new SqlConnection(conexionString))
                    {
                        try
                        {
                            conexion.Open();
                            string query = "SELECT CodigoP, NombreP, DescripcionP, PrecioVenta, PrecioCompra FROM Productos";
                            SqlDataAdapter adaptador = new SqlDataAdapter(query, conexion);
                            DataTable tabla = new DataTable();
                            adaptador.Fill(tabla);
                            dgvProductos.DataSource = tabla;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error al cargar datos: " + ex.Message);
                        }

                    }

                }




            
        
    }
}
    

