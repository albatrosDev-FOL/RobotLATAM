using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RobotExecDAL;
using System.Reflection;
using System.Diagnostics;
using System.Windows.Forms;
using System.IO;
using Ionic.Zip;
using Microsoft.VisualBasic.FileIO;
using System.Xml.Linq;
using System.Xml;
using System.Configuration;

namespace RobotExecLogic
{
    public class RobotUpdaterLogic
    {
        private string VersionToUpdate = "";

        public string VersionToUpdate1
        {
            get
            {
                return VersionToUpdate;
            }

            set
            {
                VersionToUpdate = value;
            }
        }

        public DataSet GetBinaries(string VersionToUpdate)
        {
            DataSet result = new DataSet();
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Aut");
            dictionary.Add("@name", VersionToUpdate);
            
            dictionary.Add("@IUSuiteElementID", 3); 
            result = objDatabase.ConsultarSP("IU_LoadObjectsLastVersion", dictionary);
            return result;
        }

        public void MoveDirectory(string pathOrigin, string pathTarget)
        {
           
            FileSystem.MoveDirectory(pathOrigin, pathTarget, true);
           
        }

        public void UpdateAppConfig(string OldFileAppconfig, string NewFileApppconfig, string descendantElement)
        {
            XDocument WebConfig = XDocument.Load(OldFileAppconfig);
            WebConfig = XDocument.Parse(WebConfig.ToString());
            XDocument xd = XDocument.Parse(WebConfig.ToString());
            XElement xelement = XElement.Load(OldFileAppconfig);
            IEnumerable<XElement> appConfig = xelement.Elements();

            AppSettings objApp;

            List<AppSettings> objListApp = new List<AppSettings>();

            foreach (XElement appset in xd.Descendants("configuration").Descendants(descendantElement).Elements())
            {
                objApp = new AppSettings();
                objApp.Mstrname = appset.FirstAttribute.Value.ToString();
                objApp.Mstrvalue = appset.LastAttribute.Value;
                objListApp.Add(objApp);
            }




            XDocument WebConfig1 = XDocument.Load(NewFileApppconfig);
            WebConfig1 = XDocument.Parse(WebConfig1.ToString());
            XDocument xd1 = XDocument.Parse(WebConfig1.ToString());
            XElement xelement1 = XElement.Load(NewFileApppconfig);
            IEnumerable<XElement> appConfig1 = xelement1.Elements();
            
            foreach (AppSettings objAppS in objListApp)
            {
                string appName = objAppS.Mstrname;
                string appvalue = objAppS.Mstrvalue;

                foreach (XElement appset in xd1.Descendants("configuration").Descendants(descendantElement).Elements())
                {
                    
                    if (appset.FirstAttribute.Value.ToString().ToUpper() == appName.ToUpper() )
                    {
                        appset.LastAttribute.Value = appvalue;
                        
                    }
                }
            }

            /*Se agrega nuevo valor de version anterior*/
            if (OldFileAppconfig.Contains(@"\Robot.exe") && descendantElement.Equals("appSettings"))
            {
                XAttribute key = new XAttribute("key", "OldVersionRobot");
                XAttribute value = new XAttribute("value", getVersionNow());
                addNodeAppsettings(key, value, xd1);


                key = new XAttribute("key", "PathREG");
                 value = new XAttribute("value",System.Windows.Forms.Application.StartupPath );
                addNodeAppsettings(key, value, xd1);

            }

            System.Xml.XmlDocument xdoc = new System.Xml.XmlDocument();
            xdoc = this.ToXmlDocument(xd1);
            xdoc.Save(NewFileApppconfig);
        }

        public void UpdateTableFiles(int state)
        {
            DataSet result = new DataSet();
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Aut");
            dictionary.Add("@app", 2);
            dictionary.Add("@state", state);
            objDatabase.EjecutarSP("IU_UpdateFiles", dictionary);

        }

        private void addNodeAppsettings(XAttribute key, XAttribute value, XDocument xd1)
        {

            XElement elementValue = new XElement("add", key, value);
            xd1.Descendants("configuration").Descendants("appSettings").FirstOrDefault().Add(elementValue);
        }


