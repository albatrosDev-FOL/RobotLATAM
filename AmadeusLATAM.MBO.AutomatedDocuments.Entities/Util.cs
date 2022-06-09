using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Data;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public static class Util
    {
        static SqlConnection con;
        static SqlCommand cmd;

        public static bool CustomerExists(string numDoc, string tipoDoc)
        {
            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("CustomerExists", con)) {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@NumDoc",numDoc);
                        cmd.Parameters.AddWithValue("@DocType",tipoDoc);
                        con.Open();
                        return Convert.ToBoolean(cmd.ExecuteScalar());
                    }
                }                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool IdentficationTypeCustomerExists(int tipoDoc)
        {
            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("FE_VerifyIdentificationDocument", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DocumentType", tipoDoc);
                        con.Open();
                        return Convert.ToBoolean(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public  static int SaveRemark(int idremark, int fileid, string remarkvalue)
        {
            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("SP_InsertFileRemark", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@RemarkId", idremark);
                        cmd.Parameters.AddWithValue("@FileId", fileid);
                        cmd.Parameters.AddWithValue("@RawValue", remarkvalue);
                        con.Open();
                       cmd.ExecuteNonQuery();
                        return 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string GetZipFromMun(string stateAddress)
        {
            String ZipCodeMun = "";
            BasicTables.clsBasicTable BasicT = new BasicTables.clsBasicTable();
            BasicT.UdlFileName = "BackOffice.udl";
            DataSet dsdatos = new DataSet();
            dsdatos = BasicT.GetDaneCode(stateAddress);

            if (dsdatos != null)
                if (dsdatos.Tables.Count > 0)
                    if (dsdatos.Tables[0].Rows.Count > 0)
                        ZipCodeMun = dsdatos.Tables[0].Rows[0]["ZipCode"].ToString();
            return ZipCodeMun;
        }





        public static DataSet LoadRemarks()
        {
            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("SP_loadRemarks", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@inactive", 1);
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        return ds;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataSet GetResponsabilities(int tipo)
        {
            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("AD_LoadRespAndObligations", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Type", tipo);
                        con.Open();
                        DataSet ds = new DataSet();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        return ds;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DataSet GenerateDs(string docnumber,string doctype)
        {
            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("FE_LoadXMLCreateCustomerOnline", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@docnumber", docnumber);
                        cmd.Parameters.AddWithValue("@docTypeS", doctype);
                        con.Open();
                        DataSet ds = new DataSet();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        return ds;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static bool ValidateContactAgency(string branchId)
        {
            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("FE_ValidateContactInfo", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@idtravel", branchId);
                        cmd.Parameters.Add("@response",SqlDbType.Bit);
                        cmd.Parameters["@response"].Direction = ParameterDirection.Output;
                        con.Open();
                        cmd.ExecuteNonQuery();
                        return Convert.ToBoolean(cmd.Parameters["@response"].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool ValidateContingenciaAgency(string branchId)
        {
            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("FE_ValidateContingenciaInfo", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@idtravel", branchId);
                        cmd.Parameters.Add("@response", SqlDbType.Bit);
                        cmd.Parameters["@response"].Direction = ParameterDirection.Output;
                        con.Open();
                        cmd.ExecuteNonQuery();
                        return Convert.ToBoolean(cmd.Parameters["@response"].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static bool ValidatePhase2()
        {
            try
            {
                using (con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbDocAut"].ConnectionString))
                {
                    using (cmd = new SqlCommand("FE_LoadPhaseByCompany", con))
                    {
                        DataSet dsPhase = new DataSet();
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        SqlDataAdapter sqlAdapter = new SqlDataAdapter(cmd);
                        con.Open();
                        sqlAdapter.Fill(dsPhase);

                        if (Convert.ToInt32(dsPhase.Tables[0].Rows[0]["Fase"]).Equals(2))
                            return true;
                        else
                            return false;

                        //return Convert.ToBoolean(Convert.ToInt32(dsPhase.Tables[0].Rows[0]["Fase"]));
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int CalcularDigitoVerificacion(string Nit)
        {
            string Temp;
            int Contador;
            int Residuo;
            int Acumulador;
            int[] Vector = new int[15];

            Vector[0] = 3;
            Vector[1] = 7;
            Vector[2] = 13;
            Vector[3] = 17;
            Vector[4] = 19;
            Vector[5] = 23;
            Vector[6] = 29;
            Vector[7] = 37;
            Vector[8] = 41;
            Vector[9] = 43;
            Vector[10] = 47;
            Vector[11] = 53;
            Vector[12] = 59;
            Vector[13] = 67;
            Vector[14] = 71;

            Acumulador = 0;

            Residuo = 0;

            for (Contador = 0; Contador < Nit.Length; Contador++)
            {
                Temp = Nit[(Nit.Length - 1) - Contador].ToString();
                Acumulador = Acumulador + (Convert.ToInt32(Temp) * Vector[Contador]);
            }

            Residuo = Acumulador % 11;

            if (Residuo > 1)
                return (11 - Residuo);

            return Residuo;
        }
        public const string MatchEmailPattern =
          @"^(([\w-]+\.)+[\w-]+|([a-zA-Z]{1}|[\w-]{2,}))@"
   + @"((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?
				[0-9]{1,2}|25[0-5]|2[0-4][0-9])\."
   + @"([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?
				[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|"
   + @"([a-zA-Z0-9]+[\w-]+\.)+[a-zA-Z]{1}[a-zA-Z0-9-]{1,23})$";

        /// <summary>
        /// Checks whether the given Email-Parameter is a valid E-Mail address.
        /// </summary>
        /// <param name="email">Parameter-string that contains an E-Mail address.</param>
        /// <returns>True, when Parameter-string is not null and 
        /// contains a valid E-Mail address;
        /// otherwise false.</returns>
        public static bool IsEmail(string email)
        {
            if (email != null) return Regex.IsMatch(email, MatchEmailPattern);
            else return false;
        }
    }
}
