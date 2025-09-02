namespace pryDiazGestionInventario
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.mnuInicio = new System.Windows.Forms.MenuStrip();
            this.inventarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarModificarYEliminarProductosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buscarProductosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reporteDeLosProductosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuInicio.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuInicio
            // 
            this.mnuInicio.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inventarioToolStripMenuItem});
            this.mnuInicio.Location = new System.Drawing.Point(0, 0);
            this.mnuInicio.Name = "mnuInicio";
            this.mnuInicio.Size = new System.Drawing.Size(1022, 24);
            this.mnuInicio.TabIndex = 0;
            this.mnuInicio.Text = "menuStrip1";
            // 
            // inventarioToolStripMenuItem
            // 
            this.inventarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarModificarYEliminarProductosToolStripMenuItem,
            this.buscarProductosToolStripMenuItem,
            this.reporteDeLosProductosToolStripMenuItem});
            this.inventarioToolStripMenuItem.Name = "inventarioToolStripMenuItem";
            this.inventarioToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
            this.inventarioToolStripMenuItem.Text = "Inventario";
            // 
            // agregarModificarYEliminarProductosToolStripMenuItem
            // 
            this.agregarModificarYEliminarProductosToolStripMenuItem.Name = "agregarModificarYEliminarProductosToolStripMenuItem";
            this.agregarModificarYEliminarProductosToolStripMenuItem.Size = new System.Drawing.Size(285, 22);
            this.agregarModificarYEliminarProductosToolStripMenuItem.Text = "Agregar, Modificar y Eliminar productos";
            this.agregarModificarYEliminarProductosToolStripMenuItem.Click += new System.EventHandler(this.agregarModificarYEliminarProductosToolStripMenuItem_Click);
            // 
            // buscarProductosToolStripMenuItem
            // 
            this.buscarProductosToolStripMenuItem.Name = "buscarProductosToolStripMenuItem";
            this.buscarProductosToolStripMenuItem.Size = new System.Drawing.Size(285, 22);
            this.buscarProductosToolStripMenuItem.Text = "Buscar Productos";
            this.buscarProductosToolStripMenuItem.Click += new System.EventHandler(this.buscarProductosToolStripMenuItem_Click);
            // 
            // reporteDeLosProductosToolStripMenuItem
            // 
            this.reporteDeLosProductosToolStripMenuItem.Name = "reporteDeLosProductosToolStripMenuItem";
            this.reporteDeLosProductosToolStripMenuItem.Size = new System.Drawing.Size(285, 22);
            this.reporteDeLosProductosToolStripMenuItem.Text = "Reporte de los productos";
            this.reporteDeLosProductosToolStripMenuItem.Click += new System.EventHandler(this.reporteDeLosProductosToolStripMenuItem_Click);
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.ClientSize = new System.Drawing.Size(1022, 450);
            this.Controls.Add(this.mnuInicio);
            this.MainMenuStrip = this.mnuInicio;
            this.Name = "frmPrincipal";
            this.Text = "Home";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.mnuInicio.ResumeLayout(false);
            this.mnuInicio.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuInicio;
        private System.Windows.Forms.ToolStripMenuItem inventarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarModificarYEliminarProductosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem buscarProductosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reporteDeLosProductosToolStripMenuItem;
    }
}