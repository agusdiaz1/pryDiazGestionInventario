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
    public partial class frmPrincipal : Form
    {
        conexionBD conexion = new conexionBD();
        public frmPrincipal()
        {
            InitializeComponent();
            conexion.ConectarBD();
        }

        private void agregarModificarYEliminarProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProductos frm = new frmProductos();
            frm.ShowDialog();
        }

        private void buscarProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBuscar frm = new frmBuscar();
            frm.ShowDialog();
        }

        private void reporteDeLosProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReportes frm = new frmReportes();
            frm.ShowDialog();
        }
    }
}
