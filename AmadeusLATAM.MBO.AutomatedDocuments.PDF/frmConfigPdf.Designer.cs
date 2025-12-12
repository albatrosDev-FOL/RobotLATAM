using System.Windows.Forms;

namespace AmadeusLATAM.MBO.AutomatedDocuments.PDF
{
    partial class frmConfigPdf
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
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ComboFeeEx = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboDescuentos = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.comboExtras = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboHotInt = new System.Windows.Forms.ComboBox();
            this.comboHotNal = new System.Windows.Forms.ComboBox();
            this.comboMarkup = new System.Windows.Forms.ComboBox();
            this.comboFee = new System.Windows.Forms.ComboBox();
            this.hotInt = new System.Windows.Forms.Label();
            this.hotNal = new System.Windows.Forms.Label();
            this.Markup = new System.Windows.Forms.Label();
            this.Fee = new System.Windows.Forms.Label();
            this.Cerrar = new System.Windows.Forms.Button();
            this.Guardar = new System.Windows.Forms.Button();
            this.folderBrowserPDF = new System.Windows.Forms.FolderBrowserDialog();
            this.listSucursales = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listSucursalSelec = new System.Windows.Forms.ListView();
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.BtnAgregar = new System.Windows.Forms.Button();
            this.BtnDevolver = new System.Windows.Forms.Button();
            this.btnAgregarTodos = new System.Windows.Forms.Button();
            this.btnDevolverTodos = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ComboFeeEx);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.comboDescuentos);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.comboExtras);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.comboHotInt);
            this.groupBox1.Controls.Add(this.comboHotNal);
            this.groupBox1.Controls.Add(this.comboFee);
            this.groupBox1.Controls.Add(this.hotInt);
            this.groupBox1.Controls.Add(this.hotNal);
            this.groupBox1.Controls.Add(this.Fee);
            this.groupBox1.Location = new System.Drawing.Point(12, 41);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(371, 195);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SubProductos";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(144, 81);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(198, 21);
            this.comboBox1.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Markup Hoteles";
            // 
            // ComboFeeEx
            // 
            this.ComboFeeEx.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ComboFeeEx.FormattingEnabled = true;
            this.ComboFeeEx.Location = new System.Drawing.Point(156, 50);
            this.ComboFeeEx.Name = "ComboFeeEx";
            this.ComboFeeEx.Size = new System.Drawing.Size(198, 21);
            this.ComboFeeEx.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Descuentos";
            // 
            // comboDescuentos
            // 
            this.comboDescuentos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDescuentos.FormattingEnabled = true;
            this.comboDescuentos.Location = new System.Drawing.Point(156, 76);
            this.comboDescuentos.Name = "comboDescuentos";
            this.comboDescuentos.Size = new System.Drawing.Size(198, 21);
            this.comboDescuentos.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "FEE Extras";
            // 
            // comboExtras
            // 
            this.comboExtras.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboExtras.FormattingEnabled = true;
            this.comboExtras.Location = new System.Drawing.Point(156, 157);
            this.comboExtras.Name = "comboExtras";
            this.comboExtras.Size = new System.Drawing.Size(198, 21);
            this.comboExtras.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 165);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Extras";
            // 
            // comboHotInt
            // 
            this.comboHotInt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHotInt.FormattingEnabled = true;
            this.comboHotInt.Location = new System.Drawing.Point(156, 131);
            this.comboHotInt.Name = "comboHotInt";
            this.comboHotInt.Size = new System.Drawing.Size(198, 21);
            this.comboHotInt.TabIndex = 3;
            // 
            // comboHotNal
            // 
            this.comboHotNal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHotNal.FormattingEnabled = true;
            this.comboHotNal.Location = new System.Drawing.Point(156, 104);
            this.comboHotNal.Name = "comboHotNal";
            this.comboHotNal.Size = new System.Drawing.Size(198, 21);
            this.comboHotNal.TabIndex = 2;
            // 
            // comboMarkup
            // 
            this.comboMarkup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMarkup.FormattingEnabled = true;
            this.comboMarkup.Location = new System.Drawing.Point(144, 55);
            this.comboMarkup.Name = "comboMarkup";
            this.comboMarkup.Size = new System.Drawing.Size(198, 21);
            this.comboMarkup.TabIndex = 1;
            // 
            // comboFee
            // 
            this.comboFee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFee.FormattingEnabled = true;
            this.comboFee.Location = new System.Drawing.Point(156, 24);
            this.comboFee.Name = "comboFee";
            this.comboFee.Size = new System.Drawing.Size(198, 21);
            this.comboFee.TabIndex = 0;
            // 
            // hotInt
            // 
            this.hotInt.AutoSize = true;
            this.hotInt.Location = new System.Drawing.Point(18, 141);
            this.hotInt.Name = "hotInt";
            this.hotInt.Size = new System.Drawing.Size(96, 13);
            this.hotInt.TabIndex = 3;
            this.hotInt.Text = "Hotel Internacional";
            // 
            // hotNal
            // 
            this.hotNal.AutoSize = true;
            this.hotNal.Location = new System.Drawing.Point(18, 114);
            this.hotNal.Name = "hotNal";
            this.hotNal.Size = new System.Drawing.Size(77, 13);
            this.hotNal.TabIndex = 2;
            this.hotNal.Text = "Hotel Nacional";
            // 
            // Markup
            // 
            this.Markup.AutoSize = true;
            this.Markup.Location = new System.Drawing.Point(6, 55);
            this.Markup.Name = "Markup";
            this.Markup.Size = new System.Drawing.Size(46, 13);
            this.Markup.TabIndex = 1;
            this.Markup.Text = "Markup ";
            // 
            // Fee
            // 
            this.Fee.AutoSize = true;
            this.Fee.Location = new System.Drawing.Point(18, 27);
            this.Fee.Name = "Fee";
            this.Fee.Size = new System.Drawing.Size(25, 13);
            this.Fee.TabIndex = 0;
            this.Fee.Text = "Fee";
            // 
            // Cerrar
            // 
            this.Cerrar.Location = new System.Drawing.Point(308, 12);
            this.Cerrar.Name = "Cerrar";
            this.Cerrar.Size = new System.Drawing.Size(75, 23);
            this.Cerrar.TabIndex = 7;
            this.Cerrar.Text = "Cerrar";
            this.Cerrar.UseVisualStyleBackColor = true;
            this.Cerrar.Click += new System.EventHandler(this.Cerrar_Click);
            // 
            // Guardar
            // 
            this.Guardar.Location = new System.Drawing.Point(227, 12);
            this.Guardar.Name = "Guardar";
            this.Guardar.Size = new System.Drawing.Size(75, 23);
            this.Guardar.TabIndex = 8;
            this.Guardar.Text = "Guardar";
            this.Guardar.UseVisualStyleBackColor = true;
            this.Guardar.Click += new System.EventHandler(this.Guardar_Click);
            // 
            // listSucursales
            // 
            this.listSucursales.Alignment = System.Windows.Forms.ListViewAlignment.Left;
            this.listSucursales.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.listSucursales.Location = new System.Drawing.Point(12, 46);
            this.listSucursales.Margin = new System.Windows.Forms.Padding(2);
            this.listSucursales.Name = "listSucursales";
            this.listSucursales.Size = new System.Drawing.Size(180, 146);
            this.listSucursales.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.listSucursales.TabIndex = 9;
            this.listSucursales.UseCompatibleStateImageBehavior = false;
            this.listSucursales.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Sucursales Creadas";
            this.columnHeader1.Width = 234;
            // 
            // listSucursalSelec
            // 
            this.listSucursalSelec.Alignment = System.Windows.Forms.ListViewAlignment.Left;
            this.listSucursalSelec.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader2});
            this.listSucursalSelec.Location = new System.Drawing.Point(251, 46);
            this.listSucursalSelec.Margin = new System.Windows.Forms.Padding(2);
            this.listSucursalSelec.Name = "listSucursalSelec";
            this.listSucursalSelec.Size = new System.Drawing.Size(162, 146);
            this.listSucursalSelec.TabIndex = 10;
            this.listSucursalSelec.UseCompatibleStateImageBehavior = false;
            this.listSucursalSelec.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Sucursales Seleccionadas";
            this.columnHeader2.Width = 210;
            // 
            // BtnAgregar
            // 
            this.BtnAgregar.Location = new System.Drawing.Point(202, 98);
            this.BtnAgregar.Margin = new System.Windows.Forms.Padding(2);
            this.BtnAgregar.Name = "BtnAgregar";
            this.BtnAgregar.Size = new System.Drawing.Size(34, 19);
            this.BtnAgregar.TabIndex = 11;
            this.BtnAgregar.Text = ">";
            this.toolTip1.SetToolTip(this.BtnAgregar, "Agregar Sucursal");
            this.BtnAgregar.UseVisualStyleBackColor = true;
            this.BtnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click);
            // 
            // BtnDevolver
            // 
            this.BtnDevolver.Location = new System.Drawing.Point(202, 121);
            this.BtnDevolver.Margin = new System.Windows.Forms.Padding(2);
            this.BtnDevolver.Name = "BtnDevolver";
            this.BtnDevolver.Size = new System.Drawing.Size(34, 19);
            this.BtnDevolver.TabIndex = 12;
            this.BtnDevolver.Text = "<";
            this.toolTip1.SetToolTip(this.BtnDevolver, "Retornar sucursal");
            this.BtnDevolver.UseVisualStyleBackColor = true;
            this.BtnDevolver.Click += new System.EventHandler(this.BtnDevolver_Click);
            // 
            // btnAgregarTodos
            // 
            this.btnAgregarTodos.Location = new System.Drawing.Point(202, 74);
            this.btnAgregarTodos.Margin = new System.Windows.Forms.Padding(2);
            this.btnAgregarTodos.Name = "btnAgregarTodos";
            this.btnAgregarTodos.Size = new System.Drawing.Size(34, 19);
            this.btnAgregarTodos.TabIndex = 13;
            this.btnAgregarTodos.Text = ">>";
            this.toolTip1.SetToolTip(this.btnAgregarTodos, "Agregar Todos");
            this.btnAgregarTodos.UseVisualStyleBackColor = true;
            this.btnAgregarTodos.Click += new System.EventHandler(this.btnAgregarTodos_Click);
            // 
            // btnDevolverTodos
            // 
            this.btnDevolverTodos.Location = new System.Drawing.Point(203, 145);
            this.btnDevolverTodos.Margin = new System.Windows.Forms.Padding(2);
            this.btnDevolverTodos.Name = "btnDevolverTodos";
            this.btnDevolverTodos.Size = new System.Drawing.Size(34, 19);
            this.btnDevolverTodos.TabIndex = 14;
            this.btnDevolverTodos.Text = "<<";
            this.toolTip1.SetToolTip(this.btnDevolverTodos, "Retornar Todos");
            this.btnDevolverTodos.UseVisualStyleBackColor = true;
            this.btnDevolverTodos.Click += new System.EventHandler(this.btnDevolverTodos_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.listSucursalSelec);
            this.groupBox3.Controls.Add(this.btnDevolverTodos);
            this.groupBox3.Controls.Add(this.listSucursales);
            this.groupBox3.Controls.Add(this.btnAgregarTodos);
            this.groupBox3.Controls.Add(this.BtnAgregar);
            this.groupBox3.Controls.Add(this.BtnDevolver);
            this.groupBox3.Location = new System.Drawing.Point(11, 414);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(426, 8);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Sucursales que no Generan Facturación Automática";
            this.groupBox3.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.checkBox1);
            this.groupBox2.Controls.Add(this.comboBox2);
            this.groupBox2.Controls.Add(this.comboBox3);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.comboBox1);
            this.groupBox2.Controls.Add(this.comboMarkup);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.Markup);
            this.groupBox2.Location = new System.Drawing.Point(12, 242);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(371, 164);
            this.groupBox2.TabIndex = 16;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Markup";
            // 
            // comboBox2
            // 
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(144, 131);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(198, 21);
            this.comboBox2.TabIndex = 13;
            // 
            // comboBox3
            // 
            this.comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Location = new System.Drawing.Point(144, 106);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(198, 21);
            this.comboBox3.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 131);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Markup Internacional";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 106);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Markup Extra";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(8, 24);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(110, 17);
            this.checkBox1.TabIndex = 15;
            this.checkBox1.Text = "Markup Detallado";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // frmConfigPdf
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(405, 412);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.Guardar);
            this.Controls.Add(this.Cerrar);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmConfigPdf";
            this.Text = "Documentador Automatico - Configuración Factura PDF";
            this.Load += new System.EventHandler(this.frmConfigPdf_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox comboHotInt;
        private System.Windows.Forms.ComboBox comboHotNal;
        private System.Windows.Forms.ComboBox comboMarkup;
        private System.Windows.Forms.ComboBox comboFee;
        private System.Windows.Forms.Label hotInt;
        private System.Windows.Forms.Label hotNal;
        private System.Windows.Forms.Label Markup;
        private System.Windows.Forms.Label Fee;
        private System.Windows.Forms.Button Cerrar;
        private System.Windows.Forms.Button Guardar;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserPDF;
        private System.Windows.Forms.ComboBox comboExtras;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView listSucursales;
        private System.Windows.Forms.ListView listSucursalSelec;
        private System.Windows.Forms.Button BtnAgregar;
        private System.Windows.Forms.Button BtnDevolver;
        private Button btnAgregarTodos;
        private Button btnDevolverTodos;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private GroupBox groupBox3;
        private ToolTip toolTip1;
        private ComboBox comboDescuentos;
        private Label label1;
        private ComboBox ComboFeeEx;
        private Label label3;
        private ComboBox comboBox1;
        private Label label4;
        private GroupBox groupBox2;
        private CheckBox checkBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private Label label5;
        private Label label6;
    }
}