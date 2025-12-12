namespace AmadeusLATAM.MBO.AutomatedDocuments.Email
{
    partial class frmSettings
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
            this.label1 = new System.Windows.Forms.Label();
            this.EmAccount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.PwdAccount = new System.Windows.Forms.TextBox();
            this.PortSmtp = new System.Windows.Forms.TextBox();
            this.AddrSmtp = new System.Windows.Forms.TextBox();
            this.CC1 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.CC2 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.BCC1 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.BCC2 = new System.Windows.Forms.TextBox();
            this.btnConfMail = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cuenta Envío";
            // 
            // EmAccount
            // 
            this.EmAccount.Location = new System.Drawing.Point(139, 84);
            this.EmAccount.Name = "EmAccount";
            this.EmAccount.Size = new System.Drawing.Size(154, 20);
            this.EmAccount.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(279, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Puerto";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 39);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Servidor Smtp";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 116);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Cuenta Copia 1";
            // 
            // PwdAccount
            // 
            this.PwdAccount.Location = new System.Drawing.Point(139, 58);
            this.PwdAccount.Name = "PwdAccount";
            this.PwdAccount.PasswordChar = '*';
            this.PwdAccount.Size = new System.Drawing.Size(114, 20);
            this.PwdAccount.TabIndex = 2;
            // 
            // PortSmtp
            // 
            this.PortSmtp.Location = new System.Drawing.Point(323, 36);
            this.PortSmtp.Name = "PortSmtp";
            this.PortSmtp.Size = new System.Drawing.Size(91, 20);
            this.PortSmtp.TabIndex = 8;
            this.PortSmtp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.PortSmtp_KeyPress);
            // 
            // AddrSmtp
            // 
            this.AddrSmtp.Location = new System.Drawing.Point(139, 32);
            this.AddrSmtp.Name = "AddrSmtp";
            this.AddrSmtp.Size = new System.Drawing.Size(114, 20);
            this.AddrSmtp.TabIndex = 1;
            // 
            // CC1
            // 
            this.CC1.Location = new System.Drawing.Point(139, 110);
            this.CC1.Multiline = true;
            this.CC1.Name = "CC1";
            this.CC1.Size = new System.Drawing.Size(154, 20);
            this.CC1.TabIndex = 4;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 143);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Cuenta Copia 2";
            // 
            // CC2
            // 
            this.CC2.Location = new System.Drawing.Point(139, 136);
            this.CC2.Name = "CC2";
            this.CC2.Size = new System.Drawing.Size(154, 20);
            this.CC2.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(14, 169);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Cuenta Copia oculta 1";
            // 
            // BCC1
            // 
            this.BCC1.Location = new System.Drawing.Point(139, 162);
            this.BCC1.Name = "BCC1";
            this.BCC1.Size = new System.Drawing.Size(154, 20);
            this.BCC1.TabIndex = 6;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(16, 195);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(112, 13);
            this.label8.TabIndex = 14;
            this.label8.Text = "Cuenta Copia oculta 2";
            // 
            // BCC2
            // 
            this.BCC2.Location = new System.Drawing.Point(139, 188);
            this.BCC2.Name = "BCC2";
            this.BCC2.Size = new System.Drawing.Size(154, 20);
            this.BCC2.TabIndex = 7;
            // 
            // btnConfMail
            // 
            this.btnConfMail.Location = new System.Drawing.Point(123, 260);
            this.btnConfMail.Name = "btnConfMail";
            this.btnConfMail.Size = new System.Drawing.Size(75, 23);
            this.btnConfMail.TabIndex = 9;
            this.btnConfMail.Text = "Aceptar";
            this.btnConfMail.UseVisualStyleBackColor = true;
            this.btnConfMail.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.EmAccount);
            this.groupBox1.Controls.Add(this.PwdAccount);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.BCC2);
            this.groupBox1.Controls.Add(this.CC1);
            this.groupBox1.Controls.Add(this.CC2);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.AddrSmtp);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.BCC1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.PortSmtp);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(427, 226);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Configuración Correo";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(244, 260);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "Cancelar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // frmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(448, 295);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnConfMail);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmSettings";
            this.Text = "Confguración";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox EmAccount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox PwdAccount;
        private System.Windows.Forms.TextBox PortSmtp;
        private System.Windows.Forms.TextBox AddrSmtp;
        private System.Windows.Forms.TextBox CC1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox CC2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox BCC1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox BCC2;
        private System.Windows.Forms.Button btnConfMail;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
    }
}