        private System.Xml.XmlDocument ToXmlDocument(XDocument xDocument)
        {
            System.Xml.XmlDocument xmlDocument = new System.Xml.XmlDocument();

            XmlReader xmlReader = xDocument.CreateReader();
            xmlDocument.Load(xmlReader);

            return xmlDocument;
        }

        public string GetParentPath(string path)
        {
            return FileSystem.GetParentPath(path);
        }

        public void CleanFileDirectory(string path)
        {
            CleanDirectory(path);
            CleanOneFile(path + ".zip");
        }

        private void CleanOneFile(string file)
        {
            if (FileSystem.FileExists(file))
                FileSystem.DeleteFile(file);
        }

        public void GenerateBackUp(string sourcePath, string targetPath)
        {
            CopyDirectory(sourcePath, targetPath);
            CompressPackage(targetPath);
            CleanDirectory(targetPath);
        }

        public void CleanDirectory(string path)
        {
            if (FileSystem.DirectoryExists(path))
            System.IO.Directory.Delete(path, true);
        }

        private void CompressPackage(string targetPath)
        {
            using (ZipFile zip = new ZipFile())
            {
                zip.AddDirectory(targetPath);
                zip.Save(targetPath + ".zip");
            }
        }

        private void CopyDirectory(string sourcePath, string targetPath)
        {
            FileSystem.CreateDirectory(targetPath);
            FileSystem.CopyDirectory(sourcePath, targetPath, true);
        }

        public bool Decompress(string fileName, string TargetDirectory)
        {
            bool successful = false;
            try
            {
                ZipFile zip = new ZipFile();

                using (Ionic.Zip.ZipFile zip1 = Ionic.Zip.ZipFile.Read(fileName))
                {
                    zip1.ExtractAll(TargetDirectory, Ionic.Zip.ExtractExistingFileAction.OverwriteSilently);

                }
                successful = true;
            }

            catch (Exception ex)
            {

                throw new Exception("Error descomprimiendo archivo de BD: (" + ex.Message + "). Por favor comuníquese con el equipo de soporte.");


            }
            return successful;
        }

        public bool DeserializeBinaries(DataSet binary, string pathToDeserialize)
        {
            bool isdeserialize = false;
            DataSet ds = new DataSet();
            string path = "";
            ds = binary;
            byte[] res;
            try
            {
                if (ds.Tables[0] != null && ds.Tables[0].Rows.Count > 0)
                {
                    res = (byte[])ds.Tables[0].Rows[0]["ObjectBinary"];
                    path = pathToDeserialize + ".zip";
                    using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                        fs.Write(res, 0, res.Length);
                    isdeserialize = true;
                }
            }
            catch (Exception ex)
            {

                throw new Exception("Error Deserializando achivos en BD: " + ex.Message);

            }
            return isdeserialize;
        }

        public string getVersionToUpdate()
        {
            DataSet result = new DataSet();
           
            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Aut");
            result = objDatabase.ConsultarSinParametrosSP("IU_LoadVersionNow");
            if (result.Tables[0].Rows.Count > 0)
                VersionToUpdate1 = result.Tables[0].Rows[0]["name"].ToString();
            return VersionToUpdate1;
        }

        public string getVersionNow()
        {
            string versionNow = "";
            Assembly assembly = Assembly.LoadFile(Application.StartupPath + @"\Robot.exe");
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
            versionNow = fvi.ProductName;
            return versionNow;
        }

        public string getNameVersionToUpdate()
        {
            DataSet result = new DataSet();
            string versionName = "";
            SqlServerHelper objDatabase = new SqlServerHelper("Conex_Aut");
            
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("@app", 2);
          
             result = objDatabase.ConsultarSP("IU_LoadVersionName",dictionary);
            
            if (result.Tables[0].Rows.Count > 0)
                versionName = result.Tables[0].Rows[0]["NameVersion"].ToString();
            return versionName;
        }

        public string GetValueAppSetting(string key)
        {
            string value = "";
            if (ConfigurationManager.AppSettings[key] != null)
                value = ConfigurationManager.AppSettings[key].ToString();
            return value;
        }

        

        public string GetParentDirectory(string path)
        {
            return FileSystem.GetParentPath(path);
        }
    }
}
