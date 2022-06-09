using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities;
using Amadeus.LATAM.MBO.AutomatedDocuments.ExternalBranches;

namespace AmadeusLATAM.MBO.AutomatedDocuments.ExternalBranches
{
    public partial class FrmSettingExtBranch : Form
    {
        private Utilities.Utilities  outil=new Utilities.Utilities();
        public FrmSettingExtBranch()
        {
            InitializeComponent();
            GetBranches();
        }

        private void GetBranches()
        {
            
            DataSet listbranch = outil.getSucursales();
            
            foreach (DataRow res in listbranch.Tables[0].Rows)
            {
                TreeNode inter_branches = new TreeNode();
                inter_branches.Text = res["name"].ToString();
                inter_branches.Tag = res["id"];
                inter_branches.Checked = false;
                treeIntBranch.Nodes.Add(inter_branches);
                loadSubMod(inter_branches, inter_branches.Tag.ToString());
            } 
        }

        private void loadSubMod(TreeNode inter_branches,String branchid)
        {
            DataSet listbranch = outil.getSucursalesExt(branchid);

            foreach (DataRow res in listbranch.Tables[0].Rows)
            {
                TreeNode ext_branches = new TreeNode();
                ext_branches.Text = "Sucursal: "+ res["description"].ToString()+" Code: " + res["code"].ToString();
                ext_branches.Tag = res["code"];
                ext_branches.Checked = false;
                inter_branches.Nodes.Add(ext_branches);
                
            }

        }

        private void btnAgregarSucursalExt_Click(object sender, EventArgs e)
        {
            frmSettingExtBranch extBranch = new frmSettingExtBranch();
            extBranch.ShowDialog();
            treeIntBranch.Nodes.Clear();
            GetBranches();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            TreeNodeCollection nodos = treeIntBranch.Nodes;
             
            foreach (TreeNode nodo in nodos)
            {
                verificar(nodo);
            }
        }

        private void verificar(TreeNode nodo)
        {
            
        }
    }
}
