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
    public partial class frmReportes : Form
    {
        conexionBD conexion = new conexionBD();
        public frmReportes()
        {
            InitializeComponent();
        }

        private void frmReportes_Load(object sender, EventArgs e)
        {
            try
            {
                conexion.CargarChart(chrReportes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar chart: " + ex.Message);
            }
        }
    }
}
