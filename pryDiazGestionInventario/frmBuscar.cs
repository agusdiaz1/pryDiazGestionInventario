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
    public partial class frmBuscar : Form
    {
        conexionBD conexion = new conexionBD();
        public frmBuscar()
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

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.Trim();
            try
            {
                var lista = conexion.ObtenerProductos();
                var filtrada = lista.FindAll(p =>
                    p.codigo.ToString() == busqueda ||
                    p.nombre.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0
                );

                dgvProductos.DataSource = null;
                dgvProductos.DataSource = filtrada;

                if (filtrada.Count == 0)
                    MessageBox.Show("No se encontraron productos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void btnActualizarLista_Click(object sender, EventArgs e)
        {
            ActualizarDGV();
        }
    }
}
