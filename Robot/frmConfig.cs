using System;
using System.Data;
using System.Windows.Forms;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities;
using AmadeusLATAM.MBO.AutomatedDocuments.PDF;



namespace Robot
{
    public partial class frmConfig : Form
    {
        public frmConfig()
        {
            InitializeComponent();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAIR_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos Sabre / A.I.R.";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpAIR")
                    this.txtAIR.Text = this.folderBrowserDialogAIR.SelectedPath;
                else
                    txtUIR.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        private void btnOkProcess_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos Almacenados";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpAIR")
                    this.txtOKProcess.Text = this.folderBrowserDialogAIR.SelectedPath;
                else
                    txtUIROKProcess.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        private void btnFailProcess_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos Fallidos";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpAIR")
                    this.txtFailProcess.Text = this.folderBrowserDialogAIR.SelectedPath;
                else
                    txtUIRFailProcess.Text = this.folderBrowserDialogAIR.SelectedPath;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.txtFailProcess.Text = this.txtOKProcess.Text;
            this.txtUIRFailProcess.Text = this.txtUIROKProcess.Text;
            if (ValidateField())
            {
                try
                {
                    Utilities oUtilities = new Utilities();
                    bool blnSave = oUtilities.saveConfiguration(string.Empty, string.Empty, string.Empty, this.txtAIR.Text.Trim(), this.txtOKProcess.Text.Trim(), this.txtFailProcess.Text.Trim(), Application.StartupPath, cbSucursal.SelectedValue.ToString(), chkNotifications.Checked, txtUIR.Text.Trim(), txtUIROKProcess.Text.Trim(), txtUIRFailProcess.Text.Trim(), txtKIU.Text.Trim(), txtKIUProcess.Text.Trim(), txtKIUFailProcess.Text.Trim(), chkIsSabreProcess.Checked, cmbCountry.SelectedItem.ToString(), txtXML.Text, txtXMLProcess.Text, txtXMLFailProcess.Text);
                    if (blnSave)
                    {
                        MessageBox.Show("Se ha guardado su configuración con éxito\r\n Debe reiniciar la aplicación para que se apliquen los cambios.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateField()
        {
            string sResult = string.Empty;
            bool blnValidate = true;

            //if (this.cbxSQLServers.Text.Length == 0)
            //{
            //    sResult += "Falta seleccionar el servidor de la base de datos" + System.Environment.NewLine;
            //    blnValidate = false;
            //}

            //if (this.txtUser.Text.Length == 0)
            //{
            //    sResult += "Falta ingresar el usuario de la base de datos" + System.Environment.NewLine;
            //    blnValidate = false;
            //}

            if (this.txtAIR.Text.Length == 0)
            {
                sResult += "Falta ingresar ruta donde se encuentran los archivos a leer" + System.Environment.NewLine;
                blnValidate = false;
            }

            if (this.txtOKProcess.Text.Length == 0)
            {
                sResult += "Falta ingresar ruta donde se almacenan los archivos procesados" + System.Environment.NewLine;
                blnValidate = false;
            }

            if (this.txtFailProcess.Text.Length == 0)
            {
                sResult += "Falta ingresar ruta donde se almacenan los archivos no procesados" + System.Environment.NewLine;
                blnValidate = false;
            }

            if (chkIsSabreProcess.Checked)
            {
                if (this.txtUIR.Text.Length == 0)
                {
                    sResult += "Falta ingresar ruta donde se encuentran los archivos UIR a leer" + System.Environment.NewLine;
                    blnValidate = false;
                }

                if (this.txtUIROKProcess.Text.Length == 0)
                {
                    sResult += "Falta ingresar ruta donde se almacenan los archivos UIR procesados" + System.Environment.NewLine;
                    blnValidate = false;
                }

                if (this.txtUIRFailProcess.Text.Length == 0)
                {
                    sResult += "Falta ingresar ruta donde se almacenan los archivos UIR no procesados" + System.Environment.NewLine;
                    blnValidate = false;
                }
            }

            if (!blnValidate)
            {
                MessageBox.Show(sResult, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return blnValidate;
        }

        private void frmConfig_Load(object sender, EventArgs e)
        {
            try
            {
                CargaSucursales();

                RoutesFiles oRoutesFiles = new RoutesFiles();
                Utilities oUtilities = new Utilities();
                oRoutesFiles = oUtilities.LoadXML(Application.StartupPath);
                //loadSQLServers();
                //this.cbxSQLServers.SelectedItem = oRoutesFiles.SQLserver;
                //this.txtUser.Text = oRoutesFiles.SQLuser;
                //this.txtPassword.Text = oRoutesFiles.SQLPassword;


                if (oRoutesFiles.PathAir.Count >= 1)
                {
                    this.txtAIR.Text = oRoutesFiles.PathAir[0];
                    this.txtOKProcess.Text = oRoutesFiles.PathOkProcess[0];
                    this.txtFailProcess.Text = oRoutesFiles.PathFailProcess[0];
                }

                if (oRoutesFiles.PathAir.Count > 1)
                {

                    txtUIR.Text = oRoutesFiles.PathAir[1];
                    txtUIROKProcess.Text = oRoutesFiles.PathOkProcess[1];
                    txtUIRFailProcess.Text = oRoutesFiles.PathFailProcess[1];
                    txtKIUProcess.Text = oRoutesFiles.PathOkProcess[2];
                    txtKIU.Text = oRoutesFiles.PathAir[2];
                    txtKIUFailProcess.Text = oRoutesFiles.PathFailProcess[2];
                    txtXML.Text = oRoutesFiles.PathAir[3];
                    txtXMLFailProcess.Text = oRoutesFiles.PathFailProcess[3];
                    txtXMLProcess.Text = oRoutesFiles.PathOkProcess[3];
                    chkIsSabreProcess.Checked = oRoutesFiles.IsSabreProc;

                    if (oRoutesFiles.VrsAlk == 1)
                    {
                        btnFactura.Visible = true;
                    }
                    else
                    {
                        btnFactura.Visible = false;
                    }
                }

                cmbCountry.SelectedItem = oRoutesFiles.Country;
                cbSucursal.SelectedValue = oRoutesFiles.BranchId;
                chkNotifications.Checked = oRoutesFiles.ShowNotifications;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargaSucursales()
        {
            try
            {
                System.Data.SqlClient.SqlConnection cnn = new System.Data.SqlClient.SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["dbDocAut"].ToString());
                cnn.Open();

                string strSQl = "SELECT [ID],[Name] FROM [dbo].[TravelAgencyBranches]";
                System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(strSQl, cnn);
                DataSet dsdatos = new DataSet();
                System.Data.SqlClient.SqlDataAdapter cDA = new System.Data.SqlClient.SqlDataAdapter(cmd);
                cDA.Fill(dsdatos);


                this.cbSucursal.DataSource = dsdatos.Tables[0];
                this.cbSucursal.ValueMember = "Id";
                this.cbSucursal.DisplayMember = "Name";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show(ex.InnerException.ToString());
            }
        }

        private void btnSQLServers_Click(object sender, EventArgs e)
        {
            try
            {
                loadSQLServers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se ha presentado un error: " + ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void loadSQLServers()
        {
            //if (cbxSQLServers.Items.Count == 0)
            //{
            //    SqlDataSourceEnumerator servidores;
            //    servidores = SqlDataSourceEnumerator.Instance;
            //    DataTable tablaServidores = new DataTable();
            //    ArrayList listaServidores = new ArrayList();
            //    if (tablaServidores.Rows.Count == 0)
            //    {
            //        tablaServidores = servidores.GetDataSources();
            //        foreach (DataRow rowServidor in tablaServidores.Rows)
            //        {
            //            if (rowServidor["InstanceName"].ToString() == string.Empty)
            //            {
            //                listaServidores.Add(rowServidor["ServerName"].ToString());
            //            }
            //            else
            //            {
            //                listaServidores.Add(rowServidor["ServerName"] + "\\" + rowServidor["InstanceName"]);
            //            }
            //        }
            //    }
            //    cbxSQLServers.DataSource = listaServidores;
            //}
        }

        private void chkEmpty_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkEmpty.Checked)
            //{
            //    txtPassword.Text = string.Empty;
            //}
        }

        private void txtOKProcess_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos KIU";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpKIU")
                    this.txtKIU.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos KIU Almacenados";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpKIU")
                    this.txtKIUProcess.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        //private void button7_Click(object sender, EventArgs e)
        //{
        //    frmSettings ConfigEmail = new frmSettings();
        //    ConfigEmail.ShowDialog();
        //}

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void btnFactura_Click(object sender, EventArgs e)
        {
            frmConfigPdf ConfigFactura = new frmConfigPdf();
            ConfigFactura.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos KIU";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpXML")
                    this.txtXML.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos KIU";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpXML")
                    this.txtXMLProcess.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.folderBrowserDialogAIR.Description = "Ruta Archivos KIU";

            if (this.folderBrowserDialogAIR.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                if (tbcAIR_UIR.SelectedTab.Name == "tbpXML")
                    this.txtXMLFailProcess.Text = this.folderBrowserDialogAIR.SelectedPath;

            }
        }
    }
}
