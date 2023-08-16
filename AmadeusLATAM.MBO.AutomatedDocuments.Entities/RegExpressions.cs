using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.IO;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class RegExpressions
    {
        private string _pAssociations;

        public string PAssociations
        {
            get { return _pAssociations; }
            set { _pAssociations = value; }
        }
        private string _pAMD;

        public string pAMD
        {
            get { return _pAMD; }
            set { _pAMD = value; }
        }

        private string _pVoid;

        public string PVoid
        {
            get { return _pVoid; }
            set { _pVoid = value; }
        }
        private string _pCodUniCli;

        public string PCodUniCli
        {
            get { return _pCodUniCli; }
            set { _pCodUniCli = value; }
        }
        private string _pVersionType;

        public string PVersionType
        {
            get { return _pVersionType; }
            set { _pVersionType = value; }
        }
        private string _pRloc;

        public string PRloc
        {
            get { return _pRloc; }
            set { _pRloc = value; }
        }
        private string _pAirlineCodeName;

        public string PAirlineCodeName
        {
            get { return _pAirlineCodeName; }
            set { _pAirlineCodeName = value; }
        }
        private string _pCommand;

        public string PCommand
        {
            get { return _pCommand; }
            set { _pCommand = value; }
        }
        private string _pSignIn;

        public string PSignIn
        {
            get { return _pSignIn; }
            set { _pSignIn = value; }
        }
        private string _pDates;

        public string PDates
        {
            get { return _pDates; }
            set { _pDates = value; }
        }
        private string _pSegments;

        public string PSegments
        {
            get { return _pSegments; }
            set { _pSegments = value; }
        }
        private string _pRlocCiasAirLine;

        public string pRlocCiasAirLine
        {
            get { return _pRlocCiasAirLine; }
            set { _pRlocCiasAirLine = value; }
        }
        private string _pRlocAirLine;

        public string PRlocAirLine
        {
            get { return _pRlocAirLine; }
            set { _pRlocAirLine = value; }
        }
        private string _pRlocCias;

        public string PRlocCias
        {
            get { return _pRlocCias; }
            set { _pRlocCias = value; }
        }
        private string _pRlocCia;

        public string PRlocCia
        {
            get { return _pRlocCia; }
            set { _pRlocCia = value; }
        }
        private string _pFare;

        public string PFare
        {
            get { return _pFare; }
            set { _pFare = value; }
        }
        private string _pTaxesKFT;

        public string PTaxesKFT
        {
            get { return _pTaxesKFT; }
            set { _pTaxesKFT = value; }
        }
        private string _pTaxes;

        public string PTaxes
        {
            get { return _pTaxes; }
            set { _pTaxes = value; }
        }
        private string _pTaxesNT;

        public string PTaxesNT
        {
            get { return _pTaxesNT; }
            set { _pTaxesNT = value; }
        }
        private string _pFareBasisFlag;

        public string PFareBasisFlag
        {
            get { return _pFareBasisFlag; }
            set { _pFareBasisFlag = value; }
        }
        private string _pFareBasis;

        public string PFareBasis
        {
            get { return _pFareBasis; }
            set { _pFareBasis = value; }
        }
        private string _pFareCalculation;

        public string PFareCalculation
        {
            get { return _pFareCalculation; }
            set { _pFareCalculation = value; }
        }
        private string _pPassangerInfo;

        public string PPassangerInfo
        {
            get { return _pPassangerInfo; }
            set { _pPassangerInfo = value; }
        }
        private string _pMiscInfo;

        public string PMiscInfo
        {
            get { return _pMiscInfo; }
            set { _pMiscInfo = value; }
        }
        
        private string _pRFound;

        public string PRFound
        {
            get { return _pRFound; }
            set { _pRFound = value; }
        }
        private string _pPaxType;

        public string PPaxType
        {
            get { return _pPaxType; }
            set { _pPaxType = value; }
        }
        private string _pFrequentFlyer;

        public string PFrequentFlyer
        {
            get { return _pFrequentFlyer; }
            set { _pFrequentFlyer = value; }
        }
        private string _pTourCode;

        public string PTourCode
        {
            get { return _pTourCode; }
            set { _pTourCode = value; }
        }
        private string _pComission;

        public string PComission
        {
            get { return _pComission; }
            set { _pComission = value; }
        }
        private string _pTicket;

        public string PTicket
        {
            get { return _pTicket; }
            set { _pTicket = value; }
        }
        private string _pItiInfo;

        public string PItiInfo
        {
            get { return _pItiInfo; }
            set { _pItiInfo = value; }
        }
        private string _pFOPSimple;

        public string PFOPSimple
        {
            get { return _pFOPSimple; }
            set { _pFOPSimple = value; }
        }
        private string _pFOPSimpleNT;

        public string PFOPSimpleNT
        {
            get { return _pFOPSimpleNT; }
            set { _pFOPSimpleNT = value; }
        }
        private string _pFOPExchange;

        public string PFOPExchange
        {
            get { return _pFOPExchange; }
            set { _pFOPExchange = value; }
        }
        private string _pExchange;

        public string PExchange
        {
            get { return _pExchange; }
            set { _pExchange = value; }
        }
        private string _pRemarks;

        public string PRemarks
        {
            get { return _pRemarks; }
            set { _pRemarks = value; }
        }

        private string _prizes;
        
        public string prizes
        {
            get { return _prizes; }
            set { _prizes = value; }
        }

             
        private string _pFOID;

        public string PFOID
        {
            get { return _pFOID; }
            set { _pFOID = value; }
        }
        private string _pSeatAndPax;

        public string PSeatAndPax
        {
            get { return _pSeatAndPax; }
            set { _pSeatAndPax = value; }
        }
        private string _pSegmentFare;

        public string PSegmentFare
        {
            get { return _pSegmentFare; }
            set { _pSegmentFare = value; }
        }
        private string _pTerminalRQ;

        public string PTerminalRQ
        {
            get { return _pTerminalRQ; }
            set { _pTerminalRQ = value; }
        }
        private string _pRecordLocatorCias;

        public string PRecordLocatorCias
        {
            get { return _pRecordLocatorCias; }
            set { _pRecordLocatorCias = value; }
        }

        public void LoadAirConfig()
        {
            try
            {
                string PathL = Path.Combine(System.IO.Directory.GetCurrentDirectory().ToString(), @"XMLFiles\RegExpressions1A.xml");
                XDocument xdoc = XDocument.Load(PathL);

                var regx = from regxs in xdoc.Descendants("RegExpressions").Elements()                          
                           select regxs;


                foreach (var itemRegx in regx)
                {
                    switch (itemRegx.LastAttribute.Value)
                    {
                        case "pAssociations":
                            _pAssociations = itemRegx.Value;
                            break;
                        case "pVoid":
                            _pVoid = itemRegx.Value;
                            break;
                        case "pAMD":
                            _pAMD = itemRegx.Value;
                            break;
                        case "pCodUniCli":
                            _pCodUniCli = itemRegx.Value;
                            break;
                        case "pVersionType":
                            _pVersionType = itemRegx.Value;
                            break;
                        case "pRloc":
                            _pRloc = itemRegx.Value;
                            break;
                        case "pAirlineCodeName":
                            _pAirlineCodeName = itemRegx.Value;
                            break;
                        case "pCommand":
                            _pCommand = itemRegx.Value;
                            break;
                        case "pSignIn":
                            _pSignIn = itemRegx.Value;
                            break;
                        case "pDates":
                            _pDates = itemRegx.Value;
                            break;
                        case "pSegments":
                            _pSegments = itemRegx.Value;
                            break;
                        case "pRlocCiasAirLine":
                            _pRlocCiasAirLine = itemRegx.Value;
                            break;
                        case "pRlocAirLine":
                            _pRlocAirLine = itemRegx.Value;
                            break;
                        case "pRlocCias":
                            _pRlocCias = itemRegx.Value;
                            break;
                        case "pRlocCia":
                            _pRlocCia = itemRegx.Value;
                            break;
                        case "pFare":
                            _pFare = itemRegx.Value;
                            break;
                        case "pTaxesKFT":
                            _pTaxesKFT = itemRegx.Value;
                            break;
                        case "pTaxes":
                            _pTaxes = itemRegx.Value;
                            break;
                        case "pTaxesNT":
                            _pTaxesNT = itemRegx.Value;
                            break;
                        case "pFareBasisFlag":
                            _pFareBasisFlag = itemRegx.Value;
                            break;
                        case "pFareBasis":
                            _pFareBasis = itemRegx.Value;
                            break;
                        case "pFareCalculation":
                            _pFareCalculation = itemRegx.Value;
                            break;
                        case "pPassangerInfo":
                            _pPassangerInfo = itemRegx.Value;
                            break;
                        case "pMiscInfo":
                            _pMiscInfo = itemRegx.Value;
                            break;
                        case "pRFound":
                            _pRFound = itemRegx.Value;
                            break;
                        case "pPaxType":
                            _pPaxType = itemRegx.Value;
                            break;
                        case "pFrequentFlyer":
                            _pFrequentFlyer = itemRegx.Value;
                            break;
                        case "pTourCode":
                            _pTourCode = itemRegx.Value;
                            break;
                        case "pComission":
                            _pComission = itemRegx.Value;
                            break;
                        case "pTicket":
                            _pTicket = itemRegx.Value;
                            break;
                        case "pItiInfo":
                            _pItiInfo = itemRegx.Value;
                            break;
                        case "pFOPSimple":
                            _pFOPSimple = itemRegx.Value;
                            break;
                        case "pFOPSimpleNT":
                            _pFOPSimpleNT = itemRegx.Value;
                            break;
                        case "pFOPExchange":
                            _pFOPExchange = itemRegx.Value;
                            break;
                        case "pExchange":
                            _pExchange = itemRegx.Value;
                            break;
                        case "pRemarks":
                            _pRemarks = itemRegx.Value;
                            break;
                        case "prizes":
                            _prizes = itemRegx.Value;
                            break;
                        case "pFOID":
                            _pFOID = itemRegx.Value;
                            break;
                        case "pSeatAndPax":
                            _pSeatAndPax = itemRegx.Value;
                            break;
                        case "pSegmentFare":
                            _pSegmentFare = itemRegx.Value;
                            break;
                        case "pTerminalRQ":
                            _pTerminalRQ = itemRegx.Value;
                            break;
                        case "pRecordLocatorCias":
                            _pRecordLocatorCias = itemRegx.Value;
                            break;
                    }                 
                }

            }
            catch (Exception ex)
            {   
                throw ex;
            }        
        }
    }
}



