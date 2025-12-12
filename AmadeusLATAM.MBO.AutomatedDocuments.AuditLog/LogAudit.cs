using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace AmadeusLATAM.MBO.AutomatedDocuments.AuditLog
{
    public class LogAudit
    {
        public void WriteLog(string message)
        {
            try
            {
                var sb = new StringBuilder();
                var archivoLog = "AutomatedDocuments.log";

                archivoLog = @"c:\windows\temp\" + archivoLog;

                message = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " = " + message;

                if (File.Exists(archivoLog))
                {
                    sb.Append(File.ReadAllText(archivoLog));

                    //Reiniciar cuando el archivo alcance el tamaño de 1 MB
                    if (sb.Length > 1000000)
                        sb = new StringBuilder();
                }

                sb.AppendLine(message);

                File.WriteAllText(archivoLog, sb.ToString());
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }
        }

        public void WriteErrorAppLog(string message)
        {
            try
            {
                var sb = new StringBuilder();
                var archivoLog = "AutomatedDocuments_ErrorLog.log";

                archivoLog = @"c:\windows\temp\" + archivoLog;

                message = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " = " + message;

                if (File.Exists(archivoLog))
                {
                    sb.Append(File.ReadAllText(archivoLog));

                    //Reiniciar cuando el archivo alcance el tamaño de 1 MB
                    if (sb.Length > 1000000)
                        sb = new StringBuilder();
                }

                sb.AppendLine(message);

                File.WriteAllText(archivoLog, sb.ToString());
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }
        }
    }
}
