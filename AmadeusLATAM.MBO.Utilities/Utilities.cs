using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using System.Xml;

using System.Data;
using System.Xml.Linq;
using System.Reflection;
using System.Configuration;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace AmadeusLATAM.MBO.UtilitiesA
{
    public class Utilities
    {


        public DataSet getInvoiceParameters(int invoiceID)
        {
            RecordManagement RM_DAL = new RecordManagement();
            return RM_DAL.GetParameters(invoiceID);
        }
        public DataSet GetReportFormats(int travelagencybranchId)
        {
            RecordManagement RM_DAL = new RecordManagement();
            return RM_DAL.getReports(travelagencybranchId);
        }

        public DataSet getFacturar(String invoiceIni, String invoiceFin, String travelAgencyBranchId, string sP)
        {
            RecordManagement RM_DAL = new RecordManagement();
            return RM_DAL.GetSPFacturar(invoiceIni, invoiceFin, travelAgencyBranchId, sP);
        }
        public DataSet getInvoice(int minvoiceID)
        {
            RecordManagement RM_DAL = new RecordManagement();
            return RM_DAL.getInvoice(minvoiceID);
        }
      }
   }
