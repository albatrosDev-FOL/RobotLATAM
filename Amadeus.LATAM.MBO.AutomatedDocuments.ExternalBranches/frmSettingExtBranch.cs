using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities;
namespace Amadeus.LATAM.MBO.AutomatedDocuments.ExternalBranches
{
    
    public partial class frmSettingExtBranch : Form
    {
        private Utilities outil=new Utilities();
        public frmSettingExtBranch()
        {
            InitializeComponent();
            LoadInternalBranches();
        }

        private void LoadInternalBranches()
        {
            DataSet branches = outil.getSucursales();
            comboBranches.DataSource = branches.Tables[0];
            comboBranches.DisplayMember = "name";
            comboBranches.ValueMember = "id";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            String code = textCode.Text.Trim();
            String descrip = textDescription.Text.Trim();
            if (validarCampos())
            {
                outil.SaveExternalBranch(code, descrip, int.Parse(comboBranches.SelectedValue.ToString()));
                MessageBox.Show("Se agrego corrextamente la sucursal.");
                this.Close();
            }
           

        }

        private bool validarCampos()
        {
            ErrorProvider error = new ErrorProvider();
            bool resp = true;
            if (textCode.Text.Trim().Equals(""))
            {
                error.SetError(textCode, "Campo obligatorio");
                resp = false;
            }
            if (comboBranches.SelectedIndex.Equals(""))
            {
                error.SetError(comboBranches, "Debe escoger una sucursal");
                resp = false;
            }
            if (outil.isAssigned(textCode.Text.Trim()) && !textCode.Text.Trim().Equals(""))
            {
                MessageBox.Show("Este codigo ya existe para una sucursal, por favor agregar uno nuevo");
                resp = false;
            }
            return resp;
        }

        
    }
}
