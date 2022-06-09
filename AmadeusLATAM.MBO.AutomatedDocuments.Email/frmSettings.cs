using System;
using System.Configuration;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities;
namespace AmadeusLATAM.MBO.AutomatedDocuments.Email
{
    public partial class frmSettings : Form
    {
        public frmSettings()
        {
            InitializeComponent();
             EmAccount.Text= ConfigurationManager.AppSettings["emailAccount"].ToString();
            PwdAccount.Text= Utilities.Utilities.Desencriptar(ConfigurationManager.AppSettings["pwdAccount"].ToString());
            PortSmtp.Text = ConfigurationManager.AppSettings["smtpPort"].ToString();
            AddrSmtp.Text = ConfigurationManager.AppSettings["smtpAddress"].ToString();
            CC1.Text = ConfigurationManager.AppSettings["emSeg1"].ToString();
            CC2.Text = ConfigurationManager.AppSettings["emSeg2"].ToString();
            BCC1.Text = ConfigurationManager.AppSettings["emSeg3"].ToString();
            BCC2.Text = ConfigurationManager.AppSettings["emSeg4"].ToString();
           
           
        }
        private bool ComprobarFormatoEmail(string sEmailAComprobar)
        {
            String sFormato;
            sFormato = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
            if (Regex.IsMatch(sEmailAComprobar, sFormato))
            {
                if (Regex.Replace(sEmailAComprobar, sFormato, String.Empty).Length == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            
            Utilities.Utilities util = new Utilities.Utilities();
            try
            {
                if (validarCampos() && camposObligatorios())
                {
                
                    
                util.UpdateKey("emailAccount",EmAccount.Text);
                util.UpdateKey("pwdAccount", Utilities.Utilities.Encriptar(PwdAccount.Text));
                util.UpdateKey("smtpPort", PortSmtp.Text);
                util.UpdateKey("smtpAddress", AddrSmtp.Text);
                util.UpdateKey("emSeg1", CC1.Text);
                util.UpdateKey("emSeg2", CC2.Text);
                util.UpdateKey("emSeg3", BCC1.Text);
                util.UpdateKey("emSeg4", BCC2.Text);

                MessageBox.Show("Se configuraron los parametros de Correo Satisfactoriamente.");
                this.Close();
                   
                }
            }
            
           
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en la Configuracion de parametros.  ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private bool camposObligatorios()
        {
            ErrorProvider error = new ErrorProvider();
            bool resp = true;
            
            if (string.IsNullOrEmpty(EmAccount.Text))
            {
                error.SetError(EmAccount, "Campo requerido");
                resp = false;
            }
            if (string.IsNullOrEmpty(PwdAccount.Text))
            {
                error.SetError(PwdAccount, "Campo requerido");
                resp = false;
            }
            if (string.IsNullOrEmpty(PortSmtp.Text))
            {
                error.SetError(PortSmtp, "Campo requerido");
                resp = false;
            }
            if (string.IsNullOrEmpty(AddrSmtp.Text))
            {
                error.SetError(AddrSmtp, "Campo requerido");
                resp = false;
            }
            if (!resp)
            {
                MessageBox.Show("Favor llenar los campos requeridos.");

            }
            return resp;
        }

        private bool validarCampos()
        {
            bool resp = true;
            ErrorProvider error = new ErrorProvider();

            string mensaje = "No es correcto el formato de correo para: \n";
            if (!ComprobarFormatoEmail(EmAccount.Text))
            {
                mensaje = mensaje + "Cuenta envío\n";
                error.SetError(EmAccount, "email incorrecto");
                resp = false;

            }
            if (!ComprobarFormatoEmail(CC1.Text) && !string.IsNullOrEmpty(CC1.Text))
            {
                mensaje=mensaje+ "Cuenta Copia 1\n";
                error.SetError(CC1, "email incorrecto");
                resp = false;

            }
          if (!ComprobarFormatoEmail(CC2.Text) && !string.IsNullOrEmpty(CC2.Text))
            {
                mensaje = mensaje + "Cuenta Copia 2\n";
                error.SetError(CC2, "email incorrecto");
                resp = false;
            }
           if (!ComprobarFormatoEmail(BCC1.Text) && !string.IsNullOrEmpty(BCC1.Text))
            {
                mensaje = mensaje + " Cuenta Copia oculta 1\n";
                error.SetError(BCC1, "email incorrecto");
                resp = false;
            }
         if (!ComprobarFormatoEmail(BCC2.Text) && !string.IsNullOrEmpty(BCC2.Text))
            {
                mensaje = mensaje + " Cuenta Copia oculta 2\n";
                error.SetError(BCC2, "email incorrecto");
                resp = false;
            }
           if(!resp)
            {
                MessageBox.Show(mensaje);
               
            }
          
            
            return resp;
        }

      
        private void PortSmtp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (Char.IsControl(e.KeyChar))
            {
                e.Handled = false;
            }
            else if (Char.IsSeparator(e.KeyChar))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
