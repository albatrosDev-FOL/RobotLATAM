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
using System.Configuration;

namespace AmadeusLATAM.MBO.AutomatedDocuments.PDF
{
    public partial class frmConfigPdf : Form
    {


        private Utilities.Utilities utilidades = new Utilities.Utilities();


        public frmConfigPdf()
        {
            InitializeComponent();
            try
            {
                traerCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ocurrio un error con los parametros de app.config.  ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void traerCampos()
        {
            llenarFeeMakup();
            llenarHotNal_Int();
            llenarExtras();
            llenarDescuentos();
            llenarCamposSeleccionados();
            traerSucursales();

        }

        private void traerSucursales()
        {


            DataSet datos = utilidades.getSucursales();

            foreach (DataRow suc in datos.Tables[0].Rows)
            {
                ListViewItem item = new ListViewItem(Convert.ToString(suc["name"]));
                item.SubItems.Add(Convert.ToString(suc["id"]));
                asignarCorrespondienteListview(item);

            }
        }

        private void asignarCorrespondienteListview(ListViewItem item)
        {
            if (contenidoSeleccionados(item.SubItems[1].Text))
            {
                listSucursalSelec.Items.Add(item);
            }
            else
            {
                listSucursales.Items.Add(item);
            }
        }

        private bool contenidoSeleccionados(string idsucursal)
        {
            bool res = false;
            String[] idSucursal = ConfigurationManager.AppSettings["sucursales"].ToString().Split(',');
            if (!utilidades.IsEmptyKey("sucursales"))
            {
                foreach (String idsuc in idSucursal)
                {
                    res = idsuc.Equals(idsucursal);
                    if (res == true)
                    {
                        break;
                    }
                }
            }
            return res;

        }

        private void llenarExtras()
        {
            comboExtras.DataSource = utilidades.getExtras().Tables[0];
            comboExtras.ValueMember = "id";
            comboExtras.DisplayMember = "description";

        }
        private void llenarDescuentos()
        {
            comboDescuentos.DataSource = utilidades.getDescuentos().Tables[0];
            comboDescuentos.ValueMember = "id";
            comboDescuentos.DisplayMember = "description";

        }

        private void llenarCamposSeleccionados()
        {
            if (!utilidades.IsEmptyKey("fee"))
            {
                comboFee.SelectedValue = int.Parse(ConfigurationManager.AppSettings["fee"].ToString());
            }
            if (!utilidades.IsEmptyKey("feeEx"))
            {
                ComboFeeEx.SelectedValue = int.Parse(ConfigurationManager.AppSettings["feeEx"].ToString());
            }
            if (!utilidades.IsEmptyKey("markup"))
            {
                comboMarkup.SelectedValue = int.Parse(ConfigurationManager.AppSettings["markup"].ToString());
            }
            if (!utilidades.IsEmptyKey("hotnal"))
            {
                comboHotNal.SelectedValue = int.Parse(ConfigurationManager.AppSettings["hotnal"].ToString());
            }
            if (!utilidades.IsEmptyKey("hotint"))
            {
                comboHotInt.SelectedValue = int.Parse(ConfigurationManager.AppSettings["hotint"].ToString());
            }
            if (!utilidades.IsEmptyKey("extras"))
            {
                comboExtras.SelectedValue = int.Parse(ConfigurationManager.AppSettings["extras"].ToString());
            }
            if (!utilidades.IsEmptyKey("descuentos"))
            {
                comboDescuentos.SelectedValue = int.Parse(ConfigurationManager.AppSettings["descuentos"].ToString());
            }

        }

        private void llenarHotNal_Int()
        {

            comboHotNal.DataSource = utilidades.GetHotels().Tables[0];
            comboHotNal.ValueMember = "id";
            comboHotNal.DisplayMember = "description";


            comboHotInt.DataSource = utilidades.GetHotels().Tables[0];
            comboHotInt.ValueMember = "id";
            comboHotInt.DisplayMember = "description";

        }

        private void llenarFeeMakup()
        {

            comboFee.DataSource = utilidades.GetFee().Tables[0];
            comboFee.ValueMember = "id";
            comboFee.DisplayMember = "description";


            comboMarkup.DataSource = utilidades.GetFee().Tables[0];
            comboMarkup.ValueMember = "id";
            comboMarkup.DisplayMember = "description";


            ComboFeeEx.DataSource = utilidades.GetFee().Tables[0];
            ComboFeeEx.ValueMember = "id";
            ComboFeeEx.DisplayMember = "description";

        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            try
            {


                if (ValidaCampos())
                {
                    utilidades.UpdateKey("fee", comboFee.SelectedValue.ToString());
                    utilidades.UpdateKey("feeEx", ComboFeeEx.SelectedValue.ToString());
                    utilidades.UpdateKey("markup", comboMarkup.SelectedValue.ToString());
                    utilidades.UpdateKey("hotnal", comboHotNal.SelectedValue.ToString());
                    utilidades.UpdateKey("hotint", comboHotInt.SelectedValue.ToString());
                    utilidades.UpdateKey("extras", comboExtras.SelectedValue.ToString());
                    utilidades.UpdateKey("descuentos", comboDescuentos.SelectedValue.ToString());
                    utilidades.UpdateKey("sucursales", armarIdSeleccionados());

                    MessageBox.Show("Se configuraron correctamente los parametros de productos y ruta para generar el pdf.", "Configuracion Correcta", MessageBoxButtons.OK, MessageBoxIcon.None);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en la configuracion de parametros.  ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private string armarIdSeleccionados()
        {
            String seleccionados = "";
            if (listSucursalSelec.Items.Count > 0)
            {
                foreach (ListViewItem item in listSucursalSelec.Items)
                {
                    seleccionados += item.SubItems[1].Text + ",";
                }
                seleccionados = seleccionados.Substring(0, seleccionados.Length - 1);
            }
            return seleccionados;
        }

        private bool ValidaCampos()
        {
            bool resp = true;
            ErrorProvider err = new ErrorProvider();

            if (comboFee.SelectedIndex == -1)
            {
                err.SetError(comboFee, "Fee es obligatorio");
                resp = false;
            }
            if (ComboFeeEx.SelectedIndex == -1)
            {
                err.SetError(comboFee, "Fee Extras es obligatorio");
                resp = false;
            }
            if (comboMarkup.SelectedIndex == -1)
            {
                err.SetError(comboMarkup, "Markup es obligatorio");
                resp = false;
            }
            if (comboHotNal.SelectedIndex == -1)
            {
                err.SetError(comboHotNal, "Hotel nacional es obligatorio");
                resp = false;
            }
            if (comboHotInt.SelectedIndex == -1)
            {
                err.SetError(comboHotInt, "Hotel internacional es obligatorio");
                resp = false;
            }
            if (comboExtras.SelectedIndex == -1)
            {
                err.SetError(comboExtras, "Extras es Obligatorio");
                resp = false;
            }

            if (comboDescuentos.SelectedIndex == -1)
            {
                err.SetError(comboDescuentos, "Descuentos es Obligatorio");
                resp = false;
            }


            if (!resp)
            {
                MessageBox.Show("Por favor llenar los campos obligatorios.", "Campos Obligatorios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return resp;

        }



        private void Cerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listSucursales.SelectedItems)
            {
                listSucursales.Items.Remove(item);
                listSucursalSelec.Items.Add(item);
            }
        }

        private void BtnDevolver_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listSucursalSelec.SelectedItems)
            {

                listSucursalSelec.Items.Remove(item);
                listSucursales.Items.Add(item);
            }
        }

        private void btnAgregarTodos_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listSucursales.Items)
            {
                listSucursales.Items.Remove(item);
                listSucursalSelec.Items.Add(item);
            }
        }

        private void btnDevolverTodos_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listSucursalSelec.Items)
            {

                listSucursalSelec.Items.Remove(item);
                listSucursales.Items.Add(item);
            }
        }

        private void frmConfigPdf_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
