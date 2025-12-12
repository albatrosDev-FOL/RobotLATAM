namespace AmadeusLATAM.MBO.AutomatedDocuments.ExternalBranches
{
    partial class FrmSettingExtBranch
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAgregarSucursalExt = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.treeIntBranch = new System.Windows.Forms.TreeView();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnAgregarSucursalExt);
            this.groupBox1.Controls.Add(this.btnEliminar);
            this.groupBox1.Controls.Add(this.treeIntBranch);
            this.groupBox1.Location = new System.Drawing.Point(34, 32);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(516, 369);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Configurar Sucursales Externas";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 17);
            this.label1.TabIndex = 4;
            this.label1.Text = "Sucursales Internas";
            // 
            // btnAgregarSucursalExt
            // 
            this.btnAgregarSucursalExt.Location = new System.Drawing.Point(265, 327);
            this.btnAgregarSucursalExt.Name = "btnAgregarSucursalExt";
            this.btnAgregarSucursalExt.Size = new System.Drawing.Size(219, 31);
            this.btnAgregarSucursalExt.TabIndex = 3;
            this.btnAgregarSucursalExt.Text = "Agregar Sucursal Externa";
            this.btnAgregarSucursalExt.UseVisualStyleBackColor = true;
            this.btnAgregarSucursalExt.Click += new System.EventHandler(this.btnAgregarSucursalExt_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(42, 327);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 31);
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // treeIntBranch
            // 
            this.treeIntBranch.Location = new System.Drawing.Point(42, 64);
            this.treeIntBranch.Name = "treeIntBranch";
            this.treeIntBranch.Size = new System.Drawing.Size(442, 257);
            this.treeIntBranch.TabIndex = 0;
            // 
            // FrmSettingExtBranch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(589, 442);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmSettingExtBranch";
            this.Text = "Configuracion de Sucursales Externas";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAgregarSucursalExt;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TreeView treeIntBranch;
    }
}