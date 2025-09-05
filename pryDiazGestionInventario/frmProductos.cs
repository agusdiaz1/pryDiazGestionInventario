using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryDiazGestionInventario
{
    public partial class frmProductos : Form
    {
        conexionBD conexion = new conexionBD();
        public Productos productoAModificar = null;
        public frmProductos()
        {
            InitializeComponent();
            ActualizarDGV();
        }

        public void ActualizarDGV()
        {
            try
            {
                var productos = conexion.ObtenerProductos();
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = productos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la lista: " + ex.Message);
            }
        }

        public void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Productos p = new Productos
                {
                    codigo = txtCodigo.Text,
                    nombre = txtNombre.Text,
                    descripcion = txtDescripcion.Text,
                    precio = double.Parse(txtPrecio.Text),
                    stock = int.Parse(txtStock.Text)
                };

                conexion.AgregarProducto(p);
                MessageBox.Show("Producto agregado correctamente.");
                ActualizarDGV();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar producto: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (productoAModificar == null)
            {
                try
                {
                    string codigo = txtCodigo.Text;
                    productoAModificar = conexion.ObtenerProductos().Find(p => p.codigo == codigo);

                    if (productoAModificar != null)
                    {
                        LimpiarCampos();
                        txtNombre.Text = productoAModificar.nombre;
                        txtDescripcion.Text = productoAModificar.descripcion;
                        txtPrecio.Text = productoAModificar.precio.ToString();
                        txtStock.Text = productoAModificar.stock.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Producto no encontrado.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            else
            {
                try
                {
                    productoAModificar.nombre = txtNombre.Text;
                    productoAModificar.descripcion = txtDescripcion.Text;
                    productoAModificar.precio = double.Parse(txtPrecio.Text);
                    productoAModificar.stock = int.Parse(txtStock.Text);

                    conexion.ModificarProducto(productoAModificar);
                    MessageBox.Show("Producto modificado correctamente.");
                    productoAModificar = null;
                    ActualizarDGV();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al modificar: " + ex.Message);
                    LimpiarCampos();
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txtCodigo.Text;
                conexion.EliminarProducto(codigo);
                MessageBox.Show("Producto eliminado correctamente.");
                ActualizarDGV();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar producto: " + ex.Message);
            }
        }
    }
}
