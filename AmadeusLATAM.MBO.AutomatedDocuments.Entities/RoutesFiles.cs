using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class RoutesFiles
    {
        private string _connString;
        public string connString
        {
            get { return _connString; }
            set { _connString = value; }
        }

        private string _SQLserver;
        public string SQLserver
        {
            get { return _SQLserver; }
            set { _SQLserver = value; }
        }

        private string _SQLuser;
        public string SQLuser
        {
            get { return _SQLuser; }
            set { _SQLuser = value; }
        }

        private string _SQLPassword;
        public string SQLPassword
        {
            get { return _SQLPassword; }
            set { _SQLPassword = value; }
        }

        private List<string> _PathAir;

        public List<string> PathAir
        {
            get { return _PathAir; }
            set { _PathAir = value; }
        }               

        private List<string> _PathOkProcess;
        public List<string> PathOkProcess
        {
            get { return _PathOkProcess; }
            set { _PathOkProcess = value; }
        }

        private  List<string> _PathFailProcess;
        public  List<string> PathFailProcess
        {
            get { return _PathFailProcess; }
            set { _PathFailProcess = value; }
        }

        private int _BranchId;
        public int BranchId
        {
            get { return _BranchId; }
            set { _BranchId = value; }
        }


        private int _VrsAlk;
        public int VrsAlk
        {
            get { return _VrsAlk; }
            set { _VrsAlk = value; }
        }


        private bool _ShowNotifications;

        public bool ShowNotifications
        {
            get { return _ShowNotifications; }
            set { _ShowNotifications = value; }
        }

        private bool _IsSabreProc;

        public bool IsSabreProc
        {
            get { return _IsSabreProc; }
            set { _IsSabreProc = value; }
        }

        private string _Country;

        public string Country
        {
            get { return _Country; }
            set { _Country = value; }
        }
    }
}
