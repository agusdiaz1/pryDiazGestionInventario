using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace pryDiazGestionInventario
{
    public class conexionBD
    {
        OleDbConnection coneccionBaseDatos;
        public string nombreBaseDeDatos;

        public conexionBD()
        {
            string rutaBD = Application.StartupPath + "\\productos.accdb";
            coneccionBaseDatos = new OleDbConnection(
                "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + rutaBD
            );
            nombreBaseDeDatos = rutaBD;
        }

        public void ConectarBD()
        {
            try
            {
                if (coneccionBaseDatos.State != ConnectionState.Open)
                {
                    coneccionBaseDatos.Open();
                    MessageBox.Show("Conectado a " + nombreBaseDeDatos);
                    coneccionBaseDatos.Close();
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al conectar: " + error.Message);
            }
        }

        //Agregar producto
        public void AgregarProducto(Productos producto)
        {
            using (OleDbConnection con = new OleDbConnection(coneccionBaseDatos.ConnectionString))
            {
                string query = "INSERT INTO Productos (Codigo, Nombre, Descripcion, Precio, Stock) " +
                               "VALUES (@Codigo, @Nombre, @Descripcion, @Precio, @Stock)";
                using (OleDbCommand cmd = new OleDbCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Codigo", producto.codigo);
                    cmd.Parameters.AddWithValue("@Nombre", producto.nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", producto.descripcion);
                    cmd.Parameters.AddWithValue("@Precio", producto.precio);
                    cmd.Parameters.AddWithValue("@Stock", producto.stock);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Modificar producto
        public void ModificarProducto(Productos producto)
        {
            using (OleDbConnection con = new OleDbConnection(coneccionBaseDatos.ConnectionString))
            {
                string query = "UPDATE Productos SET Codigo=@Codigo, Nombre=@Nombre, Descripcion=@Descripcion, " +
                               "Precio=@Precio, Stock=@Stock WHERE Id=@Id";
                using (OleDbCommand cmd = new OleDbCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Codigo", producto.codigo);
                    cmd.Parameters.AddWithValue("@Nombre", producto.nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", producto.descripcion);
                    cmd.Parameters.AddWithValue("@Precio", producto.precio);
                    cmd.Parameters.AddWithValue("@Stock", producto.stock);
                    cmd.Parameters.AddWithValue("@Id", producto.Id); //clave primaria de Access

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Eliminar producto
        public void EliminarProducto(string codigo)
        {
            using (OleDbConnection con = new OleDbConnection(coneccionBaseDatos.ConnectionString))
            {
                string query = "DELETE FROM Productos WHERE Codigo=@Codigo";
                using (OleDbCommand cmd = new OleDbCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Codigo", codigo);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Obtener todos los productos
        public List<Productos> ObtenerProductos()
        {
            List<Productos> lista = new List<Productos>();
            using (OleDbConnection con = new OleDbConnection(coneccionBaseDatos.ConnectionString))
            {
                string query = "SELECT Id, Codigo, Nombre, Descripcion, Precio, Stock FROM Productos";
                using (OleDbCommand cmd = new OleDbCommand(query, con))
                {
                    con.Open();
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Productos p = new Productos
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                codigo = reader["Codigo"].ToString() ,
                                nombre = reader["Nombre"].ToString(),
                                descripcion = reader["Descripcion"].ToString(),
                                precio = Convert.ToDouble(reader["Precio"]),
                                stock = Convert.ToInt32(reader["Stock"])
                            };
                            lista.Add(p);
                        }
                    }
                }
            }
            return lista;
        }

        //Cargar datos en un gráfico
        public void CargarChart(Chart chart)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();

            ChartArea area = new ChartArea();
            chart.ChartAreas.Add(area);

            Series serie = new Series
            {
                Name = "StockProductos",
                ChartType = SeriesChartType.Column
            };

            List<Productos> productos = ObtenerProductos();
            foreach (Productos p in productos)
            {
                serie.Points.AddXY(p.nombre, p.stock);
            }

            chart.Series.Add(serie);
            chart.Invalidate();
        }
    }
}
    

