using AmadeusLATAM.MBO.AutomatedDocuments.DAL.Managements;
using AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer;
using AmadeusLATAM.MBO.AutomatedDocuments.Utilities.Explorer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Xml.Linq;

namespace ExplorerReader_Finances
{
    public class ExplorerReaderXMLDetail
    {
        private string strErrorDescription = "";
        public int CustomerId { get; set; }
        public int DocumentType { get; set; }

        ExplorerRecordManagement explorerRecordManagement = new ExplorerRecordManagement();
        public List<BookingDetail> GetExplorerXmlDetail()
        {
            List<BookingDetail> lstBookingDetail = new List<BookingDetail>();

            try
            {
                DataTable dtlista = explorerRecordManagement.GetExplorerXmlDetail();

                foreach (DataRow item in dtlista.Rows)
                {
                    //desearlizar de string a objeto BookingDetail
                    BookingDetail bookingDetail = Utilities.GetObjectFromXML<BookingDetail>(item.ItemArray[1].ToString());
                    lstBookingDetail.Add(bookingDetail);
                }

                return lstBookingDetail;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public bool SaveFile()
        {
            bool save = false;
            List<BookingDetail> lstBookingDetails = GetExplorerXmlDetail();
            try
            {
                foreach (var bookingDetail in lstBookingDetails)
                {
                    BookingDetail bookingDetailAux = new BookingDetail();
                    bookingDetailAux = bookingDetail;

                    using (TransactionScope transaction = new TransactionScope())
                    {
                        bool exisCustomer = CustomerExist(bookingDetail);

                        bool tieneRemakes = false;
                        UserDefinedDataField userDefinedDataField = new UserDefinedDataField();
                        bookingDetailAux = userDefinedDataField.ObtenerRemakes(bookingDetailAux.userDefinedDataFields, bookingDetailAux, out tieneRemakes);

                        if (!tieneRemakes)
                        {
                            bookingDetailAux.agency.AgencyBranchID = Convert.ToInt32(explorerRecordManagement.sp_LoadParametersOnline().Rows[0].ItemArray[1].ToString());
                            bookingDetailAux.DestinationID = Convert.ToInt32(explorerRecordManagement.sp_LoadParametersOnline().Rows[0].ItemArray[13].ToString());
                            bookingDetailAux.EmpSalesmanID = explorerRecordManagement.sp_LoadCustomerParametersOnline().Rows[0].ItemArray[18].ToString();
                            bookingDetailAux.Observation = "Sin Obervaciones";
                            bookingDetailAux.SalesTypeID = Convert.ToInt32(explorerRecordManagement.sp_LoadParametersOnline().Rows[0].ItemArray[14].ToString());
                        }

                        bookingDetailAux.UserCode = "ROBOT_USER";
                        bookingDetailAux.CoinIATACode = "COP";
                        bookingDetailAux.IATACode = null;
                        bookingDetailAux.CustomerId = ValidateCustomerData("900525542"/*bookingDetailAux.customer.customerId*/, "NIT"/*bookingDetail.customer.documentType.Code*/);

                        DataSet dt = explorerRecordManagement.InsertFileData(bookingDetailAux);

                        if (dt != null)
                        {
                            if (dt.Tables[0].Rows.Count > 0)
                            {
                                bookingDetailAux.FileId = Convert.ToInt32(dt.Tables[0].Rows[0].ItemArray[0]);
                                SaveFileDetail(bookingDetailAux);
                                explorerRecordManagement.UpdateExplorerDetailStatusProcess(true, bookingDetailAux.id);
                                transaction.Complete();
                                save = true;

                            }
                        }
                        else
                            save = false;

                    }
                }
                return save;
            }
            catch (Exception e)
            {

                throw;
            }


        }

        public void SaveFileDetail(BookingDetail bookingDetail)
        {
            bool save = false;

            foreach (var item in bookingDetail.items)
            {
                if (item.description.Contains("Doméstico"))
                {
                    bookingDetail.SubproductId = 3;
                }
                else if (item.description.Contains("nacional"))
                {
                    bookingDetail.SubproductId = 3;
                }
                else
                {
                    bookingDetail.SubproductId = 12;
                }

                bookingDetail.AmadeusValidationValue = bookingDetail.passengers.ElementAt(0).tickets.ElementAt(0).number.Split('-')[1];
                bookingDetail.TRM = explorerRecordManagement.GetTRM(bookingDetail);

                //foreach (var passenger in bookingDetail.passengers)
                //{
                //    explorerRecordManagement.InsertFileDetailData(bookingDetail, passenger);
                //}



            }
        }
        public bool CustomerExist(BookingDetail bookingDetail)
        {
            bool facturado = false;
            try
            {
                bookingDetail.customerExists = ExplorerRecordManagement.CustomerExists("900525542"/*bookingDetail.customer.customerId*/, "NIT");//ajustar ese nit que no quede quemado
                if (!bookingDetail.customerExists)
                {
                    strErrorDescription += "El cliente no esta creado. ";
                    facturado = false;
                }
                else
                {
                    facturado = true;
                }
            }
            catch (Exception ex)
            {
                strErrorDescription += "El cliente no esta creado. " + ex.Message;
            }

            return facturado;
        }

        private int ValidateCustomerData(string documentNumber, string documetType)
        {
            int customerId = 0;
            int documetTypeId = explorerRecordManagement.GetDocumentTypeIdByName(documetType);

            if (documetTypeId != 0)
            {
                customerId = Convert.ToInt32(explorerRecordManagement.ValidateCustomerData(documentNumber, documetTypeId).Tables[0].Rows[0].ItemArray[0].ToString());
            }
            return customerId;
        }

        //if (oSaveFile.AgentId != "0")
        //  {
        //      DataTable SalesManData = RM_DAL.ValidateAgentData(oSaveFile);
        //      if (SalesManData.Rows.Count > 0)
        //          oSaveFile.EmpAgentId = Convert.ToInt32(SalesManData.Rows[0]["IDEmployee"].ToString());
        //      else
        //          oSaveFile.EmpAgentId = 0;
        //  }



        //ValidateBranch();

        //private void ValidateBranch()
        //{
        //    //Sucursal
        //    DataSet AgencyData;
        //    if (string.IsNullOrEmpty(oSaveFile.RM_Branch))
        //    {
        //        AgencyData = RM_DAL.ValidateAgencyData(oSaveFile.OID, 0);
        //        if (int.Parse(AgencyData.Tables[0].Rows[0][2].ToString()) > 1)
        //        {
        //            oSaveFile.AgencyBranchId = Convert.ToInt32(AgencyData.Tables[0].Rows[0][1]);
        //            oSaveFile.BranchId = oSaveFile.AgencyBranchId;
        //        }
        //        else
        //        {
        //            oSaveFile.AgencyBranchId = Convert.ToInt32(AgencyData.Tables[0].Rows[0][0]);
        //            oSaveFile.BranchId = oSaveFile.AgencyBranchId;
        //        }
        //    }
        //    else
        //    {
        //        AgencyData = RM_DAL.ValidateAgencyData(oSaveFile.OID, System.Convert.ToInt32(oSaveFile.RM_Branch));
        //        if (AgencyData.Tables[0].Rows.Count > 0)
        //        {
        //            bool ABID = System.Convert.ToBoolean(AgencyData.Tables[0].Rows[0]["AgencyExist"]);
        //            if (ABID)
        //            {
        //                oSaveFile.AgencyBranchId = System.Convert.ToInt32(oSaveFile.RM_Branch);
        //                oSaveFile.BranchId = System.Convert.ToInt32(oSaveFile.RM_Branch);
        //            }
        //            else
        //            {
        //                oSaveFile.AgencyBranchId = oRoutesFiles.BranchId;
        //                oSaveFile.BranchId = oRoutesFiles.BranchId;
        //                oSaveFile.DocIssuesOptional.Add(23, "");
        //            }
        //        }
        //    }
        //}

        //private void ValidateCustomerID()
        //{
        //    //CustomerData
        //    DataSet CustomerData;
        //    CustomerData = RM_DAL.ValidateCustomerData(oSaveFile.RM_DocNum, oSaveFile.DocTypeID);
        //    if (CustomerData.Tables[0].Rows.Count > 0)
        //    {
        //        oSaveFile.CustomerId = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerId"].ToString());
        //        _oUtilities.GenerateRef = int.Parse(CustomerData.Tables[0].Rows[0]["DocumentToGenerate"].ToString());
        //        CustomerType = int.Parse(CustomerData.Tables[0].Rows[0]["CustomerTypeId"].ToString());

        //        _oUtilities.IsCCAct = IsCCAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HCostCenter"].ToString());
        //        _oUtilities.IsIdEmpAct = IsIdEmpAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HEmployees"].ToString());
        //        _oUtilities.IsTRAct = IsTRAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HReasonCode"].ToString());
        //        _oUtilities.IsSOAct = IsSOAct = System.Convert.ToBoolean(CustomerData.Tables[0].Rows[0]["HOrderonwatch"].ToString());

        //        CustomerThirdpartyId = int.Parse(CustomerData.Tables[0].Rows[0]["ThirdPartyId"].ToString());
        //        if (oSaveFile.EmpSalesmanId == "0")
        //            oSaveFile.EmpSalesmanId = CustomerData.Tables[0].Rows[0]["SalesManID"].ToString();
        //    }
        //    else
        //    {
        //        oSaveFile.DocIssues.Add(24, "");
        //        _oUtilities.DocState = 2;
        //    }

        //    if (CustomerType == 2)
        //        oSaveFile.DocIssuesSpecial.Clear();

        //    if (oSaveFile.AgentId == "")
        //    {
        //        ValidateAgentdata(CustomerData);
        //    }
        //}

        //private void ValidateEmpSalesMan()
        //{
        //    //Sales Man Data
        //    if (oSaveFile.EmpSalesmanId != "0")
        //    {
        //        DataTable SalesManData = RM_DAL.ValidateSalesManData(oSaveFile);
        //        if (SalesManData.Rows.Count > 0)
        //            oSaveFile.EmpSalesmanId = SalesManData.Rows[0]["IDEmployee"].ToString();
        //        else
        //            oSaveFile.EmpSalesmanId = "0";

        //    }
        //}

    }
}
