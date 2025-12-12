using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Configuration;

namespace Utilitarios
{
    public class Config
    {
        public string urlNetacticaSesion
        {
            get { return ConfigurationManager.AppSettings["urlSessionNetactica"].ToString(); }
        }
        public string urlItineraryNetactica
        {
            get { return ConfigurationManager.AppSettings["urlItineraryNetactica"].ToString(); }
        }
        public string urlFacturaE
        {
            get { return ConfigurationManager.AppSettings["urlFacturaE"].ToString(); }
        }
        public string urlItineraryExporterNetactica
        {
            get { return ConfigurationManager.AppSettings["urlItineraryExporterNetactica"].ToString(); }
        }
        public string urlNetacticaUser
        {
            get { return ConfigurationManager.AppSettings["urlSessionUser"].ToString(); }
        }
        public string urlNetacticaPwd
        {
            get { return ConfigurationManager.AppSettings["urlSessionPwd"].ToString(); }
        }
        public string urlNetacticaService
        {
            get { return ConfigurationManager.AppSettings["urlSessionService"].ToString(); }
        }
        public string sucursal
        {
            get { return ConfigurationManager.AppSettings["Sucursal"].ToString(); }
        }

    }
}