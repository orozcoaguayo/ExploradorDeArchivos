namespace ExploradorDeArchivos
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.treeViewCarpetas = new System.Windows.Forms.TreeView();
            this.listViewArchivos = new System.Windows.Forms.ListView();
            this.txtRuta = new System.Windows.Forms.TextBox();
            this.Nombre = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Tipo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Tamaño = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // treeViewCarpetas
            // 
            this.treeViewCarpetas.Dock = System.Windows.Forms.DockStyle.Left;
            this.treeViewCarpetas.Location = new System.Drawing.Point(0, 0);
            this.treeViewCarpetas.Name = "treeViewCarpetas";
            this.treeViewCarpetas.Size = new System.Drawing.Size(252, 450);
            this.treeViewCarpetas.TabIndex = 0;
            this.treeViewCarpetas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewCarpetas_AfterSelect);
            // 
            // listViewArchivos
            // 
            this.listViewArchivos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Nombre,
            this.Tipo,
            this.Tamaño});
            this.listViewArchivos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewArchivos.FullRowSelect = true;
            this.listViewArchivos.GridLines = true;
            this.listViewArchivos.HideSelection = false;
            this.listViewArchivos.Location = new System.Drawing.Point(252, 0);
            this.listViewArchivos.Name = "listViewArchivos";
            this.listViewArchivos.Size = new System.Drawing.Size(687, 450);
            this.listViewArchivos.TabIndex = 1;
            this.listViewArchivos.UseCompatibleStateImageBehavior = false;
            this.listViewArchivos.View = System.Windows.Forms.View.Details;
            this.listViewArchivos.DoubleClick += new System.EventHandler(this.listViewArchivos_DoubleClick);
            // 
            // txtRuta
            // 
            this.txtRuta.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtRuta.Location = new System.Drawing.Point(252, 0);
            this.txtRuta.Name = "txtRuta";
            this.txtRuta.Size = new System.Drawing.Size(687, 20);
            this.txtRuta.TabIndex = 2;
            // 
            // Nombre
            // 
            this.Nombre.Text = "Nombre";
            this.Nombre.Width = 250;
            // 
            // Tipo
            // 
            this.Tipo.Width = 100;
            // 
            // Tamaño
            // 
            this.Tamaño.Width = 120;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(939, 450);
            this.Controls.Add(this.txtRuta);
            this.Controls.Add(this.listViewArchivos);
            this.Controls.Add(this.treeViewCarpetas);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView treeViewCarpetas;
        private System.Windows.Forms.ListView listViewArchivos;
        private System.Windows.Forms.TextBox txtRuta;
        private System.Windows.Forms.ColumnHeader Nombre;
        private System.Windows.Forms.ColumnHeader Tipo;
        private System.Windows.Forms.ColumnHeader Tamaño;
    }
}

