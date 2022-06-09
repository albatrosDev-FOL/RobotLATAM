using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RobotExecLogic
{
    public partial class RobotUpdaterScreen : Form
    {
        private string nameVersion = "";
        public RobotUpdaterScreen()
        {
            InitializeComponent();
        }

        private void RobotUpdaterScreen_Load(object sender, EventArgs e)
        {
            pictureBox1.ImageLocation = Application.StartupPath + @"\Images\Cargando.gif";
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            if (!asyncWork.IsBusy)
                asyncWork.RunWorkerAsync();
            
        }

        private void RunUpdate()
        {
            string pathToDeserialize = Application.StartupPath + @"\PaqueteRobot";
            string TargetPath = "";
            string pathOldVersion = "";

            RobotUpdaterLogic logic = new RobotUpdaterLogic();
            TargetPath = logic.GetParentPath(Application.StartupPath) + @"\Versiones Anteriores\" + logic.getVersionNow();
            pathOldVersion = Application.StartupPath;
            logic.GenerateBackUp(pathOldVersion, TargetPath);
            DataSet binary = new DataSet();
            binary = logic.GetBinaries(logic.getVersionToUpdate());
            
            if (logic.DeserializeBinaries(binary, pathToDeserialize))
            {
                nameVersion= logic.getNameVersionToUpdate();
                
                logic.Decompress(pathToDeserialize + ".zip", pathToDeserialize);
                logic.MoveDirectory(pathToDeserialize, logic.GetParentPath(Application.StartupPath));
                logic.CleanFileDirectory(pathToDeserialize);
               
                logic.UpdateAppConfig(Application.StartupPath + @"\Robot.exe.config", logic.GetParentPath(Application.StartupPath) + @"\" + nameVersion + @"\Robot.exe.config", "appSettings");
                logic.UpdateAppConfig(Application.StartupPath + @"\Robot.exe.config", logic.GetParentPath(Application.StartupPath) + @"\" + nameVersion + @"\Robot.exe.config", "connectionStrings");
                logic.UpdateAppConfig(Application.StartupPath + @"\RobotExec.exe.config", logic.GetParentPath(Application.StartupPath) + @"\" + nameVersion + @"\RobotExec.exe.config", "connectionStrings");
                logic.UpdateAppConfig(Application.StartupPath + @"\RobotExec.exe.config", logic.GetParentPath(Application.StartupPath) + @"\" + nameVersion + @"\RobotExec.exe.config", "appSettings");
                logic.UpdateTableFiles(1);
            }

        }

        private  void runNewRobot(string filename)
        {
            System.Diagnostics.Process proc = new System.Diagnostics.Process();
            proc.EnableRaisingEvents = false;
            proc.StartInfo.FileName = filename;
            proc.Start();
            this.Close();
        }

        private void asyncWork_DoWork(object sender, DoWorkEventArgs e)
        {
            RunUpdate();

        }

        private void asyncWork_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {

        }

        private void asyncWork_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {

                this.Close();
            }
            else if (e.Error != null)
            {
                RobotUpdaterLogic logic = new RobotUpdaterLogic();
                logic.UpdateTableFiles(0);
                MessageBox.Show("Error: " + (e.Error as Exception).Message, "Integra Updater", MessageBoxButtons.OKCancel);
                this.Close();
            }
            else
            {
                RobotUpdaterLogic logic = new RobotUpdaterLogic();
               
                runNewRobot(logic.GetParentPath(Application.StartupPath) + @"\" + nameVersion + @"\Robot.exe");

            

            }
        }
    }
}
