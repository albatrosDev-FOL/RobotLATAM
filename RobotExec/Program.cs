using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RobotExecLogic;
using System.Data;

namespace RobotExec
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
       
            RobotUpdaterScreen screen = new RobotUpdaterScreen();
            screen.ShowDialog();
        }

        
    }
}
