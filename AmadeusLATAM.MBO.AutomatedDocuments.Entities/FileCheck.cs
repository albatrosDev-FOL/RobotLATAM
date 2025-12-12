using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Globalization;
using System.Data;
using System.Configuration;
using System.Xml;
using IntegraUtil;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class FileCheck
    {
        Record _eRecord;
        XDocument _XMLFile;
        int _FileId;
        string _TypeRM = "";
        //-----
        #region Variables
        string _PNR;
        int _EndOfBooking;
        int _GDS;
        int GDSStateId;
        string _FileName;
        DateTime _CreationDate;
        int _AgencyBranchId;
        string _OID;
        string _UserCode = "ROBOT_USER";
        int _CustomerId;
        int _FileStateId = 1;
        int _ElectronicBillingCust;
        string _CoinIATACode;
        string _CityIATACode = "";
        string _Tipo_Regimen = "";
        string _Ref_DIAN = "";
        string _Tipo_Responsabilidades = "";
        string _Tipo_Obligaciones = "";
        string _Naturaleza = "";
        int _TypeRefID;
        decimal _RefDian;
        string _TypeResponsabilities = "";
        string _TypeResponsability = "";
        string _TypeObligations = "";
        string _TypeObligation = "";
        string _ZipCode;
        int _DestinationId = 4;
        int _EmpAgentId;
        string _AgentName;
        string _EmpSalesmanId = "0";
        string _AgentId = "0";
        List<remarksPaxCC> _ccPaxA;
        List<remarksPaxCC> _ccIdentPaxA;
        string _Observation = string.Empty;
        int _SalesTypeId = 0;
        int _IATACode;
        string _RM_Branch;
        string _RM_DocNum = "0";
        decimal _RM_ReferenceValue = 0;
        decimal _RM_ReferenceFareDIAN = 0;

        Dictionary<Int32, string> _DocIssues;
        Dictionary<Int32, string> _DocIssuesOptional;
        Dictionary<Int32, string> _DocIssuesSpecial;
        int _DocStatus = 4;
        int _BranchId;
        int _DigitoVerificacion;
        string _RM_NOMBRES;
        string _RM_APELLIDOS;
        string _RM_REGIMEN;
        string _RM_TEL;
        string _RM_FE;
        string _RM_DIR;
        string _RM_NUMCEL;
        string _RM_CONTACTO;
        string _RM_MAIL;
        string _RM_MAIL2;
        decimal _RM_TA;
        decimal _RM_IVATA;
        decimal _RM_FSC;
        decimal _RM_IVAFSC;
        decimal _RM_FEE;
        decimal _RM_IVAFEE;
        decimal _RM_DESCUENTO;
        int _RM_IDTA_DESCUENTO;
        string _RM_DocType;
        string _CostCenter = "0";
        string _IdEmployees = "0";
        string _ServiceOrder = string.Empty;
        string _TR = "0";
        string _TC_Propia = "";
        int _TypeTCP;
        bool _HTC_Owner;
        int _FpTaM;
        string _FPFranchise = "";
        string _FPTCnumber = "";
        string _FPVoucher = "";
        string _FPAuth = "";
        List<Payments> lstPayments;



        public bool isOnlineCustInfoComplete { get; set; }
        public bool isWebAir { get; set; }
        public bool isxMLAir { get; set; }
        public Customer cust;
        public bool customerExists = false;
        public bool IdentificationTypeExists = false;
        public bool Exists = false;
        private List<RemarksFileSave> remarksFileSave;
        int _DocTypeID;

        public List<Payments> LstPayments
        {
            get { return lstPayments; }
            set { lstPayments = value; }
        }

        public int DocTypeID
        {
            get { return _DocTypeID; }
            set { _DocTypeID = value; }
        }


        int _NoFacturar;

        public int NoFacturar
        {
            get { return _NoFacturar; }
            set { _NoFacturar = value; }
        }
        public int BranchId
        {
            get { return _BranchId; }
            set { _BranchId = value; }
        }

        public Dictionary<Int32, string> DocIssuesSpecial
        {
            get { return _DocIssuesSpecial; }
            set { _DocIssuesSpecial = value; }
        }

        public Dictionary<Int32, string> DocIssuesOptional
        {
            get { return _DocIssuesOptional; }
            set { _DocIssuesOptional = value; }
        }

        public Dictionary<Int32, string> DocIssues
        {
            get { return _DocIssues; }
            set { _DocIssues = value; }
        }

        public int DocStatus
        {
            get { return _DocStatus; }
            set { _DocStatus = value; }
        }

        public int FileId
        {
            get { return _FileId; }
            set { _FileId = value; }
        }

        public Record ERecord
        {
            get { return _eRecord; }
            set { _eRecord = value; }
        }

        decimal _TMR;

        public decimal TMR
        {
            get { return _TMR; }
            set { _TMR = value; }
        }

        List<FileDetailsCheck> _FileDetails;

        public List<FileDetailsCheck> FileDetails
        {
            get { return _FileDetails; }
            set { _FileDetails = value; }
        }

        public string RM_DocNum
        {
            get { return _RM_DocNum; }
            set { _RM_DocNum = value; }
        }

        public string RM_DocType
        {
            get { return _RM_DocType; }
            set { _RM_DocType = value; }
        }

        public string RM_Branch
        {
            get { return _RM_Branch; }
            set { _RM_Branch = value; }
        }

        public XDocument XMLFile
        {
            get { return _XMLFile; }
            set { _XMLFile = value; }
        }

        public DateTime CreationDate
        {
            get { return _CreationDate; }
            set { _CreationDate = value; }
        }

        public int AgencyBranchId
        {
            get { return _AgencyBranchId; }
            set { _AgencyBranchId = value; }
        }

        public string OID
        {
            get { return _OID; }
            set { _OID = value; }
        }

        public string UserCode
        {
            get { return _UserCode; }
            set { _UserCode = value; }
        }

        public int CustomerId
        {
            get { return _CustomerId; }
            set { _CustomerId = value; }
        }

        public int FileStateId
        {
            get { return _FileStateId; }
            set { _FileStateId = value; }
        }

        public string CoinIATACode
        {
            get { return _CoinIATACode; }
            set { _CoinIATACode = value; }
        }

        public int DestinationId
        {
            get { return _DestinationId; }
            set { _DestinationId = value; }
        }

        public int EmpAgentId
        {
            get { return _EmpAgentId; }
            set { _EmpAgentId = value; }
        }

        public string AgentName
        {
            get { return _AgentName; }
            set { _AgentName = value; }
        }

        public string EmpSalesmanId
        {
            get { return _EmpSalesmanId; }
            set { _EmpSalesmanId = value; }
        }

        public string AgentId
        {
            get { return _AgentId; }
            set { _AgentId = value; }
        }

        public string Observation
        {
            get { return _Observation; }
            set { _Observation = value; }
        }

        public int SalesTypeId
        {
            get { return _SalesTypeId; }
            set { _SalesTypeId = value; }
        }

        public int IATACode
        {
            get { return _IATACode; }
            set { _IATACode = value; }
        }

        public string PNR
        {
            get { return _PNR; }
            set { _PNR = value; }
        }

        public int GDS
        {
            get { return _GDS; }
            set { _GDS = value; }
        }

        public int GDSStateID
        {
            get { return GDSStateId; }
            set { GDSStateId = value; }
        }

        public string FileName
        {
            get { return _FileName; }
            set { _FileName = value; }
        }

        public int EndOfBooking
        {
            get { return _EndOfBooking; }
            set { _EndOfBooking = value; }
        }

        public string CostCenter
        {
            get { return _CostCenter; }
            set { _CostCenter = value; }
        }

        public string IdEmployees
        {
            get { return _IdEmployees; }
            set { _IdEmployees = value; }
        }

        public string ServiceOrder
        {
            get { return _ServiceOrder; }
            set { _ServiceOrder = value; }
        }

        public string TR
        {
            get { return _TR; }
            set { _TR = value; }
        }

        public decimal RM_ReferenceValue
        {
            get { return _RM_ReferenceValue; }
            set { _RM_ReferenceValue = value; }
        }

        public decimal RM_ReferenceFareDIAN
        {
            get { return _RM_ReferenceFareDIAN; }
            set { _RM_ReferenceFareDIAN = value; }
        }

        public string RM_Nombres
        {
            get { return _RM_NOMBRES; }
            set { _RM_NOMBRES = value; }
        }
        public string RM_Apellidos
        {
            get { return _RM_APELLIDOS; }
            set { _RM_APELLIDOS = value; }
        }
        public string RM_Tel
        {
            get { return _RM_TEL; }
            set { _RM_TEL = value; }
        }
        public string RM_Dir
        {
            get { return _RM_DIR; }
            set { _RM_DIR = value; }
        }
        public string RM_NumCel
        {
            get { return _RM_NUMCEL; }
            set { _RM_NUMCEL = value; }
        }
        public string RM_Mail
        {
            get { return _RM_MAIL; }
            set { _RM_MAIL = value; }
        }
        public decimal RM_Ta
        {
            get { return _RM_TA; }
            set { _RM_TA = value; }
        }
        public decimal RM_IvaTa
        {
            get { return _RM_IVATA; }
            set { _RM_IVATA = value; }
        }

        public decimal RM_FSC
        {
            get { return _RM_FSC; }
            set { _RM_FSC = value; }
        }
        public decimal RM_IvaFSC
        {
            get { return _RM_IVAFSC; }
            set { _RM_IVAFSC = value; }
        }

        public decimal RM_Fee
        {
            get { return _RM_FEE; }
            set { _RM_FEE = value; }
        }
        public decimal RM_IvaFee
        {
            get { return _RM_IVAFEE; }
            set { _RM_IVAFEE = value; }
        }

        public decimal RM_DESCUENTO
        {
            get { return _RM_DESCUENTO; }
            set { _RM_DESCUENTO = value; }
        }

        public int RM_IDTA_DESCUENTO
        {
            get { return _RM_IDTA_DESCUENTO; }
            set { _RM_IDTA_DESCUENTO = value; }
        }

        public List<RemarksFileSave> RemarksFileSaves { get => remarksFileSave; set => remarksFileSave = value; }
        public bool HTC_Owner { get => _HTC_Owner; set => _HTC_Owner = value; }
        public int FpTaM { get => _FpTaM; set => _FpTaM = value; }
        public string FPFranchise { get => _FPFranchise; set => _FPFranchise = value; }
        public string FPTCnumber { get => _FPTCnumber; set => _FPTCnumber = value; }
        public string FPVoucher { get => _FPVoucher; set => _FPVoucher = value; }
        public string FPAuth { get => _FPAuth; set => _FPAuth = value; }
        public List<remarksPaxCC> CcPaxA { get => _ccPaxA; set => _ccPaxA = value; }
        public List<remarksPaxCC> CcIdentPaxA { get => _ccIdentPaxA; set => _ccIdentPaxA = value; }

        #endregion

        #region AIR Remark Vars
        string RMSucursal = "RM*SUCURSAL/";
        string RMNum = "RM*NUM/";
        string RMTipoDoc = "RM*TIPODOC/";
        string RMDT = "RM*DT/";
        string RMVENDEDOR = "RM*VENDEDOR/";
        string RMOB = "RM*OB/";
        string RMTV = "RM*TV/";
        string RMCC = "RM*CC/";
        string RMRV = "RM*RV/";
        string RMOS = "RM*OS/";
        string RMID = "RM*ID/";
        string RMTR = "RM*TR/";
        string RMNOMBRES = "RM*NOMBRES/"; //[Nombres del cliente]
        string RMAPELLIDOS = "RM*APELLIDOS/"; //[Apellidos del cliente]
        string RMTEL = "RM*TEL/"; //[Teléfono del cliente]
        string RMDIR = "RM*DIR/"; //[Dirección del cliente]
        string RMNUMCEL = "RM*NUMCEL/"; //[Numero de celular del cliente]
        string RMMAIL = "RM*MAIL/"; //[Correo electrónico del cliente]
        string RMMAILALT = "RM*MAIL2/"; //[Correo electrónico alterno del cliente]
        string RMTA = "RM*TA/"; //[Valor Tarifa administrativa especial]
        string RMIVATA = "RM*IVATA/"; //[Valor del IVA TA especial]
        string RMFSC = "RM*FSC/"; //[Valor Tarifa administrativa especial]
        string RMIVAFSC = "RM*IVAFSC/"; //[Valor del IVA TA especial]
        string RMFEE = "RM*FEE/"; //[Valor FEE especial]
        string RMIVAFEE = "RM*IVAFEE/"; //[Valor del IVA del FEE especial]
        string RMCIUDAD = "RM*CIUDAD/"; //[Ciudad]
        string RMNATULAREZA = "RM*NATURALEZA/"; //[Ciudad]
        string RMTIQUETEADOR = "RM*TIQUETEADOR/"; //[Tiqueteador]
        string RMNOFACTURAR = "RM*NOFACTURAR"; //[No factura, solo exp]
        string RMNOFACTURAR_ = "RM*NO FACTURAR"; //[No factura, solo exp]
        string RMFE = "RM*EB"; //MARCACION CLIENTE
        string RMTCP = "RM*TCPROPIA"; //Tarjecta de Credito Propia
        string RMFPTA = "RM*FPTA"; //forma de Pago de la TA
        string _FpTa = "";
        string RMTIPOVALOR = "RM*TIPOVALOR/"; //MARCACION CLIENTE
        string RMTIPOREGIMEN = "RM*TIPOREG/"; //TIPO REGIMEN CLIENTE
        string RMRESPONSABILIDADES = "RM*RESPONSABILIDADES/"; //RESPONSABILIDADES DEL CLIENTE RUT Casilla 53
        string RMOBLIGACIONES = "RM*OBLIGACIONES/"; //OBLIGACIONES DEL CLIENTE RUT Casilla 54

        string RMCONTACTO = "RM*CONTACTO/"; //CONTACTO CLIENTE
        string RMREFERENCIA = "RM*REFERENCIA/";
        string RMDESCUENTOAIR = "RM*DESCUENTO/";
        string RMTIDENPAX = "RM*TIDENPAX/";
        string RMCCPAX = "RM*CCPAX/";

        #endregion


        public string AssignFileVars(bool isVen, DataSet CompanyData, ref Boolean generateInvoice)
        {
            try
            {
                isOnlineCustInfoComplete = true;
                string IssuesMsg = string.Empty;
                int intAuxOut; //Created for using in intTryParse scenarios
                decimal decAuxOut; //Created for using in decTryParse scenarios
                DocIssues = new Dictionary<int, string>();
                DocIssuesOptional = new Dictionary<int, string>();
                DocIssuesSpecial = new Dictionary<int, string>();
                _GDS = Convert.ToInt32(XMLFile.Root.Element("GDS").Value);
                isWebAir = Convert.ToBoolean(XMLFile.Root.Descendants("isOnline").ToList()[0].Value);
                isxMLAir = Convert.ToBoolean(XMLFile.Root.Descendants("isXmlAir").ToList()[0].Value);
                if (isxMLAir)
                {
                    _TypeRM = "";
                }
                else
                {
                    _TypeRM = "remark";
                }
                #region Sabre Remark Vars
                if (_GDS == 2)
                {
                    RMSucursal = "SUCURSAL/";
                    RMNum = "NUM/";
                    RMTipoDoc = "TIPODOC/";
                    RMDT = "DT/";
                    RMVENDEDOR = "VENDEDOR/";
                    RMOB = "OB/";
                    RMTV = "TV/";
                    RMCC = "CC/";
                    RMRV = "RV/";
                    RMOS = "OS/";
                    RMID = "ID/";
                    RMTR = "TR/";
                }
                #endregion

                _PNR = XMLFile.ToString().Contains("RecordLocator") ? XMLFile.Root.Element("RecordLocator").Value : string.Empty;

                _FileName = XMLFile.Root.Element("FileName").Value;
                _CreationDate = XMLFile.ToString().Contains("DateCreation") ? DateTime.Parse(XMLFile.Root.Element("DateCreation").Value) : new DateTime(1900, 01, 01);
                _AgentName = XMLFile.ToString().Contains("EmmisionAgentSine") ? XMLFile.Root.Element("EmmisionAgentSine").Value : string.Empty;
                _OID = XMLFile.ToString().Contains("OfficeIDBooking") ? XMLFile.Root.Element("OfficeIDBooking").Value : string.Empty;
                _IATACode = XMLFile.ToString().Contains("IataNumberTicketing") ? Convert.ToInt32(XMLFile.Root.Element("IataNumberTicketing").Value) : 0;

                if (XMLFile.ToString().Contains("Tickets") && XMLFile.Root.Element("Passengers").Element("Passenger").Element("Tickets") != null) //Verifica si tiene TKT
                {
                    if (!XMLFile.Root.Element("Passengers").Element("Passenger").Element("Tickets").Element("Ticket").Element("Fares").IsEmpty)
                    {
                        if (string.IsNullOrEmpty(XMLFile.Root.Element("Passengers").Element("Passenger").Element("Tickets").Element("Ticket").Element("Fares").Element("Fare").Element("CurrencyCodeTotal").Value))
                        {
                            if (!string.IsNullOrEmpty(XMLFile.Root.Element("Passengers").Element("Passenger").Element("Tickets").Element("Ticket").Element("Fares").Element("Fare").Element("CurrencyTypeCode").Value))
                                _CoinIATACode = XMLFile.Root.Element("Passengers").Element("Passenger").Element("Tickets").Element("Ticket").Element("Fares").Element("Fare").Element("CurrencyTypeCode").Value;
                            else
                            {
                                if (isVen)
                                    _CoinIATACode = "VEF";
                                else
                                    _CoinIATACode = "COP";
                            }
                        }
                        else
                            _CoinIATACode = XMLFile.Root.Element("Passengers").Element("Passenger").Element("Tickets").Element("Ticket").Element("Fares").Element("Fare").Element("CurrencyCodeTotal").Value;

                        var tmrStr = XMLFile.Root.Element("Passengers").Element("Passenger").Element("Tickets").Element("Ticket").Element("Fares").Element("Fare").Element("BuyingRate1").Value;
                        if (CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator == ",")
                            _TMR = System.Convert.ToDecimal(tmrStr.Replace('.', ','));
                        else
                            _TMR = System.Convert.ToDecimal(tmrStr);
                    }
                    else
                    {
                        if (isVen)
                            _CoinIATACode = "VEF";
                        else
                            _CoinIATACode = "COP";
                    }
                }

                var M_Branch = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMSucursal));
                var M_DocNum = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMNum));
                var M_DocType = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTipoDoc));
                var M_NoFacturar = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMNOFACTURAR));
                var M_NoFacturar_ = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMNOFACTURAR_));
                var M_TipoValor_ = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTIPOVALOR));






                //Valor de Referencia
                var _RefDIAN = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMREFERENCIA));
                if (_RefDIAN.ToList().Count > 0)
                {
                    _Ref_DIAN = _RefDIAN.ToList()[0].Value.Split(new string[] { RMREFERENCIA }, StringSplitOptions.RemoveEmptyEntries)[1];

                    if (_Ref_DIAN == "0") //Optional
                        _RM_ReferenceFareDIAN = 0;
                    else
                    {
                        _Ref_DIAN = _Ref_DIAN.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                        try
                        {
                            _RM_ReferenceFareDIAN = Convert.ToDecimal(_Ref_DIAN);
                        }
                        catch
                        {
                            _RM_ReferenceFareDIAN = -1;
                        }
                    }
                }
                remarksPaxCC remarksPaxCC1;
                List<remarksPaxCC> remarksPaxCCs = new List<remarksPaxCC>();
               var _Obs1 = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMCCPAX));
                foreach (var itemObs in _Obs1)
                {
                    remarksPaxCC1 = new remarksPaxCC();
                    remarksPaxCC1.IdentiCC = itemObs.Value.Split(new string[] { RMCCPAX }, StringSplitOptions.RemoveEmptyEntries).Length > 1 ? itemObs.Value.Split(new string[] { RMCCPAX }, StringSplitOptions.RemoveEmptyEntries)[1] : string.Empty;
                    remarksPaxCC1.TipoidentCC = "";
                    remarksPaxCCs.Add(remarksPaxCC1);

                }
              

                var _Obs2 = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTIDENPAX));
                int intA = 0;
                foreach (var itemObs in _Obs2)
                {
                    remarksPaxCCs[intA].TipoidentCC=itemObs.Value.Split(new string[] { RMTIDENPAX }, StringSplitOptions.RemoveEmptyEntries).Length > 1 ? itemObs.Value.Split(new string[] { RMTIDENPAX }, StringSplitOptions.RemoveEmptyEntries)[1] : string.Empty;
                    intA++;
                }



                int totalpax = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Count();


                //remarksPaxCCs.RemoveRange(totalpax, remarksPaxCCs.Count-totalpax);

                //this._ccPaxA = remarksPaxCCs;
                ////Cedula Pasajeros
                //var _ccPax = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMCCPAX));
                //if (_ccPax.ToList().Count > 0)
                //{
                //    _ccPaxA = _ccPax.ToList()[0].Value.Split(new string[] { RMCCPAX }, StringSplitOptions.RemoveEmptyEntries)[1];
                //    _ccPaxA = _ccPaxA.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                //}
                ////Tipo Cedula Pasajeros
                //var _typeccPax = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTIDENPAX));
                //if (_typeccPax.ToList().Count > 0)
                //{
                //    _typeCcPaxA = _typeccPax.ToList()[0].Value.Split(new string[] { RMTIDENPAX }, StringSplitOptions.RemoveEmptyEntries)[1];
                //    _typeCcPaxA = _typeCcPaxA.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                //}






                //_NoFacturar
                //------------------------//
                _NoFacturar = 0;
                if (M_NoFacturar.ToList().Count > 0)
                {
                    _NoFacturar = 1;
                }

                if (M_NoFacturar_.ToList().Count > 0)
                {
                    _NoFacturar = 1;
                }
                _RM_Branch = BranchId.ToString();
                if (M_Branch.ToList().Count > 0)
                {
                    _RM_Branch = M_Branch.ToList()[0].Value.Split(new string[] { RMSucursal }, StringSplitOptions.RemoveEmptyEntries)[1];

                    if (_RM_Branch.Contains("\n"))
                        _RM_Branch = _RM_Branch.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                    if (string.IsNullOrEmpty(_RM_Branch))
                        DocIssuesOptional.Add(23, "");
                    else
                    {
                        if (CompanyData.Tables[2].AsEnumerable().Where(x => x.Field<Int32>("ID").ToString() == _RM_Branch).ToList().Count == 0)
                        {
                            IssuesMsg += "El Código de Sucursal: '" + _RM_Branch + "' no se encuentra creado en Integra, se tomó el definido en la configuración del Robot!; ";
                            BranchId.ToString();
                            DocIssuesOptional.Add(23, "");
                        }
                    }
                }
                //else if (M_Branch.ToList().Count > 1)
                //{
                //    DocIssuesOptional.Add(23, "El remark Sucursal (RM*SUCURSAL/) existe mas de una vez. no pudo ser cargado!");
                //    IssuesMsg += "El remark Sucursal (RM*SUCURSAL/) existe mas de una vez. no pudo ser cargado!; ";
                //}

                //--------------------------//

                //else if (M_DocNum.ToList().Count > 1)
                //{
                //    DocIssuesOptional.Add(1, "El remark Número de Documento (RM*NUM/) existe mas de una vez. no pudo ser cargado!");
                //    IssuesMsg += "El remark Número de Documento (RM*NUM/) existe mas de una vez. no pudo ser cargado!; ";
                //    isOnlineCustInfoComplete = false;
                //}

                //--------------------------//

                _RM_DocType = "0";
                if (M_DocType.ToList().Count > 0)
                {
                    if (isxMLAir)
                    {
                        _RM_DocType = M_DocType.ToList()[0].Value.Split(new string[] { RMTipoDoc }, StringSplitOptions.RemoveEmptyEntries)[1];
                    }
                    else
                    {
                        _RM_DocType = M_DocType.ToList()[0].Value.Split(new string[] { RMTipoDoc }, StringSplitOptions.RemoveEmptyEntries)[1];
                        _RM_DocType = M_DocType.ToList()[0].Value.Split(new string[] { RMTipoDoc }, StringSplitOptions.RemoveEmptyEntries)[1];

                    }
                    if (_RM_DocType == "0")
                    {
                        DocIssues.Add(2, "");
                        isOnlineCustInfoComplete = false;
                    }
                    else
                    {

                        if (_RM_DocType.Contains("\n"))
                            _RM_DocType = _RM_DocType.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        switch (_RM_DocType.ToUpper())
                        {
                            case "CEDULA":
                                _DocTypeID = 1;
                                break;
                            case "PASAPORTE":
                            case "PASAPORTE NACIONAL": //Solo para Venezuela
                                _DocTypeID = 2;
                                break;
                            case "CEDULA DE EXTRANJERIA":
                                _DocTypeID = 3;
                                break;
                            case "NIT":
                                _DocTypeID = 4;
                                break;
                            case "RIF":
                                _DocTypeID = 5;
                                break;
                            case "TARJETA DE IDENTIDAD":
                                _DocTypeID = 5;
                                break;
                            case "TUTOR O REPRESENTANTE":
                            case "PASAPORTE EXTRANJERO"://Solo para Venezuela
                                _DocTypeID = 6;
                                break;
                            case "NUIP":
                                _DocTypeID = 7;
                                break;
                            case "REGISTRO DE NACIMIENTO":
                                _DocTypeID = 8;
                                break;
                            case "TARJETA DE EXTRANJERIA":
                                _DocTypeID = 9;
                                break;
                            case "TIPO DE DOCUMENTO EXTRANJERO":
                                _DocTypeID = 10;
                                break;
                            case "SIN IDENTIFICACION DEL EXTERIOR O PARA USO DEFINIDO POR LA DIAN":
                                _DocTypeID = 11;
                                break;
                        }
                    }

                    IdentificationTypeExists = Util.IdentficationTypeCustomerExists(_DocTypeID);
                    if (!IdentificationTypeExists)
                    {
                        IssuesMsg += "El tipo de documento del cliente no tiene configurado el codigo DIAN Verifique la configuracion de  los documentos";
                        isOnlineCustInfoComplete = false;
                    }

                    if ((string.IsNullOrEmpty(_RM_DocType)) || (_RM_DocType == "0"))
                    {

                        if (isxMLAir)
                        {
                            //       DocIssues.Add(2, "El " + _TypeRM + " Tipo de Documento viene sin información!");
                            IssuesMsg += "El " + _TypeRM + " Tipo de Documento viene sin información!; ";
                        }
                        else
                        {
                            //          DocIssues.Add(2, "El " + _TypeRM + " Tipo de Documento (RM*TIPODOC/) viene sin información!");
                            IssuesMsg += "El " + _TypeRM + " Tipo de Documento (RM*TIPODOC/) viene sin información!; ";
                        }
                        isOnlineCustInfoComplete = false;
                    }
                }

                _RM_DocNum = "0";
                if (M_DocNum.ToList().Count > 0)
                {
                    _RM_DocNum = M_DocNum.ToList()[0].Value.Split(new string[] { RMNum }, StringSplitOptions.RemoveEmptyEntries)[1];

                    if (_RM_DocNum == "0")
                    {
                        DocIssues.Add(1, "");
                        isOnlineCustInfoComplete = false;
                    }
                    else
                    {
                        if (_RM_DocNum.Contains("\n"))
                            _RM_DocNum = _RM_DocNum.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                    }



                    if (string.IsNullOrEmpty(_RM_DocNum))
                    {
                        DocIssuesOptional.Add(1, "");

                        if (isxMLAir)
                        {
                            IssuesMsg += "El " + _TypeRM + " Número de Documento viene sin información!; ";
                        }
                        else
                        {
                            IssuesMsg += "El " + _TypeRM + " Número de Documento (RM*NUM/) viene sin información!; ";
                        }
                        isOnlineCustInfoComplete = false;
                    }

                }
                else
                {

                    if (isxMLAir)
                    {
                        DocIssuesOptional.Add(29, "El " + _TypeRM + " Número de Documento no se encontró!"); // Optional
                        IssuesMsg += "El " + _TypeRM + " Número de Documento no se encontró!; ";
                    }
                    else
                    {
                        DocIssuesOptional.Add(29, "El " + _TypeRM + " Número de Documento (RM*NUM/) no se encontró!"); // Optional
                        IssuesMsg += "El " + _TypeRM + " Número de Documento (RM*NUM/) no se encontró!; ";
                    }


                    isOnlineCustInfoComplete = false;
                }
                if ((_DocTypeID == 4) || (_DocTypeID == 1))
                {
                    _DigitoVerificacion = Util.CalcularDigitoVerificacion(_RM_DocNum.ToString());
                }

                //------------------------//
                //************************* VALIDA SI EL CLIENTE YA EXISTE EN LA BD *****************************************************
                customerExists = Util.CustomerExists(_RM_DocNum, _RM_DocType);
                //************************* VALIDA SI EL CLIENTE YA EXISTE EN LA BD *****************************************************

                _DestinationId = 0; //Ninguno
                var _DestId = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMDT));

                if (_DestId.ToList().Count > 0)
                {
                    if (int.TryParse(_DestId.ToList()[0].Value.Split(new string[] { RMDT }, StringSplitOptions.RemoveEmptyEntries)[1].ToString().Trim(), out intAuxOut))
                    {
                        _DestinationId = int.Parse(_DestId.ToList()[0].Value.Split(new string[] { RMDT }, StringSplitOptions.RemoveEmptyEntries)[1].Trim());

                        if (CompanyData.Tables[0].AsEnumerable().Where(x => x.Field<Int32>("ID") == DestinationId).ToList().Count == 0)
                        {
                            IssuesMsg += "El Código del Destino: '" + _DestinationId + "' no se encuentra creado en Integra!; ";
                            _DestinationId = 0;
                        }
                    }
                    else
                        _DestinationId = 0;

                    if (_DestinationId == 0)
                    {
                        if (!isWebAir)
                        {
                            DocIssuesOptional.Add(15, "Falta " + _TypeRM + " Código del Destino  o no cumple con el formato correcto"); // Optional
                            IssuesMsg += "Falta " + _TypeRM + " Código del Destino  o no cumple con el formato correcto";
                        }
                    }
                }
                //else if (_DestId.ToList().Count > 1)
                //{
                //    DocIssuesOptional.Add(15, "El remark Código del Destino (RM*DT/) existe mas de una vez. no pudo ser cargado!"); // Optional
                //    IssuesMsg += "El remark Código del Destino (RM*DT/) existe mas de una vez. no pudo ser cargado!; ";
                //}

                //------------------------//

                var _SalesMan = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMVENDEDOR));
                if (_SalesMan.ToList().Count > 0)
                {
                    _EmpSalesmanId = _SalesMan.ToList()[0].Value.Split(new string[] { RMVENDEDOR }, StringSplitOptions.RemoveEmptyEntries)[1];

                    if (_EmpSalesmanId == "0") //Optional
                        DocIssuesOptional.Add(21, "");
                    else
                        _EmpSalesmanId = _EmpSalesmanId.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                    if (string.IsNullOrEmpty(_EmpSalesmanId))
                    {

                        if (isxMLAir)
                        {
                            DocIssuesOptional.Add(21, "El " + _TypeRM + " Vendedor viene sin información!"); // Optional
                            IssuesMsg += "El " + _TypeRM + " Vendedor viene sin información!; ";
                        }
                        else
                        {
                            DocIssuesOptional.Add(21, "El " + _TypeRM + " Vendedor (RM*VENDEDOR/) viene sin información!"); // Optional
                            IssuesMsg += "El " + _TypeRM + " Vendedor (RM*VENDEDOR/) viene sin información!; ";
                        }
                    }
                }

                var _Agent = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTIQUETEADOR));
                if (_Agent.ToList().Count > 0)
                {
                    _AgentId = _Agent.ToList()[0].Value.Split(new string[] { RMTIQUETEADOR }, StringSplitOptions.RemoveEmptyEntries)[1];

                    if (_AgentId == "0") //Optional
                        DocIssuesOptional.Add(21, "");
                    else
                        _AgentId = _AgentId.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                    if (string.IsNullOrEmpty(_AgentId))
                    {

                        if (isxMLAir)
                        {
                            IssuesMsg += "El " + _TypeRM + " Tiqueteador viene sin información!; ";
                        }
                        else
                        {
                            IssuesMsg += "El " + _TypeRM + " Tiqueteador (RM*TIQUETEADOR/) viene sin información!; ";
                        }
                    }
                }

                if (!customerExists)
                {
                    var _Ciudad = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMCIUDAD));
                    if (_Ciudad.ToList().Count > 0)
                    {
                        _CityIATACode = _Ciudad.ToList()[0].Value.Split(new string[] { RMCIUDAD }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_CityIATACode == "0") //Optional
                            DocIssuesOptional.Add(21, "");
                        else
                            _CityIATACode = _CityIATACode.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (string.IsNullOrEmpty(_CityIATACode))
                        {
                            if (isxMLAir)
                            {
                                DocIssuesOptional.Add(38, "El " + _TypeRM + " Ciudad viene sin información!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " Ciudad viene sin información!; ";
                            }
                            else
                            {
                                DocIssuesOptional.Add(38, "El " + _TypeRM + " Ciudad (RM*RMCIUDAD/) viene sin información!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " Ciudad (RM*RMCIUDAD/) viene sin información!; ";
                            }
                        }
                    }
                    else
                    {

                        if (isxMLAir)
                        {

                            IssuesMsg += "El " + _TypeRM + " Ciudad no se encontró!; ";
                        }
                        else
                        {

                            IssuesMsg += "El " + _TypeRM + " Ciudad (RM*CIUDAD/) no se encontró!; ";
                        }


                        isOnlineCustInfoComplete = false;
                    }

                }

                if (!customerExists)
                {


                    //Tipo Regimen
                    var _TipoRegimen = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTIPOREGIMEN));
                    if (_TipoRegimen.ToList().Count > 0)
                    {
                        _Tipo_Regimen = _TipoRegimen.ToList()[0].Value.Split(new string[] { RMTIPOREGIMEN }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_Tipo_Regimen == "0") //Optional
                            _TypeRefID = 0;
                        else
                            _Tipo_Regimen = _Tipo_Regimen.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                        _TypeRefID = Convert.ToInt32(_Tipo_Regimen);

                    }



                    #region RM CONTACTO

                    var _NOMBRES = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMNOMBRES));
                    if (_NOMBRES.ToList().Count >= 1)
                    {
                        _RM_NOMBRES = _NOMBRES.ToList()[0].Value.Split(new string[] { RMNOMBRES }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_NOMBRES.Contains("\n"))
                            _RM_NOMBRES = _RM_NOMBRES.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                    }
                    var _APELLIDOS = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMAPELLIDOS));


                    if (_APELLIDOS.ToList().Count >= 1)
                    {
                        _RM_APELLIDOS = _APELLIDOS.ToList()[0].Value.Split(new string[] { RMAPELLIDOS }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_APELLIDOS.Contains("\n"))
                            _RM_APELLIDOS = _RM_APELLIDOS.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                    }
                    var _CONTACTO = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMCONTACTO));
                    //if (_CONTACTO.ToList().Count >= 1)
                    //{

                    if (_CONTACTO.ToList().Count >= 1)
                    {
                        _RM_CONTACTO = _CONTACTO.ToList()[0].Value.Split(new string[] { RMCONTACTO }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_CONTACTO.Contains("\n"))
                            _RM_CONTACTO = _RM_CONTACTO.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                    }

                    if (string.IsNullOrEmpty(_RM_CONTACTO))
                    {
                        if (_DocTypeID == 4)
                        {
                            _RM_CONTACTO = _RM_NOMBRES;
                        }
                        else
                        {
                            _RM_CONTACTO = _RM_NOMBRES + " " + _RM_APELLIDOS;
                        }
                    }


                    Boolean alkosto = false;
                    if (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto"))
                    {
                        if (ConfigurationManager.AppSettings["alkosto"].ToString().Equals("1"))
                        {
                            alkosto = true;
                        }
                    }

                    if (Util.ValidatePhase2())
                    {
                        if (!Util.ValidateContactAgency(_RM_Branch))
                        {
                            IssuesMsg += "El CONTACTO de la agencia no se encuentra configurado!; ";
                            generateInvoice = false;
                        }
                        if (alkosto)
                        {
                            if (!Util.ValidateContingenciaAgency(_RM_Branch))
                            {
                                IssuesMsg += "La sucursal no tienen asociada una resolucion de contingencia; ";
                                generateInvoice = false;
                            }
                        }
                    }
                    //Fin Contacto
                    #endregion

                    //RESPONSABILIDADES
                    DataSet Responsabilities = Util.GetResponsabilities(1);
                    int _countResp = 0;

                    var _Responsabilidades = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMRESPONSABILIDADES));
                    if (_Responsabilidades.ToList().Count > 0)
                    {
                        _Tipo_Responsabilidades = _Responsabilidades.ToList()[0].Value.Split(new string[] { RMRESPONSABILIDADES }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_Tipo_Responsabilidades == "0") //Optional
                            DocIssuesOptional.Add(38, "");
                        else
                            _Tipo_Responsabilidades = _Tipo_Responsabilidades.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                        _TypeResponsabilities = _Tipo_Responsabilidades.ToString();
                        String[] Resp;

                        if (!String.IsNullOrEmpty(_TypeResponsabilities))
                        {
                            char[] delimiters = new char[] { '*' };
                            Resp = _TypeResponsabilities.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

                            foreach (DataRow dr in Responsabilities.Tables[0].Rows)
                            {
                                for (int i = 0; i < Resp.Length; i++)
                                {
                                    if (dr["Code"].ToString().ToUpper() == Resp[i].ToUpper())
                                    {
                                        _countResp++;
                                        _TypeResponsability += Resp[i].ToUpper() + ";";
                                    }
                                }
                            }
                            if (_countResp == 0)
                            {
                                if (isxMLAir)
                                {
                                    DocIssuesOptional.Add(38, "El " + _TypeRM + " RESPONSABILIDADES viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " Tipo de régimen viene sin información!; ";
                                }
                                else
                                {
                                    DocIssuesOptional.Add(38, "El " + _TypeRM + " Responsabilidades (RM*RESPONSABILIDADES/) viene sin información!"); // Optional
                                    IssuesMsg += "Error: El remark Responsabilidades (RM*RESPONSABILIDADES/) esta vacío y / o con información no valida ";
                                }
                                isOnlineCustInfoComplete = false;
                            }
                        }


                        if (!String.IsNullOrEmpty(_TypeResponsabilities))
                        {

                            char[] delimiters = new char[] { '*', '*' };
                            Resp = _TypeResponsabilities.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);


                            foreach (DataRow dr in Responsabilities.Tables[0].Rows)
                            {
                                for (int i = 0; i < Resp.Length; i++)
                                {
                                    if (dr["Code"].ToString().ToUpper() == Resp[i].ToUpper())
                                    {
                                        _countResp++;
                                        _TypeResponsability += Resp[i].ToUpper() + ";";
                                    }

                                }
                            }
                            if (_countResp == 0)
                            {
                                _TypeResponsability = "A-99";
                            }
                        }
                        else
                        {
                            _TypeResponsability = "A-99";
                        }

                        if (string.IsNullOrEmpty(_Tipo_Responsabilidades) && _DocTypeID == 4)
                        {
                            if (isxMLAir)
                            {
                                DocIssuesOptional.Add(38, "El " + _TypeRM + " RESPONSABILIDADES viene sin información!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " Tipo de régimen viene sin información!; ";
                            }
                            else
                            {
                                DocIssuesOptional.Add(38, "El " + _TypeRM + " Responsabilidades (RM*RESPONSABILIDADES/) viene sin información!"); // Optional
                                IssuesMsg += "Error: El remark Responsabilidades (RM*RESPONSABILIDADES/) esta vacío y / o con información no valida ";
                            }
                            isOnlineCustInfoComplete = false;

                        }
                    }
                    else
                    {
                        _TypeResponsability = "A-99";

                    }
                    //Fin RESPONSABILIDADES
                    //OBLIGACIONES
                    DataSet Obligations = Util.GetResponsabilities(2);
                    _countResp = 0;

                    var _Obligaciones = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMOBLIGACIONES));
                    if (_Obligaciones.ToList().Count > 0)
                    {
                        _Tipo_Obligaciones = _Obligaciones.ToList()[0].Value.Split(new string[] { RMOBLIGACIONES }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_Tipo_Obligaciones == "0") //Optional
                            DocIssuesOptional.Add(39, "");
                        else
                            _Tipo_Obligaciones = _Tipo_Obligaciones.Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                        _TypeObligations = _Tipo_Obligaciones.ToString();
                        String[] Obli;

                        if (!String.IsNullOrEmpty(_TypeObligations))
                        {
                            char[] delimiters = new char[] { '*', '*' };
                            Obli = _TypeObligations.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

                            foreach (DataRow dr in Obligations.Tables[0].Rows)
                            {
                                for (int i = 0; i < Obli.Length; i++)
                                {
                                    if (dr["Code"].ToString().ToUpper() == Obli[i].ToUpper())
                                    {
                                        _countResp++;
                                        _TypeObligation += Obli[i].ToUpper() + ";";
                                    }
                                }
                            }

                        }


                        if (!String.IsNullOrEmpty(_TypeObligations))
                        {
                            char[] delimiters = new char[] { '*', '*' };
                            Obli = _TypeObligations.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);


                            foreach (DataRow dr in Obligations.Tables[0].Rows)
                            {
                                for (int i = 0; i < Obli.Length; i++)
                                {
                                    if (dr["Code"].ToString().ToUpper() == Obli[i].ToUpper())
                                    {
                                        _countResp++;
                                        _TypeObligation += Obli[i].ToUpper() + ";";
                                    }

                                }
                            }
                            if (_countResp == 0)
                            {
                                _TypeObligation = "O-99";
                            }
                        }
                        else
                        {
                            _TypeObligation = "O-99";
                        }

                    }
                    else
                    {
                        _TypeObligation = "O-99";

                    }
                    //Fin OBLIGACIONES

                    var _Naturaleza_ = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMNATULAREZA));
                    if (_Naturaleza_.ToList().Count > 0)
                    {
                        _Naturaleza = _Naturaleza_.ToList()[0].Value.Split(new string[] { RMNATULAREZA }, StringSplitOptions.RemoveEmptyEntries)[1];

                        _Naturaleza = _Naturaleza.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if ((string.IsNullOrEmpty(_Naturaleza)) && (_DocTypeID == 1))
                        {
                            _Naturaleza = "Natural";
                        }
                        else
                        {
                            if ((string.IsNullOrEmpty(_Naturaleza)) && (_DocTypeID == 4))
                            {
                                _Naturaleza = "Jurídica";
                            }
                            else
                            {
                                if (_Naturaleza == "1" || _Naturaleza == "Person")
                                {
                                    _Naturaleza = "Natural";
                                }
                                else
                                {
                                    if (_Naturaleza == "2" || _Naturaleza == "Company")
                                    {

                                        _Naturaleza = "Jurídica";
                                    }

                                    else
                                    {
                                        _Naturaleza = "Natural";
                                    }
                                }

                            }
                        }
                    }
                    else
                    {
                        if (_DocTypeID == 1)
                        {
                            _Naturaleza = "Natural";
                        }
                        else
                        {
                            if (_DocTypeID == 4)
                            {
                                _Naturaleza = "Jurídica";
                            }
                        }
                    }
                    if (_DocTypeID == 1)
                    {
                        if ((_RM_DocNum.Length < 5) || (_RM_DocNum.Length > 10))
                        {
                            if (isxMLAir)
                            {
                                IssuesMsg += "El " + _TypeRM + " Número de Documento no tiene una longitud valida para el sistema, para Cedula debe ser entre 5 y 10 numeros; ";
                            }
                            else
                            {
                                IssuesMsg += "El " + _TypeRM + " Número de Documento (RM*NUM/) no tiene una longitud valida para el sistema, para Cedula debe ser entre 5 y 10 numeros; ";
                            }
                            isOnlineCustInfoComplete = false;
                        }

                    }

                    if (_DocTypeID == 4)
                    {
                        if (_RM_DocNum.Length != 9 && _Naturaleza.Equals("Jurídica"))
                        {
                            if (isxMLAir)
                            {
                                IssuesMsg += "El " + _TypeRM + " Número de Documento no tiene una longitud valida para el sistema, para NIT debe ser de 9 numeros; ";
                            }
                            else
                            {
                                IssuesMsg += "El " + _TypeRM + " Número de Documento (RM*NUM/) no tiene una longitud valida para el sistema, para NIT debe ser de 9 numeros; ";
                            }
                            isOnlineCustInfoComplete = false;
                        }
                        else
                        {

                            if (((_RM_DocNum.Length < 5) || (_RM_DocNum.Length > 10)) && _Naturaleza.Equals("Natural"))
                            {
                                if (isxMLAir)
                                {
                                    IssuesMsg += "El " + _TypeRM + " Número de Documento no tiene una longitud valida para el sistema, para NIT - Persona Natural debe ser entre 5 y 10 numeros; ";
                                }
                                else
                                {
                                    IssuesMsg += "El " + _TypeRM + " Número de Documento (RM*NUM/) no tiene una longitud valida para el sistema, para NIT - Persona Natural debe ser entre 5  y 10 numeros; ";
                                }
                                isOnlineCustInfoComplete = false;
                            }
                        }
                    }


                }

                var _Obs = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMOB));
                foreach (var itemObs in _Obs)
                {
                    _Observation += itemObs.Value.Split(new string[] { RMOB }, StringSplitOptions.RemoveEmptyEntries).Length > 1 ? itemObs.Value.Split(new string[] { RMOB }, StringSplitOptions.RemoveEmptyEntries)[1] : string.Empty;
                }

                if (string.IsNullOrEmpty(_Obs.ToString()) || string.IsNullOrEmpty(_Observation)) //Optional
                    DocIssuesOptional.Add(18, "");
                else
                    _Observation = _Observation.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                //------------------------//
                var _ST = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTV));
                if (_ST.ToList().Count > 0)
                {
                    if (int.TryParse(_ST.ToList()[0].Value.Split(new string[] { RMTV }, StringSplitOptions.RemoveEmptyEntries)[1].ToString().Trim(), out intAuxOut))
                    {
                        _SalesTypeId = int.Parse(_ST.ToList()[0].Value.Split(new string[] { RMTV }, StringSplitOptions.RemoveEmptyEntries)[1].Trim());

                        if (CompanyData.Tables[1].AsEnumerable().Where(x => x.Field<Int32>("ID") == _SalesTypeId).ToList().Count == 0)
                        {
                            IssuesMsg += "El Código del Tipo de Venta: '" + _SalesTypeId + "' no se encuentra creado en Integra!; ";
                            _SalesTypeId = 0;
                        }
                    }
                    else
                        _SalesTypeId = 0;

                    if (_SalesTypeId == 0)
                    {
                        if (!isWebAir)
                        {
                            DocIssuesOptional.Add(14, "Falta " + _TypeRM + " Código del Tipo de Venta o no cumple con el formato correcto");
                            IssuesMsg += "Falta " + _TypeRM + " Código del Tipo de Venta o no cumple con el formato correcto ";
                        }
                    }
                }

                #region Special
                var _CC = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Elements("RemarkText").Where(s => s.Value.Trim().StartsWith(RMCC));
                if (_CC.ToList().Count > 0)
                {
                    _CostCenter = _CC.ToList()[0].Value.Split(new string[] { RMCC }, StringSplitOptions.RemoveEmptyEntries)[0];

                    if (_CostCenter == "0")
                    {
                        DocIssuesSpecial.Add(4, "Falta " + _TypeRM + " Centro de Costo o no cumple con el formato correcto");
                        IssuesMsg += "Falta " + _TypeRM + " Centro de Costo o no cumple con el formato correcto";
                    }
                    else
                        _CostCenter = _CostCenter.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                    if (string.IsNullOrEmpty(_CostCenter))
                    {


                        if (isxMLAir)
                        {
                            DocIssuesSpecial.Add(4, "El " + _TypeRM + " Centro de Costo viene sin información!"); // Optional
                            IssuesMsg += "El " + _TypeRM + " Centro de Costo viene sin información!; ";
                        }
                        else
                        {
                            DocIssuesSpecial.Add(4, "El " + _TypeRM + " Centro de Costo (RM*CC/) viene sin información!"); // Optional
                            IssuesMsg += "El " + _TypeRM + " Centro de Costo (RM*CC/) viene sin información!; ";
                        }
                    }
                }


                var _RV = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMRV));
                if (_RV.ToList().Count > 0)
                {
                    _TR = _RV.ToList()[0].Value.Split(new string[] { RMRV }, StringSplitOptions.RemoveEmptyEntries)[1];

                    if (_TR == "0")
                    {
                        DocIssuesSpecial.Add(7, "Falta " + _TypeRM + " Razón de Viaje o no cumple con el formato correcto");
                        IssuesMsg += "Falta " + _TypeRM + " Razón de Viaje o no cumple con el formato correcto";
                    }
                    else
                        _TR = _TR.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                    if (string.IsNullOrEmpty(_TR))
                    {

                        if (isxMLAir)
                        {
                            DocIssuesSpecial.Add(7, "El " + _TypeRM + " Razón de Viaje viene sin información!"); // Optional
                            IssuesMsg += "El " + _TypeRM + " Razón de Viaje viene sin información!; ";
                        }
                        else
                        {
                            DocIssuesSpecial.Add(7, "El " + _TypeRM + " Razón de Viaje (RM*RV/) viene sin información!"); // Optional
                            IssuesMsg += "El " + _TypeRM + " Razón de Viaje (RM*RV/) viene sin información!; ";
                        }
                    }
                }
                //else if (_RV.ToList().Count > 1)
                //{
                //    DocIssuesSpecial.Add(7, "El remark Razón de Viaje (RM*RV/) existe mas de una vez. no pudo ser cargado!"); // Optional
                //    IssuesMsg += "El remark Razón de Viaje (RM*RV/) existe mas de una vez. no pudo ser cargado!; ";
                //}
                //---------------------------//

                var _ServiceO = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMOS));
                if (_ServiceO.ToList().Count > 0)
                {
                    _ServiceOrder = _ServiceO.ToList()[0].Value.Split(new string[] { RMOS }, StringSplitOptions.RemoveEmptyEntries)[1];

                    if (_ServiceOrder == "0")
                    {
                        DocIssuesSpecial.Add(6, "Falta " + _TypeRM + " Orden de servicio o no cumple con el formato correcto");
                        IssuesMsg += "Falta " + _TypeRM + " Orden de servicio o no cumple con el formato correcto";

                    }
                    else
                    {
                        if (_ServiceOrder.Contains("\n"))
                            _ServiceOrder = _ServiceOrder.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (String.IsNullOrEmpty(_ServiceOrder))
                        {
                            DocIssuesSpecial.Add(6, "Falta " + _TypeRM + " Orden de servicio o no cumple con el formato correcto");
                            IssuesMsg += "Falta " + _TypeRM + " Orden de servicio o no cumple con el formato correcto";
                        }

                    }
                }
                //else if (_ServiceO.ToList().Count > 1)
                //{
                //    DocIssuesSpecial.Add(6, "El remark Orden de servicio (RM*OS/) existe mas de una vez. no pudo ser cargado!"); // Optional
                //    IssuesMsg += "El remark Orden de servicio (RM*OS/) existe mas de una vez. no pudo ser cargado!; ";
                //}
                //------------------------//

                var _IDEMP = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMID));
                if (_IDEMP.ToList().Count > 0)
                {
                    _IdEmployees = _IDEMP.ToList()[0].Value.Split(new string[] { RMID }, StringSplitOptions.RemoveEmptyEntries)[1];

                    if (_IdEmployees == "0")
                    {
                        DocIssuesOptional.Add(5, "Falta " + _TypeRM + " ID de empleados o no cumple con el formato correcto");
                        IssuesMsg += "Falta " + _TypeRM + " ID de empleados o no cumple con el formato correcto";
                    }
                    else
                        _IdEmployees = _IdEmployees.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                    if (string.IsNullOrEmpty(_IdEmployees))
                    {
                        if (isxMLAir)
                        {
                            DocIssuesOptional.Add(5, "El " + _TypeRM + " ID de empleados viene sin información!"); // Optional
                            IssuesMsg += "El " + _TypeRM + " ID de empleados viene sin información!!; ";
                        }
                        else
                        {
                            DocIssuesOptional.Add(5, "El " + _TypeRM + " ID de empleados (RM*ID/) viene sin información!"); // Optional
                            IssuesMsg += "El " + _TypeRM + " ID de empleados (RM*ID/) viene sin información!!; ";
                        }
                    }
                }
                //else if (_IDEMP.ToList().Count > 1)
                //{
                //    DocIssuesOptional.Add(5, "El remark ID de empleados (RM*ID/) existe mas de una vez. no pudo ser cargado!"); // Optional
                //    IssuesMsg += "El remark ID de empleados (RM*ID/) existe mas de una vez. no pudo ser cargado!; ";
                //}
                //------------------------//

                var _TRef = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTR));
                if (_TRef.ToList().Count > 0)
                {
                    //CJAramillo 04/09/2019 - Round to 2 decimals
                    if (decimal.TryParse(_TRef.ToList()[0].Value.Split(new string[] { RMTR }, StringSplitOptions.RemoveEmptyEntries)[1].ToString().Trim(), out decAuxOut))
                        _RM_ReferenceValue = Decimal.Round(decimal.Parse(_TRef.ToList()[0].Value.Split(new string[] { RMTR }, StringSplitOptions.RemoveEmptyEntries)[1].Trim()), 2);
                    else
                        _RM_ReferenceValue = 0;

                }
                //else if (_TRef.ToList().Count > 1)
                //{
                //    DocIssuesOptional.Add(11, "El remark Tarifa de referencia (RM*TR/) existe mas de una vez. no pudo ser cargado!"); // Optional
                //    IssuesMsg += "El remark Tarifa de referencia (RM*TR/) existe mas de una vez. no pudo ser cargado!";
                //}

                //------------------------//


                //Validar y almacenar los Remarks parametrizados
                //Omar Rojas
                //01/08/2019
                List<RemarksFile> objRemarks = new List<RemarksFile>();

                RemarksFile objR;
                var list = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").ToList();
                for (int i = 0; i <= list.Count - 1; i++)
                {
                    if (list[i].Value.Contains("RM*"))
                    {
                        objR = new RemarksFile();
                        objR.RemarkText = "RM*" + list[i].Value.Split(new string[] { "RM*" }, StringSplitOptions.RemoveEmptyEntries)[1].Split(new string[] { "\n" }, StringSplitOptions.None)[0].Split(new string[] { "/" }, StringSplitOptions.None)[0];
                        if (list[i].Value.Split(new string[] { "RM*" }, StringSplitOptions.RemoveEmptyEntries)[1].Split(new string[] { "\n" }, StringSplitOptions.None)[0].ToString().Contains("/"))
                            objR.Remarkvalue = list[i].Value.Split(new string[] { "RM*" }, StringSplitOptions.RemoveEmptyEntries)[1].Split(new string[] { "\n" }, StringSplitOptions.None)[0].Split(new string[] { "/" }, StringSplitOptions.None)[1];
                        else
                            objR.Remarkvalue = list[i].Value.Split(new string[] { "RM*" }, StringSplitOptions.RemoveEmptyEntries)[1].Split(new string[] { "\n" }, StringSplitOptions.None)[0];
                        objRemarks.Add(objR);
                    }
                }


                DataSet dsRemarks = new DataSet();
                dsRemarks = Util.LoadRemarks();

                RemarksFileSaves = new List<RemarksFileSave>();
                foreach (DataRow dr in dsRemarks.Tables[0].Rows)
                {
                    foreach (RemarksFile rm in objRemarks)
                    {
                        if (dr["Remark"].ToString().Split('/')[0] == rm.RemarkText)
                        {

                            int idremark = Convert.ToInt32(dr["Código"]);
                            RemarksFileSave objRFS = new RemarksFileSave();
                            objRFS.Fileid = 0;
                            objRFS.Remarkid = idremark;
                            objRFS.RemarkText = rm.Remarkvalue;
                            RemarksFileSaves.Add(objRFS);
                            //Util.SaveRemark(idremark, FileId, rm.Remarkvalue);
                        }
                    }
                }
                //TC Propia
                var _TCPropia = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTCP));
                if (_TCPropia.ToList().Count > 0)
                {

                    _HTC_Owner = true;
                    //if(Util.LoadRemarks)
                }
                else
                {
                    _HTC_Owner = false;
                }
                //TC Propia


                //Forma de Pago TA FPTA
                //TC-AX-1234-6789-7654
                //CASH 
                if (!_HTC_Owner)
                {
                    var _FPTA = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMFPTA));
                    if (_FPTA.ToList().Count > 0)
                    {
                        _FpTa = _FPTA.ToList()[0].Value.Split(new string[] { RMFPTA }, StringSplitOptions.RemoveEmptyEntries)[1];


                        _FpTa = _FpTa.Split(new string[] { "/" }, StringSplitOptions.None)[1].Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (_FpTa == "CASH")
                            _FpTaM = 1;
                        else
                        {
                            string[] fpTC = _FpTa.Split(new string[] { "-" }, StringSplitOptions.None);
                            if (fpTC.Count() == 5)
                            {
                                _FPFranchise = fpTC[1];
                                _FPTCnumber = fpTC[2];
                                _FPVoucher = fpTC[3];
                                _FPAuth = fpTC[4];
                                _FpTaM = 2;
                            }
                            else
                            {
                                _FpTaM = 0;
                            }
                        }
                    }
                    else
                    {
                        _FpTaM = 0;
                    }


                }
                //Forma de Pago TA FPTA


                //Forma de Pago TA FPTA
                //TC-AX-1234-6789-7654
                //CASH 
                if (!_HTC_Owner)
                {
                    var _FPTA = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMFPTA));
                    if (_FPTA.ToList().Count > 0)
                    {
                        _FpTa = _FPTA.ToList()[0].Value.Split(new string[] { RMFPTA }, StringSplitOptions.RemoveEmptyEntries)[1];


                        _FpTa = _FpTa.Split(new string[] { "/" }, StringSplitOptions.None)[1].Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (_FpTa == "CASH")
                            _FpTaM = 1;
                        else
                        {
                            string[] fpTC = _FpTa.Split(new string[] { "-" }, StringSplitOptions.None);
                            if (fpTC.Count() == 5)
                            {
                                _FPFranchise = fpTC[1];
                                _FPTCnumber = fpTC[2];
                                _FPVoucher = fpTC[3];
                                _FPAuth = fpTC[4];
                                _FpTaM = 2;
                            }
                            else
                            {
                                _FpTaM = 0;
                            }
                        }
                    }
                    else
                    {
                        _FpTaM = 0;
                    }


                }
                //Forma de Pago TA FPTA




                if (isWebAir)
                {

                    var _NOMBRES = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMNOMBRES));
                    if (_NOMBRES.ToList().Count >= 1)
                    {
                        _RM_NOMBRES = _NOMBRES.ToList()[0].Value.Split(new string[] { RMNOMBRES }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_NOMBRES.Contains("\n"))
                            _RM_NOMBRES = _RM_NOMBRES.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (string.IsNullOrEmpty(_RM_NOMBRES))
                        {
                            if (!customerExists)
                            {
                                if (isxMLAir)
                                {
                                    DocIssuesOptional.Add(26, "El " + _TypeRM + " NOMBRE del Cliente viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " NOMBRE del Cliente viene sin información!; ";
                                }
                                else
                                {
                                    DocIssuesOptional.Add(26, "El " + _TypeRM + " NOMBRE del Cliente (RM*NOMBRES/) viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " NOMBRES del Cliente (RM*NOMBRES/) viene sin información!; ";
                                }

                                isOnlineCustInfoComplete = false;
                            }
                        }
                    }
                    //else if (_NOMBRES.ToList().Count > 1)
                    //{
                    //    DocIssuesOptional.Add(26, "El remark NOMBRES del Cliente (RM*NOMBRES/) existe mas de una vez. no pudo ser cargado!"); // Optional
                    //    IssuesMsg += "El remark NOMBRES del Cliente (RM*NOMBRES/) existe mas de una vez. no pudo ser cargado!; ";
                    //    isOnlineCustInfoComplete = false;
                    //}
                    else if (_NOMBRES.ToList().Count < 1)
                    {
                        if (!customerExists)
                        {
                            if (isxMLAir)
                            {
                                DocIssuesOptional.Add(26, "El " + _TypeRM + " NOMBRE del Cliente no se encontró!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " NOMBRE del Cliente no se encontró!; ";
                            }
                            else
                            {
                                DocIssuesOptional.Add(26, "El " + _TypeRM + " NOMBRES del Cliente (RM*NOMBRES/) no se encontró!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " NOMBRES del Cliente (RM*NOMBRES/) no se encontró!; ";
                            }
                            isOnlineCustInfoComplete = false;
                        }
                    }
                    //------------------------//

                    var _APELLIDOS = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMAPELLIDOS));


                    if (_APELLIDOS.ToList().Count >= 1)
                    {
                        _RM_APELLIDOS = _APELLIDOS.ToList()[0].Value.Split(new string[] { RMAPELLIDOS }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_APELLIDOS.Contains("\n"))
                            _RM_APELLIDOS = _RM_APELLIDOS.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (string.IsNullOrEmpty(_RM_APELLIDOS))
                        {
                            if (!customerExists)
                            {
                                if (isxMLAir)
                                {
                                    DocIssuesOptional.Add(27, "El " + _TypeRM + " APELLIDO del Cliente viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " APELLIDO del Cliente viene sin información!; ";
                                }
                                else
                                {
                                    DocIssuesOptional.Add(27, "El " + _TypeRM + " APELLIDOS del Cliente (RM*APELLIDOS/) viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " APELLIDOS del Cliente (RM*APELLIDOS/) viene sin información!; ";
                                }
                                isOnlineCustInfoComplete = false;
                            }
                        }
                    }



                    else if (_APELLIDOS.ToList().Count < 1)
                    {
                        if (!customerExists)
                        {

                            if (isxMLAir)
                            {
                                DocIssuesOptional.Add(27, "El " + _TypeRM + " APELLIDO del Cliente no se encontró!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " APELLIDO del Cliente no se encontró!; ";
                            }
                            else
                            {
                                DocIssuesOptional.Add(27, "El " + _TypeRM + " APELLIDOS del Cliente (RM*APELLIDOS/) no se encontró!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " APELLIDOS del Cliente (RM*APELLIDOS/) no se encontró!; ";
                            }
                            isOnlineCustInfoComplete = false;
                        }
                    }
                    //------------------------//
                    var _TIPOREGIMEN = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTIPOREGIMEN));
                    if (_TIPOREGIMEN.ToList().Count >= 1)
                    {
                        _RM_REGIMEN = _TIPOREGIMEN.ToList()[0].Value.Split(new string[] { RMTIPOREGIMEN }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_REGIMEN.Contains("\n"))
                            _RM_REGIMEN = _RM_REGIMEN.Split(new string[] { "\n" }, StringSplitOptions.None)[0];


                    }

                    var _TEL = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTEL));
                    if (_TEL.ToList().Count >= 1)
                    {
                        _RM_TEL = _TEL.ToList()[0].Value.Split(new string[] { RMTEL }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_TEL.Contains("\n"))
                            _RM_TEL = _RM_TEL.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (string.IsNullOrEmpty(_RM_TEL))
                        {

                        }
                    }

                    else if (_TEL.ToList().Count < 1)
                    {
                        if (!customerExists)
                        {

                            if (isxMLAir)
                            {
                                //  DocIssuesOptional.Add(28, "El " + _TypeRM + " TELEFONO del Cliente no se encontró!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " TELEFONO del Cliente no se encontró!; ";
                            }
                            else
                            {
                                //   DocIssuesOptional.Add(28, "El " + _TypeRM + " TELEFONO del Cliente (RM*TEL/) no se encontró!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " TELEFONO del Cliente (RM*TEL/) no se encontró!; "; ;
                            }
                        }
                    }
                    //------------------------//

                    var _NUMCEL = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMNUMCEL));
                    if (_NUMCEL.ToList().Count >= 1)
                    {
                        _RM_NUMCEL = _NUMCEL.ToList()[0].Value.Split(new string[] { RMNUMCEL }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_NUMCEL.Contains("\n"))
                            _RM_NUMCEL = _RM_NUMCEL.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (string.IsNullOrEmpty(_RM_NUMCEL))
                        {
                            if (!customerExists)
                            {

                                if (isxMLAir)
                                {
                                    //     DocIssuesOptional.Add(30, "El " + _TypeRM + " CELULAR del Cliente  viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " CELULAR del Cliente viene sin información!; ";
                                }
                                else
                                {
                                    //        DocIssuesOptional.Add(30, "El " + _TypeRM + " CELULAR del Cliente (RM*NUMCEL/) viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " CELULAR del Cliente (RM*NUMCEL/) viene sin información!; ";
                                }
                            }
                        }
                    }

                    //else if (_NUMCEL.ToList().Count > 1)
                    //{
                    //    DocIssuesOptional.Add(30, "El remark CELULAR del Cliente (RM*NUMCEL/) existe mas de una vez. no pudo ser cargado!"); // Optional
                    //    IssuesMsg += "El remark CELULAR del Cliente (RM*NUMCEL/) existe mas de una vez. no pudo ser cargado!; ";
                    //}

                    if (_TEL.ToList().Count < 1 && _NUMCEL.ToList().Count < 1)
                    {
                        if (!customerExists)
                        {
                            isOnlineCustInfoComplete = false;
                        }
                    }

                    //------------------------//

                    var _DIR = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMDIR));
                    if (_DIR.ToList().Count >= 1)
                    {
                        _RM_DIR = _DIR.ToList()[0].Value.Split(new string[] { RMDIR }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_DIR.Contains("\n"))
                            _RM_DIR = _RM_DIR.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (string.IsNullOrEmpty(_RM_DIR))
                        {
                            if (!customerExists)
                            {

                                if (isxMLAir)
                                {
                                    //      DocIssuesOptional.Add(29, "LA " + _TypeRM + " DIRECCION del Cliente  viene sin información!"); // Optional
                                    IssuesMsg += "LA " + _TypeRM + " DIRECCION del Cliente viene sin información!; ";
                                }
                                else
                                {
                                    //    DocIssuesOptional.Add(29, "El " + _TypeRM + " DIRECCION del Cliente (RM*DIR/) viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " DIRECCION del Cliente (RM*DIR/) viene sin información!; ";
                                }
                                isOnlineCustInfoComplete = false;
                            }
                        }
                    }
                    //else if (_DIR.ToList().Count > 1)
                    //{
                    //    DocIssuesOptional.Add(29, "El remark DIRECCION del Cliente (RM*DIR/) existe mas de una vez. no pudo ser cargado!"); // Optional
                    //    IssuesMsg += "El remark DIRECCION del Cliente (RM*DIR/) existe mas de una vez. no pudo ser cargado!; ";
                    //    isOnlineCustInfoComplete = false;
                    //}
                    else if (_DIR.ToList().Count < 1)
                    {
                        if (!customerExists)
                        {

                            if (isxMLAir)
                            {
                                // DocIssuesOptional.Add(29, "LA " + _TypeRM + " DIRECCION del Cliente no se encontró!"); // Optional
                                IssuesMsg += "LA " + _TypeRM + " DIRECCION del Cliente  no se encontró!; ";
                            }
                            else
                            {
                                // DocIssuesOptional.Add(29, "El " + _TypeRM + " DIRECCION del Cliente (RM*DIR/) no se encontró!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " DIRECCION del Cliente (RM*DIR/) no se encontró!; ";
                            }
                            isOnlineCustInfoComplete = false;
                        }
                    }

                    //------------------------//
                    // if (!isxMLAir)
                    /// {
                    var _MAIL = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMMAIL));
                    if (_MAIL.ToList().Count >= 1)
                    {
                        _RM_MAIL = _MAIL.ToList()[0].Value.Split(new string[] { RMMAIL }, StringSplitOptions.RemoveEmptyEntries)[1];

                        if (_RM_MAIL.Contains("\n"))
                            _RM_MAIL = _RM_MAIL.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                        if (string.IsNullOrEmpty(_RM_MAIL))
                        {
                            if (!customerExists)
                            {

                                if (isxMLAir)
                                {
                                    DocIssuesOptional.Add(31, "El " + _TypeRM + " MAIL del Cliente viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " MAIL del Cliente viene sin información!; ";
                                }
                                else
                                {
                                    DocIssuesOptional.Add(31, "El " + _TypeRM + " MAIL del Cliente (RM*MAIL/) viene sin información!"); // Optional
                                    IssuesMsg += "El " + _TypeRM + " MAIL del Cliente (RM*MAIL/) viene sin información!; ";
                                }
                                isOnlineCustInfoComplete = false;
                            }
                        }
                        if (!isxMLAir)
                        { //(Activar para sprint netactica) 
                            if (!Util.IsEmail(_RM_MAIL))
                            {
                                IssuesMsg += "El " + _TypeRM + " MAIL del Cliente no cumple con un formato de correo electronico valido; ";
                                isOnlineCustInfoComplete = false;
                            }
                        }
                    }

                    else if (_MAIL.ToList().Count < 1)
                    {
                        if (!customerExists)
                        {

                            if (isxMLAir)
                            {
                                DocIssuesOptional.Add(31, "El " + _TypeRM + " MAIL del Cliente no se encontró!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " MAIL del Cliente no se encontró!; ";
                            }
                            else
                            {
                                DocIssuesOptional.Add(31, "El " + _TypeRM + " MAIL del Cliente (RM*MAIL/) no se encontró!"); // Optional
                                IssuesMsg += "El " + _TypeRM + " MAIL del Cliente (RM*MAIL/) no se encontró!; ";
                            }
                            isOnlineCustInfoComplete = false;
                        }
                    }
                    //------------------------//
                    if (!isxMLAir)  //(Activar para sprint netactica) 
                    {
                        var _MAIL2 = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMMAILALT));
                        if (_MAIL2.ToList().Count >= 1)
                        {
                            _RM_MAIL2 = _MAIL2.ToList()[0].Value.Split(new string[] { RMMAILALT }, StringSplitOptions.RemoveEmptyEntries)[1];

                            if (_RM_MAIL2.Contains("\n"))
                                _RM_MAIL2 = _RM_MAIL2.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                            if (string.IsNullOrEmpty(_RM_MAIL2))
                            {
                                if (!customerExists)
                                {
                                    _RM_MAIL2 = _RM_MAIL;
                                }
                            }

                            if (!Util.IsEmail(_RM_MAIL2))
                            {
                                IssuesMsg += "El " + _TypeRM + " MAIL Alterno del Cliente no cumple con un formato de correo electronico valido; ";
                                isOnlineCustInfoComplete = false;
                            }
                        }


                        else if (_MAIL2.ToList().Count < 1)
                        {
                            if (!customerExists)
                            {

                                _RM_MAIL2 = _RM_MAIL;
                            }
                        }
                    }









                    if (!isxMLAir)  //(Activar para sprint netactica) 
                    {
                        var _FE = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMFE));
                        if (_FE.ToList().Count >= 1)
                        {
                            _RM_FE = _FE.ToList()[0].Value.Split(new string[] { RMFE }, StringSplitOptions.RemoveEmptyEntries)[1];

                            if (_RM_FE.Contains("\n"))
                                _RM_FE = _RM_FE.Split(new string[] { "\n" }, StringSplitOptions.None)[0];

                            if (string.IsNullOrEmpty(_RM_FE))
                            {
                                if (!customerExists)
                                {

                                    if (isxMLAir)
                                    {
                                        DocIssuesOptional.Add(31, "El " + _TypeRM + " FE  del Cliente viene sin información!"); // Optional
                                        IssuesMsg += "El " + _TypeRM + " FE del Cliente viene sin información!; ";
                                    }
                                    else
                                    {
                                        DocIssuesOptional.Add(31, "El " + _TypeRM + " FE  del Cliente (RM*FE/) viene sin información!"); // Optional
                                        IssuesMsg += "El " + _TypeRM + " FE del Cliente (RM*EB/) viene sin información!; ";
                                    }
                                    isOnlineCustInfoComplete = false;
                                }
                            }

                            _ElectronicBillingCust = 0;
                            switch (_RM_FE.ToUpper())
                            {
                                case "NINGUNO":
                                    _ElectronicBillingCust = 0;
                                    break;
                                case "OBLIGADO":
                                    _ElectronicBillingCust = 1;
                                    break;
                                case "VOLUNTARIO": //Solo para Venezuela
                                    _ElectronicBillingCust = 2;
                                    break;
                                default:
                                    _ElectronicBillingCust = 0;
                                    break;
                            }
                        }


                        else if (_FE.ToList().Count < 1)
                        {
                            if (!customerExists)
                            {

                                _ElectronicBillingCust = 0;
                            }
                        }
                    }

                    var _TA = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMTA));
                    if (_TA.ToList().Count >= 1)
                    {
                        //CJAramillo 04/09/2019 - Round to 2 decimals
                        if (decimal.TryParse(_TA.ToList()[0].Value.Split(new string[] { RMTA }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), out decAuxOut))
                            _RM_TA = Decimal.Round(decimal.Parse(_TA.ToList()[0].Value.Split(new string[] { RMTA }, StringSplitOptions.RemoveEmptyEntries)[1].Trim()), 2);
                        else
                            _RM_TA = 0;

                        //if (_RM_TA == 0)
                        //{
                        //    DocIssuesOptional.Add(32, "TA En cero(0)!"); // Optional
                        //    IssuesMsg += "TA En cero(0)!; ";
                        //}
                    }


                    var _FSC = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMFSC));
                    if (_FSC.ToList().Count >= 1)
                    {
                        if (decimal.TryParse(_FSC.ToList()[0].Value.Split(new string[] { RMFSC }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), out decAuxOut))
                            _RM_FSC = Decimal.Round(decimal.Parse(_FSC.ToList()[0].Value.Split(new string[] { RMFSC }, StringSplitOptions.RemoveEmptyEntries)[1].Trim()), 2);
                        else
                            _RM_FSC = 0;
                    }









                    //AGREGAR DESCUENTOS A ARCHIVOS AIR AMADEUS EN CASO DE QUE VENGA EL REMAKE RM*DESCUENTO/VALOR EN EL ARCHIVO Y EN UTILITIES LINEA 2895

                    var _DESCUENTOAIR = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMDESCUENTOAIR));

                    if (_DESCUENTOAIR.ToList().Count >= 1)
                    {
                        _RM_DESCUENTO = ObtenerValor(_DESCUENTOAIR.ToList()[0].Value.Split(new string[] { RMDESCUENTOAIR }, StringSplitOptions.RemoveEmptyEntries)[1].Trim());
                    }



                    var _IVATA = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMIVATA));
                    if (_IVATA.ToList().Count >= 1)
                    {
                        //CJAramillo 04/09/2019 - Round to 2 decimals
                        if (decimal.TryParse(_IVATA.ToList()[0].Value.Split(new string[] { RMIVATA }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), out decAuxOut))
                            _RM_IVATA = Decimal.Round(decimal.Parse(_IVATA.ToList()[0].Value.Split(new string[] { RMIVATA }, StringSplitOptions.RemoveEmptyEntries)[1].Trim()), 2);
                        else
                            _RM_IVATA = 0;

                        //if (_RM_IVATA == 0)
                        //{
                        //    DocIssuesOptional.Add(33, "IVA TA En cero(0)!"); // Optional
                        //    IssuesMsg += "IVA TA En cero(0)!; ";
                        //}
                    }



                    var _IVAFSC = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMIVAFSC));
                    if (_IVAFSC.ToList().Count >= 1)
                    {
                        if (decimal.TryParse(_IVAFSC.ToList()[0].Value.Split(new string[] { RMIVAFSC }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), out decAuxOut))
                            _RM_IVAFSC = Decimal.Round(decimal.Parse(_IVAFSC.ToList()[0].Value.Split(new string[] { RMIVAFSC }, StringSplitOptions.RemoveEmptyEntries)[1].Trim()), 2);
                        else
                            _RM_IVAFSC = 0;
                    }


                    //else if (_IVATA.ToList().Count > 1)
                    //{
                    //    DocIssuesOptional.Add(33, "El remark IVA TA Especial (RM*IVATA/) existe mas de una vez. no pudo ser cargado!"); // Optional
                    //    IssuesMsg += "El remark IVA TA Especial (RM*IVATA/) existe mas de una vez. no pudo ser cargado!; ";
                    //}
                    //------------------------//

                    var _FEE = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMFEE));
                    if (_FEE.ToList().Count >= 1)
                    {
                        //CJAramillo 04/09/2019 - Round to 2 decimals
                        if (decimal.TryParse(_FEE.ToList()[0].Value.Split(new string[] { RMFEE }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), out decAuxOut))
                            _RM_FEE = Decimal.Round(decimal.Parse(_FEE.ToList()[0].Value.Split(new string[] { RMFEE }, StringSplitOptions.RemoveEmptyEntries)[1].Trim()), 2);
                        else
                            _RM_FEE = 0;

                        //if (_RM_FEE == 0)
                        //{
                        //    DocIssuesOptional.Add(34, "FEE En cero(0)!"); // Optional
                        //    IssuesMsg += "FEE En cero(0)!; ";
                        //}
                    }
                    var _IVAFEE = XMLFile.Root.Descendants("Passengers").Descendants("Passenger").Descendants("Remarks").Descendants("Remark").Where(s => s.Value.Contains(RMIVAFEE));
                    if (_IVAFEE.ToList().Count >= 1)
                    {
                        //CJAramillo 04/09/2019 - Round to 2 decimals
                        if (decimal.TryParse(_IVAFEE.ToList()[0].Value.Split(new string[] { RMIVAFEE }, StringSplitOptions.RemoveEmptyEntries)[1].Trim(), out decAuxOut))
                            _RM_IVAFEE = Decimal.Round(decimal.Parse(_IVAFEE.ToList()[0].Value.Split(new string[] { RMIVAFEE }, StringSplitOptions.RemoveEmptyEntries)[1].Trim()), 2);
                        else
                            _RM_IVAFEE = 0;

                        //if (_RM_IVAFEE == 0)
                        //{
                        //    DocIssuesOptional.Add(35, "IVA FEE En cero(0)!"); // Optional
                        //    IssuesMsg += "IVA FEE En cero(0)!; ";
                        //}
                    }
                    //else if (_IVAFEE.ToList().Count > 1)
                    //{
                    //    DocIssuesOptional.Add(35, "El remark IVA FEE Especial (RM*IVAFEE/) existe mas de una vez. no pudo ser cargado!"); // Optional
                    //    IssuesMsg += "El remark IVA FEE Especial (RM*IVAFEE/) existe mas de una vez. no pudo ser cargado!; ";
                    //}
                    //------------------------//

                    if (!isOnlineCustInfoComplete)
                        IssuesMsg += "Cliente Online no creado, no están completos los datos obligatorios";
                    else
                    {
                        Boolean alkosto = false;
                        int _Stateid = 0;
                        if (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto"))
                        {
                            if (ConfigurationManager.AppSettings["alkosto"].ToString().Equals("1"))
                            {
                                alkosto = true;
                            }
                        }

                        if (alkosto)
                        {
                            WebServiceSupplierEB.ClientWS ClientWS = new WebServiceSupplierEB.ClientWS();


                            _ZipCode = ClientWS.GetAddressZipCode(_RM_DocNum, _RM_DIR, _CityIATACode, 10, ref _Stateid);
                            ClientWS = null;
                        }
                        else
                        {
                            _ZipCode = Util.GetZipFromMun(_CityIATACode);
                        }

                        cust = new Customer();
                        cust.Nombres = _RM_NOMBRES;
                        cust.Apellidos = _RM_APELLIDOS;
                        cust.Cel = _RM_NUMCEL;
                        cust.Dir = _RM_DIR;
                        cust.Mail = _RM_MAIL;
                        cust.NumDoc = _RM_DocNum;
                        cust.Tel = _RM_TEL;
                        cust.TipoDoc = _RM_DocType;
                        cust.Cities = _CityIATACode;
                        cust.VerificationDigit = _DigitoVerificacion;
                        cust.ElectronicBilling = _ElectronicBillingCust;
                        cust.Mail2 = _RM_MAIL2;
                        cust.Naturaleza = _Naturaleza;
                        cust.TypeRefID = _TypeRefID;
                        cust.Responsabilities = _TypeResponsability;
                        cust.Obligations = _TypeObligation;
                        cust.Contact = _RM_CONTACTO;
                        cust.ZipCode = _ZipCode;
                        cust.StateID = _Stateid;
                    }
                }
                return IssuesMsg;
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Error al leer información de los " + _TypeRM + ". - " + ex.Message);
            }
            #endregion
        }
        public void SaveRemarks(int Fileid)
        {

            foreach (RemarksFileSave rm in RemarksFileSaves)
            {
                Util.SaveRemark(rm.Remarkid, FileId, rm.RemarkText);

            }
        }

        public decimal ObtenerValor(string valor)
        {
            decimal valorNumero = 0;
            string numero = "";

            for (int i = 0; i < valor.Length; i++)
            {
                if (IsNumeric(valor[i].ToString()))
                {
                    numero += valor[i].ToString();
                }
            }

            valorNumero = Convert.ToDecimal(numero);

            return valorNumero;
        }

        public bool IsNumeric(string value)
        {
            return value.All(char.IsNumber);
        }


    }

}

