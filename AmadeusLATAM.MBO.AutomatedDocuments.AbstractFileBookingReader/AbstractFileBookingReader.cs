using System;
using System.Data;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Globalization;
using System.Xml.Serialization;
using AmadeusLATAM.MBO.AutomatedDocuments.Sabre.TextReader;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Sabre.FileBookingReader
{
    #region SpecialConstructors
    /// <summary>
    /// Implements Constructor for clsAmount
    /// </summary>
    public partial class clsAmount : IXmlSerializable
    {
        /// <summary>
        /// Constructor with parameters
        /// </summary>
        /// <param name="pCurrency">Currency</param>
        /// <param name="pAmount">Amount</param>
        public clsAmount(string pCurrency, Decimal pAmount)
        {
            this.currencyField = pCurrency;
            this.amountField = pAmount;
        }

        /// <summary>
        /// Constructor without parameters
        /// </summary>
        public clsAmount()
        {
            this.currencyField = string.Empty;
            this.amountField = 0;
        }

        #region Miembros de IXmlSerializable

        public System.Xml.Schema.XmlSchema GetSchema()
        {
            throw new NotImplementedException();
        }

        public void ReadXml(System.Xml.XmlReader reader)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Custom XML Serializer for 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteXml(System.Xml.XmlWriter writer)
        {
            writer.WriteString(string.Format("{0}:{1:###,###,###.##}", this.currencyField, this.amountField));
        }

        #endregion

    }
    #endregion

    public abstract partial class AbstractBooking
    {
        #region FieldsAndProperties

        /// <summary>
        /// Template to use
        /// </summary>
        public string TemplateFile = string.Empty;

        /// <summary>
        /// List of local taxes
        /// </summary>
        public string LocalTaxList = string.Empty;

        /// <summary>
        /// File to process
        /// </summary>
        public string FileName = string.Empty;

        /// <summary>
        /// Load dataSet from Text Reader?
        /// </summary>
        public bool LoadTextReaderDataSet = false;

        /// <summary>
        /// DataSet from Text Reader
        /// </summary>
        public DataSet DataSetFromTextReader = null;

        /// <summary>
        /// Use test data
        /// </summary>
        public Boolean UseTestData = false;

        /// <summary>
        /// List of local taxes
        /// </summary>
        private List<string> cLocalTaxesList;

        // JARD - Development to read file Sabre
        /// <summary>
        /// Generic tax code
        /// </summary>
        public string GenericTax = string.Empty;

        #endregion

        #region Methods

        /// <summary>
        /// Method to read a File using a Template
        /// </summary>
        public abstract void ReadFile();

        /// <summary>
        /// Fill DataSet with Test data
        /// </summary>
        public abstract DataSet FillTestData();

        /// <summary>
        /// Process a Text File using a Template
        /// </summary>
        protected DataSet ProcessTemplate()
        {
            try
            {
                // Validate file name 
                if (string.IsNullOrEmpty(this.FileName))
                    throw new TemplateFileBookingReaderException(GetMessage("Error_FileRequired"));

                // Instanciate TextReader
                TReader lTextReader;
                lTextReader = new TReader();
                lTextReader.FileTemplate = this.TemplateFile;
                lTextReader.FileProcess = this.FileName;
                TReader.GenericTax = this.GenericTax;

                // Get DataSet
                DataSet lDS;
                lDS = lTextReader.LoadFile();

                return lDS;
            }
            catch (TemplateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new TemplateFileBookingReaderException(GetMessage("Error_ProcessTemplate"), Ex);
            }
        }

        /// <summary>
        /// Load DataSet if LoadTextReaderDataSet == true
        /// </summary>
        /// <param name="lDS">DataSet to save </param>
        protected void SaveDataSet(DataSet lDS)
        {
            try
            {
                // If load dataset 
                this.DataSetFromTextReader = null;
                this.DataSetFromTextReader = lDS;
            }
            catch (TemplateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new TemplateFileBookingReaderException(GetMessage("Error_SaveDataSet"), Ex);
            }
        }

        /// <summary>
        /// Get Only Schema from Template
        /// </summary>
        public DataSet GetTemplateSchema()
        {
            try
            {
                // Instanciate TextReader
                TReader lTextReader;
                lTextReader = new TReader();
                lTextReader.FileTemplate = this.TemplateFile;
                lTextReader.FileProcess = this.FileName;

                // Get DataSet
                DataSet lDS;
                lDS = lTextReader.CreateDataSet();

                return lDS;
            }
            catch (TemplateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new TemplateFileBookingReaderException(GetMessage("Error_TemplateSchema"), Ex);
            }
        }

        /// <summary>
        /// Get a value from Dataset validating Table, Column and Row and generation correct exception
        /// </summary>
        /// <param name="pDS">DataSet</param>
        /// <param name="pTableName">TableName</param>
        /// <param name="pColumn">table's column</param>
        /// <param name="nRow">Row number</param>
        /// <returns></returns>
        protected object GetDSValue(DataSet pDS, string pTableName, string pColumn, int nRow)
        {
            try
            {
                // Validate table
                if (!pDS.Tables.Contains(pTableName))
                {
                    throw new ArgumentException(string.Format("The table {0} no exists in dataset", pTableName));
                }

                // Validate column
                if (!pDS.Tables[pTableName].Columns.Contains(pColumn))
                {
                    throw new ArgumentException(string.Format("The column {0} no exists in table {1} for dataset", pColumn, pTableName));
                }

                // Validate row
                if (pDS.Tables[pTableName].Rows.Count <= nRow)
                {
                    throw new ArgumentException(string.Format("The row {0} no exists in table {1} for dataset", nRow, pTableName));
                }

                // Validate null
                if ((pDS.Tables[pTableName].Rows[nRow][pColumn] == null) || (pDS.Tables[pTableName].Rows[nRow][pColumn] is System.DBNull))
                {
                    throw new ArgumentException(string.Format("The column {0} in row {1} is null in table {2} for dataset", pColumn, nRow, pTableName));
                }

                return pDS.Tables[pTableName].Rows[nRow][pColumn];
            }
            catch (ObjectCreateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new ObjectCreateFileBookingReaderException(GetMessage("Error_GetData"), Ex);
            }
        }

        /// <summary>
        /// Test if a tax is local comparing with LocalTaxList
        /// </summary>
        /// <param name="pTax">Tax to test</param>
        /// <returns></returns>
        protected Boolean IsLocalTax(String pTax)
        {
            try
            {
                // Populate List
                if (cLocalTaxesList == null)
                {
                    if (!string.IsNullOrEmpty(LocalTaxList))
                    {
                        cLocalTaxesList = new List<string>(LocalTaxList.Split(','));
                    }
                    else
                        return false;
                }

                // Search for Tax
                return cLocalTaxesList.Exists(delegate(String value) { return value.Equals(pTax, StringComparison.OrdinalIgnoreCase); });
            }
            catch (ObjectCreateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new ObjectCreateFileBookingReaderException(string.Format(GetMessage("Error_IsLocal"), pTax), Ex);
            }
        }

        /// <summary>
        /// Format a String time in format HHMM o HHMMa
        /// </summary>
        /// <param name="pTime"></param>
        /// <returns></returns>
        protected String FormatTime(String pTime)
        {
            try
            {
                // Empty date
                pTime = pTime.Trim();
                if(string.IsNullOrEmpty(pTime) || pTime=="Empty")
                    return string.Empty;

                string lTime;
                int l12h = 0;
                if (pTime.Length > 4)
                  //if (pTime[4] == 'P' JARD Cuando la hora hora es PM y esta entre las 12:00 y 12:59 no se debe sumasr 12 horas.
                  if (pTime[4] == 'P' && int.Parse(pTime.Substring(0, 2)) < 12)                    // PM
                        l12h = 12;
                lTime = (int.Parse(pTime.Substring(0, 2)) + l12h).ToString() + ":" + pTime.Substring(2, 2);

                return lTime;
            }
            catch (ObjectCreateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new ObjectCreateFileBookingReaderException(string.Format(GetMessage("Error_FormatTime"), pTime), Ex);
            }
        }


        /// <summary>
        /// Convert partial date MMMdd and HHMM to DateTime
        /// </summary>
        /// <param name="lstrDate"></param>
        /// <returns></returns>
        protected DateTime? MMMddHHMM2DateTime(string lstrDate, DateTime? pDatePNR, string pTime)                               
        {
            try
            {
                // empty value
              if (string.IsNullOrEmpty(lstrDate))
                  return null;

                // Culture for english
                IFormatProvider FPEnglish = new CultureInfo("en-US", false);

                // Full formatted date
                if (!pDatePNR.HasValue)
                    pDatePNR = DateTime.Today;
                string lFull = lstrDate + pDatePNR.Value.Year.ToString() + " " + FormatTime(pTime);
              
                // Convert Date
                DateTime lDate = DateTime.Parse(lFull, FPEnglish);

                // Adjust date
                if (lDate < pDatePNR)
                    lDate = lDate.AddYears(1);

                return lDate;
            }
            catch (ObjectCreateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new ObjectCreateFileBookingReaderException(string.Format(GetMessage("Error_MMMddHHMM"), lstrDate, pTime), Ex);
            }
        }

        /// <summary>
        /// Convert partial date MMMdd to DateTime
        /// </summary>
        /// <param name="lstrDate"></param>
        /// <returns></returns>
        protected DateTime? MMMdd2DateTime(string lstrDate, DateTime? pDatePNR)
        {
            try
            {
                // empty value
                if (string.IsNullOrEmpty(lstrDate))
                    return null;

                // Culture for english
                IFormatProvider FPEnglish = new CultureInfo("en-US", false);

                // Full formatted date
                if (!pDatePNR.HasValue)
                    pDatePNR = DateTime.Today;
                string lFull = lstrDate + pDatePNR.Value.Year.ToString();

                // Convert Date
                DateTime lDate = DateTime.Parse(lFull, FPEnglish);

                // Adjust date
                if (lDate > pDatePNR)
                    lDate = lDate.AddYears(-1);

                return lDate;
            }
            catch (ObjectCreateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new ObjectCreateFileBookingReaderException(string.Format(GetMessage("Error_MMMdd"), lstrDate), Ex);
            }
        }

        /// <summary>
        /// Convert partial date MMMdd to DateTime
        /// </summary>
        /// <param name="lstrDate"></param>
        /// <returns></returns>
        protected DateTime? ddMMM2DateTime(string lstrDate, DateTime? pDatePNR)
        {
            try
            {
                // empty value
                if(string.IsNullOrEmpty(lstrDate))
                    return null;

                // Culture for english
                IFormatProvider FPEnglish = new CultureInfo("en-US", false);

                // Full formatted date
                if(!pDatePNR.HasValue)
                    pDatePNR = DateTime.Today;
                string lFull = lstrDate + pDatePNR.Value.Year.ToString( );

                // Convert Date
                DateTime lDate = DateTime.Parse(lFull, FPEnglish);

                // Adjust date
                if(lDate > pDatePNR)
                    lDate = lDate.AddYears(-1);

                return lDate;
            }
            catch(ObjectCreateFileBookingReaderException)
            {
                throw;
            }
            catch(Exception Ex)
            {
                throw new ObjectCreateFileBookingReaderException(string.Format(GetMessage("Error_MMMdd"), lstrDate), Ex);
            }
        }

        /// <summary>
        /// Convert partial date MMMdd to DateTime
        /// </summary>
        /// <param name="lstrDate"></param>
        /// <returns></returns>
        protected DateTime? ddMMMyyyy2DateTime(string lstrDate, DateTime? pDatePNR)
        {
            try
            {
                // empty value
                if (string.IsNullOrEmpty(lstrDate))
                    return null;

                // Culture for english
                IFormatProvider FPEnglish = new CultureInfo("en-US", false);

                // Full formatted date
                if (!pDatePNR.HasValue)
                    pDatePNR = DateTime.Today;
                string lFull = lstrDate;

                // Convert Date
                DateTime lDate = DateTime.Parse(lFull, FPEnglish);

                return lDate;
            }
            catch (ObjectCreateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new ObjectCreateFileBookingReaderException(string.Format(GetMessage("Error_MMMdd"), lstrDate), Ex);
            }
        }

        /// <summary>
        /// Convert a MMyy date to the last date of month
        /// </summary>
        /// <param name="pDate">Date to convert</param>
        /// <returns></returns>
        protected DateTime? MMyy2DateTime(string pDate)
        {
            try
            {
              // empty value
              if (string.IsNullOrEmpty(pDate))
                  return null;

                return new DateTime(2000 + int.Parse(pDate.Substring(2)), int.Parse(pDate.Substring(0, 2)), 1).AddMonths(1).AddDays(-1);
            }
            catch (ObjectCreateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new ObjectCreateFileBookingReaderException(string.Format(GetMessage("Error_MMyy"), pDate), Ex);
            }
        }

        /// <summary>
        /// Get Message from Resource File
        /// </summary>
        /// <param name="lMessageCode"></param>
        /// <returns></returns>
        protected string GetMessage(string lMessageCode)
        {
            try
            {
                return FileBookingReader.ErrorMessage.ResourceManager.GetString(lMessageCode);
            }
            catch (GeneralFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                throw new GeneralFileBookingReaderException(string.Format(GetMessage("Error_GetMessage"), lMessageCode), Ex);
            }
        }
   
        #endregion 
    }
}