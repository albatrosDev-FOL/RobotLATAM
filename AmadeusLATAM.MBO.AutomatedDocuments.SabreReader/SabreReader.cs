using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;
using System.Configuration;
using System.Globalization;
using System.Threading;
using AmadeusLATAM.MBO.AutomatedDocuments.Sabre.TextReader;


namespace AmadeusLATAM.MBO.AutomatedDocuments.Sabre.FileBookingReader.Sources
{
    public class SabreReader : AbstractBooking 
    {
        /// <summary>
        /// Update the StepOver status based on Fare Calculation
        /// </summary>
        /// <param name="pSegments">List of segment for the Fare</param>
        /// <param name="pFareCalculation">Fare Calculation Line</param>
        private void UpdateSegmentStepOver(clsSegment[] pSegments, string pFareCalculation)
        {
            Match lMatch;
            int lIndexOf;
            string lCurrentFareCalculation = pFareCalculation;
            foreach (clsSegment lSegment in pSegments)
            {
                lMatch = Regex.Match(lCurrentFareCalculation, lSegment.Origin);
                if (lMatch.Success)
                {
                    lIndexOf = lCurrentFareCalculation.IndexOf("X/");
                    if ((lIndexOf >= 0) && (lIndexOf < lMatch.Index))         // is Connection?
                    {
                        lSegment.StepOver = enuSegmentStepOver.NoPermitted;
                    }
                    lCurrentFareCalculation = lCurrentFareCalculation.Substring(lMatch.Index + 3);
                }
            }
        }

        public override void ReadFile()
        {
            string lStep = string.Empty;

            //Cuture default change
            CultureInfo CurrentCulture;
            CultureInfo Culture = new CultureInfo("en-US");
            CurrentCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = Culture;


            // Load DataSet from Template or Smaple data
            DataSet lDSText = null;
            try
            {
                // Process File with Template (and Load DataSet)
                lStep = "0. Process Template";

                if (this.UseTestData)
                    lDSText = this.FillTestData();
                else
                    lDSText = this.ProcessTemplate();
                this.SaveDataSet(lDSText);
            }
            catch (BuildSampleDataFileBookingReaderException)
            {
                throw;
            }
            catch (TemplateFileBookingReaderException)
            {
                throw;
            }
            catch (Exception Ex)
            {
                // Wrap exception
                if (this.UseTestData)
                {
                    BuildSampleDataFileBookingReaderException NewEx = new BuildSampleDataFileBookingReaderException(this.GetMessage("Error_BuildSampleData"), Ex);
                        throw NewEx;
                }
                else
                {
                    TemplateFileBookingReaderException NewEx = new TemplateFileBookingReaderException(this.GetMessage("Error_ProcessTemplate"), Ex);
                        throw NewEx;
                }
            }

            try
            {
                // ************************************
                // * Specific logic for AIR/IMR Files *
                // ************************************

                // 1. Booking
                lStep = "1. Booking";
                //DateTime lBaseDate = ddMMMyyyy2DateTime((string)GetDSValue(lDSText, "Itinerary", "S_DepartureDate", 0));        // Departure date of 1st segment
                DateTime lBaseDate = DateTime.Today;
                string lTableName = "Booking";
                this.PNR  = (string)GetDSValue(lDSText, lTableName, "B_PNR", 0);
                this.Signin = (string)GetDSValue(lDSText, lTableName, "B_Signin", 0);
                this.Officeid = (string)GetDSValue(lDSText, lTableName, "B_OfficeId", 0);
                this.OfficeIATAI = (string)GetDSValue(lDSText, lTableName, "B_OfficeIATA", 0);
                this.NPax = (int)GetDSValue(lDSText, lTableName, "B_NPax", 0);
                this.DatePNR = MMMdd2DateTime((string)GetDSValue(lDSText, lTableName, "B_DatePNR", 0), lBaseDate);
                this.DateChg = MMMdd2DateTime((string)GetDSValue(lDSText, lTableName, "B_DateChg", 0), lBaseDate);
                //this.DatePNR = ddMMM2DateTime((string)GetDSValue(lDSText, lTableName, "B_DatePNR", 0), lBaseDate, -1);
                //this.DateChg = ddMMM2DateTime((string)GetDSValue(lDSText, lTableName, "B_DateChg", 0), lBaseDate, -1);
                /* OJO */
                this.Voided = (bool)GetDSValue(lDSText, lTableName, "B_Voided", 0);
                /*
                if (lDSText.Tables["Ticket"].Rows.Count > 0)
                  this.Voided = lDSText.Tables["Itinerary"].Rows.Count == 0 && !(Boolean.Parse(lDSText.Tables["Ticket"].Rows[0]["T_Voided"].ToString())) ? true : false;                  
                else
                  this.Voided = lDSText.Tables["Itinerary"].Rows.Count == 0 ? true : false;
                 */
                this.Raw = (string)GetDSValue(lDSText, lTableName, "B_Raw", 0);

                // 2. File
                lStep = "2. File";
                lTableName = "File";
                this.File = new clsFile();
                this.File.Input = (string)GetDSValue(lDSText, lTableName, "F_Input", 0);
                this.File.Version = (int)GetDSValue(lDSText, lTableName, "F_Version", 0);
                this.File.Delimiter = ((char)GetDSValue(lDSText, lTableName, "F_Delimiter", 0)).ToString();
                this.File.Type = (string)GetDSValue(lDSText, lTableName, "F_Type", 0);
                this.File.Date = MMMdd2DateTime((string)GetDSValue(lDSText, lTableName, "F_DateAIR", 0), lBaseDate);
                this.File.Raw = (string)GetDSValue(lDSText, lTableName, "F_Raw", 0);

                // 3. Segment List   
                lStep = "3. Segment List";
                lTableName = "Itinerary";
                List<clsSegment> lSegmentList = new List<clsSegment>();
                for (int i = 0; i < lDSText.Tables[lTableName].Rows.Count; i++)
                {
                    clsSegment lCurrentSegment = new clsSegment();
                    lCurrentSegment.Number = int.Parse(GetDSValue(lDSText, lTableName, "S_Number", i).ToString());
                    lCurrentSegment.TattooNumber = int.Parse(GetDSValue(lDSText, lTableName, "S_TattooNumber", i).ToString());
                    lCurrentSegment.Type = GetSegmentType(((char)GetDSValue(lDSText, lTableName, "S_Type", i)).ToString());
                    lCurrentSegment.Surface = (Boolean)GetDSValue(lDSText, lTableName, "S_Surface", i);
                    lCurrentSegment.Open = (Boolean)GetDSValue(lDSText, lTableName, "S_Open", i);
                    lCurrentSegment.Modification = GetSegmentModificationIndicator((GetDSValue(lDSText, lTableName, "S_Modification", i).ToString()));
                    lCurrentSegment.StepOver = GetSegmentStepOver((GetDSValue(lDSText, lTableName, "S_Stopover", i)).ToString());
                    lCurrentSegment.Origin = (string)GetDSValue(lDSText, lTableName, "S_Origin", i);
                    lCurrentSegment.OriginName = (string)GetDSValue(lDSText, lTableName, "S_OriginName", i);
                    lCurrentSegment.Destination = (string)GetDSValue(lDSText, lTableName, "S_Destination", i);
                    lCurrentSegment.DestinationName = (string)GetDSValue(lDSText, lTableName, "S_DestinationName", i);
                    lCurrentSegment.Airline = (string)GetDSValue(lDSText, lTableName, "S_Airline", i);
                    lCurrentSegment.Flight = (string)GetDSValue(lDSText, lTableName, "S_Flight", i);
                    lCurrentSegment.ClassService = (string)GetDSValue(lDSText, lTableName, "S_ClassService", i);
                    lCurrentSegment.ClassBooking = (string)GetDSValue(lDSText, lTableName, "S_ClassBooking", i);
                    lCurrentSegment.DepartureDateTime = ddMMMyyyy2DateTime((string)GetDSValue(lDSText, lTableName, "S_DepartureDate", i), this.DatePNR);
                    //lCurrentSegment.ArrivalDateTime = MMMddHHMM2DateTime((string)GetDSValue(lDSText, lTableName, "S_ArrivalDate", i), this.DatePNR, (string)GetDSValue(lDSText, lTableName, "S_ArrivalTime", i));
                    lCurrentSegment.ArrivalDateTime = lCurrentSegment.DepartureDateTime.Value.AddDays(int.Parse(GetDSValue(lDSText, lTableName, "S_ArrivalDate", i).ToString()));
                    lCurrentSegment.Status = (string)GetDSValue(lDSText, lTableName, "S_Status", i);
                    lCurrentSegment.StatusPNR = (string)GetDSValue(lDSText, lTableName, "S_StatusPNR", i);
                    lCurrentSegment.MealCode = (string)GetDSValue(lDSText, lTableName, "S_Meal", i);
                    lCurrentSegment.Stops = (int)GetDSValue(lDSText, lTableName, "S_Stops", i);
                    lCurrentSegment.Equiment = (string)GetDSValue(lDSText, lTableName, "S_Equiment", i);
                    lCurrentSegment.Entertainment = (string)GetDSValue(lDSText, lTableName, "S_Entertainment", i);
                    lCurrentSegment.CommuterAirline = (string)GetDSValue(lDSText, lTableName, "S_CommuterAirline", i);
                    lCurrentSegment.Baggage = (string)GetDSValue(lDSText, lTableName, "S_Baggage", i);
                    lCurrentSegment.CheckinTerminal = (string)GetDSValue(lDSText, lTableName, "S_CheckinTerminal", i);
                    lCurrentSegment.CheckinTime = FormatTime((string)GetDSValue(lDSText, lTableName, "S_CheckinTime", i));
                    lCurrentSegment.ElectronicTicket = (string)GetDSValue(lDSText, lTableName, "S_ElectronicTicket", i);
                    lCurrentSegment.FlightDuration = (string)GetDSValue(lDSText, lTableName, "S_FlightDuration", i);
                    lCurrentSegment.NoSmoking = (string)GetDSValue(lDSText, lTableName, "S_NoSmoking", i);
                    lCurrentSegment.TourSegment = (string)GetDSValue(lDSText, lTableName, "S_TourSegment", i);
                    lCurrentSegment.Mileage = (int)GetDSValue(lDSText, lTableName, "S_Mileage", i);
                    lCurrentSegment.Flown = (Boolean)GetDSValue(lDSText, lTableName, "S_Flown", i);
                    lCurrentSegment.Raw = (string)GetDSValue(lDSText, lTableName, "S_Raw", i);

                    lSegmentList.Add(lCurrentSegment);
                }
                // Sort Segments by Number
                lSegmentList.Sort(delegate(clsSegment s1, clsSegment s2) { return s1.Number.CompareTo(s2.Number); });

                /*
                // Fix surface segments
                if (lSegmentList.Count > 0)
                {
                    List<int> lUsedSegments = new List<int>();
                    int lCurrentSurface = 0;
                    while (lSegmentList[lCurrentSurface].Surface)
                    {
                        Boolean lFound = false;

                        // Find neighbor segments
                        for (int j = lCurrentSurface + 1; j < lSegmentList.Count - 1; j++)
                        {
                            int k = j + 1;
                            if (this.File.Type == "AIR")
                            {
                                if (lSegmentList[j].Type == enuSegmentType.Ticketed)
                                {
                                    while (k < lSegmentList.Count)
                                    {
                                        if (lSegmentList[k].Type == enuSegmentType.Ticketed)
                                            break;
                                        k++;
                                    }
                                }
                            }
                            else
                            {
                                k = j + 1;
                            }

                            if ((lSegmentList[j].Destination == lSegmentList[lCurrentSurface].Origin) && (lSegmentList[k].Origin == lSegmentList[lCurrentSurface].Destination))
                            {
                                if (!lUsedSegments.Exists(delegate(int lvalue) { return lvalue.Equals(j); }))
                                {
                                    lSegmentList[lCurrentSurface].Number = lSegmentList[j].Number + 1;
                                    lFound = true;
                                    lUsedSegments.Add(j);
                                    break;
                                }
                            }
                        }

                        if (!lFound)
                        {
                            throw new ApplicationException(string.Format("Neighbor surface segments was not found for {0}-{1}", lSegmentList[lCurrentSurface].Origin, lSegmentList[lCurrentSurface].Destination));
                        }

                        lCurrentSurface++;
                    }

                    // Sort Segments by Number and Surface(Reverse) (Again)
                    lSegmentList.Sort(delegate(clsSegment s1, clsSegment s2)
                    {
                        if (s1.Number.CompareTo(s2.Number) == 0)
                            return s2.Surface.CompareTo(s1.Surface);        // Reverse
                        else
                            return s1.Number.CompareTo(s2.Number);
                    });
                }
                 */
                this.SegmentList = lSegmentList.ToArray();

                // 4. Pax List
                lStep = "4. Pax List";
                lTableName = "Pax";
                List<clsPax> lPaxList = new List<clsPax>();
                int lCurrentIndex = 0;
                for (int i = 0; i < lDSText.Tables[lTableName].Rows.Count; i++)
                {
                    if((string)GetDSValue(lDSText, lTableName, "P_Type", i).ToString().Trim() != string.Empty)
                    {
                        lTableName = "Pax";
                        lCurrentIndex = (int)GetDSValue(lDSText, lTableName, "P_Index", i);
                        // Basic pax info
                        clsPax lCurrentPax = new clsPax( );
                        lCurrentPax.GCNumber = int.Parse(GetDSValue(lDSText, lTableName, "P_GCNumber", i).ToString( ));
                        lCurrentPax.Number = int.Parse(GetDSValue(lDSText, lTableName, "P_Number", i).ToString( ));
                        lCurrentPax.Infant = (Boolean)GetDSValue(lDSText, lTableName, "P_Infant", i);
                        lCurrentPax.Type = (string)GetDSValue(lDSText, lTableName, "P_Type", i);
                        lCurrentPax.LastName = (string)GetDSValue(lDSText, lTableName, "P_LastName", i);
                        lCurrentPax.FirstName = (string)GetDSValue(lDSText, lTableName, "P_FirstName", i);
                        lCurrentPax.ContactInfo = (string)GetDSValue(lDSText, lTableName, "P_ContactInfo", i);
                        lCurrentPax.RelationWithRemarkBilling = (string)GetDSValue(lDSText, lTableName, "P_RelationWithRemarkBilling", i);

                        lCurrentPax.RelationWithRemarkInterface = (string)GetDSValue(lDSText, lTableName, "P_RelationWithRemarkInterface", i);
                        lCurrentPax.RelationWithRemarkItinerary = (string)GetDSValue(lDSText, lTableName, "P_RelationWithRemarkItinerary", i);
                        lCurrentPax.RelationWithSegment = (string)GetDSValue(lDSText, lTableName, "P_RelationWithSegment", i);
                        lCurrentPax.RelationWithTicket = (string)GetDSValue(lDSText, lTableName, "P_RelationWithTicket", i);

                        lCurrentPax.Raw = (string)GetDSValue(lDSText, lTableName, "P_Raw", i);

                        /*
                        // No associate special items if is a child
                        List<int> lItemByPax;
                        if (!lCurrentPax.Infant)
                        {

                            // 5. Special Service Request List
                            lStep = "5. Special Service Request List";
                            lTableName = "SpecialServiceRequest";
                            lItemByPax = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "SS_Index");
                            List<clsSpecialServiceRequest> lSpecialServiceRequestList = new List<clsSpecialServiceRequest>();
                            foreach (int j in lItemByPax)
                            {
                                clsSpecialServiceRequest lSSR = new clsSpecialServiceRequest();
                                lSSR.Code = (string)GetDSValue(lDSText, lTableName, "SS_Code", j);
                                lSSR.Airline = (string)GetDSValue(lDSText, lTableName, "SS_Airline", j);
                                lSSR.StatusCode = (string)GetDSValue(lDSText, lTableName, "SS_StatusCode", j);
                                lSSR.Number = (int)GetDSValue(lDSText, lTableName, "SS_Number", j);
                                lSSR.Text = (string)GetDSValue(lDSText, lTableName, "SS_Text", j);
                                lSSR.Raw = (string)GetDSValue(lDSText, lTableName, "SS_Raw", j);

                                // Link Segments
                                //lSSR.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "SS_Segment", j), this.SegmentList);

                                lSpecialServiceRequestList.Add(lSSR);
                            }
                            lCurrentPax.SpecialServiceRequestList = lSpecialServiceRequestList.ToArray();

                            // 6. BillingAddress
                            lStep = "6. BillingAddress";
                            lTableName = "ClientBillingAddress";
                            lItemByPax = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "AB_Index");
                            if (lItemByPax.Count > 0)
                            {
                                clsBillingAddress lBillingAddress = new clsBillingAddress();
                                lBillingAddress.Address = (string)GetDSValue(lDSText, lTableName, "AB_Text", lItemByPax[0]);
                                lBillingAddress.Raw = (string)GetDSValue(lDSText, lTableName, "AB_Raw", lItemByPax[0]);
                                lCurrentPax.BillingAddress = lBillingAddress;
                            }

                            // 7. MailAddress
                            lStep = "7. MailAddress";
                            lTableName = "AddressForMail";
                            lItemByPax = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "AM_Index");
                            if (lItemByPax.Count > 0)
                            {
                                clsMailAddress lMailAddress = new clsMailAddress();
                                lMailAddress.Address = (string)GetDSValue(lDSText, lTableName, "AM_Text", lItemByPax[0]);
                                lMailAddress.Raw = (string)GetDSValue(lDSText, lTableName, "AM_Raw", lItemByPax[0]);
                                lCurrentPax.MailAddress = lMailAddress;
                            }

                            // 8. MiscellaneousInfoList
                            lStep = "8. MiscellaneousInfoList";
                            lTableName = "MiscellaneousInformation";
                            lItemByPax = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "FZ_Index");
                            List<clsMiscellaneousInfo> lMiscellaneousInfotList = new List<clsMiscellaneousInfo>();
                            foreach (int j in lItemByPax)
                            {
                                clsMiscellaneousInfo lMI = new clsMiscellaneousInfo();
                                lMI.Type = (string)GetDSValue(lDSText, lTableName, "FZ_Type", j);
                                lMI.Text = (string)GetDSValue(lDSText, lTableName, "FZ_Text", j);
                                lMI.Raw = (string)GetDSValue(lDSText, lTableName, "FZ_Raw", j);

                                // Link Segments
                                //lMI.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "FZ_Segment", j), this.SegmentList);

                                lMiscellaneousInfotList.Add(lMI);
                            }
                            lCurrentPax.MiscellaneousInfoList = lMiscellaneousInfotList.ToArray();
                        }
                        */

                        // Add pax
                        lPaxList.Add(lCurrentPax);

                        // Return to Pax table for loop
                        lTableName = "Pax";
                    }
                }
                // Pax list to booking
                this.PaxList = lPaxList.ToArray();

                // 9. Fare (Start form Fares to specify tickets/bookings) 
                lStep = "9. Fare";
                List<clsTicket> lTicketList = new List<clsTicket>( );
                lTableName = "Fare";                
                for (int i = 0; i < lDSText.Tables[lTableName].Rows.Count; i++)
                {
                    lTableName = "Fare";
                    clsFare lFare = new clsFare();
                    lFare.IssueIdentifier = GetDSValue(lDSText, lTableName, "FA_IssueIdentifier", i).ToString();
                    lFare.IsLocal = (Boolean)GetDSValue(lDSText, lTableName, "FA_IsLocal", i);
                    lFare.FareAmount = new clsAmount((string)GetDSValue(lDSText, lTableName, "FA_FareCurrency", i), (Decimal)GetDSValue(lDSText, lTableName, "FA_Fare", i));
                    lFare.EquFareAmount = new clsAmount((string)GetDSValue(lDSText, lTableName, "FA_EquFareCurrency", i), (Decimal)GetDSValue(lDSText, lTableName, "FA_EquFare", i));
                    lFare.Rate1 = (Decimal)GetDSValue(lDSText, lTableName, "FA_Rate1", i);
                    lFare.Rate2 = (Decimal)GetDSValue(lDSText, lTableName, "FA_Rate2", i);
                    lFare.TicketSerial = int.Parse(GetDSValue(lDSText, lTableName, "FA_TicketSerial", i).ToString( ));
                    lFare.TicketNumber = int.Parse(GetDSValue(lDSText, lTableName, "FA_TicketNumber", i).ToString( ));
                    lFare.Raw = (string)GetDSValue(lDSText, lTableName, "FA_Raw", i);
                    string lFareCode = (string)GetDSValue(lDSText, "Fare", "FA_FareNumber", i);

                    // 10. Ticket
                    lStep = "10. Ticket";
                    lTableName = "Ticket";
                    //List<int> lItemByPaxAux = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "T_Index");
                    //List<clsTicket> lTicketList = new List<clsTicket>( );
                    DataRow[] lTicketRow = GetDataRowByTicket(lDSText, lTableName, lFare.TicketSerial.ToString(), lFare.TicketNumber.ToString());
                    foreach(DataRow dtrTicket in lTicketRow)
                    {
                        clsTicket lCurrentTicket = new clsTicket( );
                        lCurrentTicket.TicketNumber = (string)dtrTicket["T_TicketNumber"];
                        lCurrentTicket.Airline = (string)dtrTicket["T_Airline"];
                        lCurrentTicket.AirlineCode = (string)dtrTicket["T_CodeAirline"];
                        lCurrentTicket.Officeid = (string)dtrTicket["T_OfficeId"];
                        lCurrentTicket.OfficeIATAI = (string)dtrTicket["T_OfficeIATA"];
                        lCurrentTicket.Emmited = true;
                        lCurrentTicket.ReIssued = false;
                        lCurrentTicket.Serial = (int)dtrTicket["T_Serial"];
                        lCurrentTicket.Number = (int)dtrTicket["T_Number"];
                        int lConjuntion = int.Parse(dtrTicket["T_Conjuntion"].ToString());
                        if(lConjuntion > 1)
                        {
                            lCurrentTicket.Conjuntion = (lCurrentTicket.Number + lConjuntion - 1).ToString( );
                            lCurrentTicket.Conjuntion = lCurrentTicket.Conjuntion.Substring(lCurrentTicket.Conjuntion.Length - 2);
                        }
                        else
                            lCurrentTicket.Conjuntion = string.Empty;

                        lCurrentTicket.Voided = (Boolean)dtrTicket["T_Voided"];
                        //lCurrentTicket.VoidDate = ddMMM2DateTime((string)lTicketRow["T_DateVoid"], this.DatePNR, 1);
                        lCurrentTicket.VoidSignIn = (string)dtrTicket["T_SignInVoided"];
                        lCurrentTicket.Signin = (string)dtrTicket["T_SignIn"];
                        lCurrentTicket.Fare = lFare;
                        lCurrentTicket.FareToPay = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", i), 0);
                        lCurrentTicket.TotalTax = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", i), 0);
                        lCurrentTicket.TotalLocalTax = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", i), 0);
                        lCurrentTicket.TotalForeignTax = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", i), 0);
                        lCurrentTicket.Total = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", i), (Decimal)GetDSValue(lDSText, "Fare", "FA_Total", i));
                        lCurrentTicket.Raw = (string)dtrTicket["T_Raw"];

                        //// Skip if all fare and total are 0 (infants)
                        ////if ((lFare.FareAmount.Amount == 0) && (lCurrentTicket.Total.Amount == 0))
                        ////    continue;

                        // 11. Pax List
                        string lRelationTicketWithPax = dtrTicket["T_RelationWithPax"].ToString( );
                        lCurrentTicket.PaxList = GetListPax(this.PaxList, lRelationTicketWithPax);

                        // 12. Segment list
                        lCurrentTicket.SegmentList = SegmentList;

                        // 13. Remarks List
                        lStep = "13. Remarks List";
                        lTableName = "Remarks";
                                                
                        string lRelationWithRemarkitinerary = (string)PaxList[0].RelationWithRemarkItinerary;
                        string lRelationWithRemarkBilling = (string)PaxList[0].RelationWithRemarkBilling;
                        string lRelationWithRemarkInterface = (string)PaxList[0].RelationWithRemarkInterface;
                        List<clsRemark> lRemarkList = new List<clsRemark>( );
                        AddRemarks(lRemarkList, lDSText.Tables["Remarks"], "M7", lRelationWithRemarkitinerary);
                        AddRemarks(lRemarkList, lDSText.Tables["Remarks"], "M8", lRelationWithRemarkBilling);
                        AddRemarks(lRemarkList, lDSText.Tables["Remarks"], "M9", lRelationWithRemarkInterface);
                        lCurrentTicket.RemarksList = lRemarkList.ToArray( );

                        // 13. Tax List
                        lStep = "13. Tax List";
                        Decimal lTotalLocal = 0;
                        Decimal lTotalForeign = 0;
                        List<clsTax> iclsTaxList = new List<clsTax>( );
                        lTableName = "Tax";
                        iclsTaxList = GetTaxByTicket(lDSText, lTableName, lFare.TicketSerial.ToString( ), lFare.TicketNumber.ToString( ), ref lTotalLocal, ref lTotalForeign);
                        lCurrentTicket.TaxList = iclsTaxList.ToArray( );

                        // Calculate Totals                        
                        lCurrentTicket.TotalLocalTax.Amount = lTotalLocal;
                        lCurrentTicket.TotalForeignTax.Amount = lTotalForeign;
                        lCurrentTicket.TotalTax.Amount = lTotalLocal + lTotalForeign;
                        lCurrentTicket.FareToPay.Amount = lCurrentTicket.Total.Amount - lCurrentTicket.TotalTax.Amount;
                        // Fix Fare Amount when must be calculated
                        if(lFare.EquFareAmount.Amount == -1)
                            lFare.EquFareAmount.Amount = lFare.FareAmount.Amount * lFare.Rate1; 
                        
                        // 17. Original Issue List
                        lStep = "17. Original Issue List";
                        lTableName = "Originalissue_InExchange";                        
                        List<clsOriginalIssue> lOriginalIssueList = new List<clsOriginalIssue>();
                        lOriginalIssueList = GetIssueByTicket(lDSText, lTableName, lCurrentTicket.TicketNumber, lSegmentList);
                        lCurrentTicket.OriginalIssueList = lOriginalIssueList.ToArray();
                        // Update ReIssued on ticket
                        if (lOriginalIssueList.Count > 0)
                            lCurrentTicket.ReIssued = true;

                        // 18. Fare Commission List
                        lStep = "18. Fare Commission List";
                        lTableName = "FareCommission";
                        List<clsFareCommission> lFareCommisionList = new List<clsFareCommission>( );
                        lFareCommisionList = GetFareCommissionByTicket(lDSText, lTableName, lCurrentTicket.TicketNumber, lSegmentList);
                        lCurrentTicket.FareCommissionList = lFareCommisionList.ToArray( );

                        // 19. Ticketing Carrier List
                        lStep = "19. Ticketing Carrier List";
                        lTableName = "TicketingCarrier_Invoice_BP";
                        List<clsTicketingCarrier> lTicketingCarrierList = new List<clsTicketingCarrier>();
                        lTicketingCarrierList = GetTicketingCarrierByTicket(lDSText, lTableName, lCurrentTicket.TicketNumber, lSegmentList);
                        lCurrentTicket.TicketingCarrierList = lTicketingCarrierList.ToArray();
                        
                        // 20. Tour Code List
                        lStep = "20. Tour Code List";
                        lTableName = "TourCode";                        
                        List<clsTourCode> lTourCodeList = new List<clsTourCode>();
                        lTourCodeList = GetTourCodeByTicket(lDSText, lTableName, lCurrentTicket.TicketNumber, lSegmentList);                        
                        lCurrentTicket.TourCodeList = lTourCodeList.ToArray();

                        /*
                        // 21. Ticketing Arrangement
                        lStep = "21. Ticketing Arrangement";
                        lTableName = "TicketingArrangement";
                        lItemByPaxAux = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "TK_Index");                        
                        if (lItemByPaxAux.Count > 0)                        
                        {
                          clsTicketingArrangement lTicketingArrangement = new clsTicketingArrangement();
                          // Items
                          lTicketingArrangement.Command = (string)GetDSValue(lDSText, lTableName, "TK_Command", 0);
                          lTicketingArrangement.DateTime = ddMMMHHMM2DateTime((string)GetDSValue(lDSText, lTableName, "TK_Date", 0), this.DatePNR, (string)GetDSValue(lDSText, lTableName, "TK_Time", 0), 1).Value;
                          lTicketingArrangement.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "TK_Segment", 0), this.SegmentList);
                          lTicketingArrangement.Raw = (string)GetDSValue(lDSText, lTableName, "TK_Raw", 0);

                          lCurrentTicket.TicketingArrangement = lTicketingArrangement;
                        }
                        */
                        // Add current ticket
                        lTicketList.Add(lCurrentTicket);
                    }
                }

                // Special case Ticket voiding
                // 22. Ticket (Void)
                lStep = "22. Ticket(void)";
                lTableName = "Ticket";
                if (lDSText.Tables[lTableName].Rows.Count == 1)
                {
                    if ((Boolean)lDSText.Tables[lTableName].Rows[0]["T_Voided"])
                    {
                        clsTicket lCurrentTicket = new clsTicket();

                        lCurrentTicket.Airline = (string)GetDSValue(lDSText, lTableName, "T_Airline", 0);
                        lCurrentTicket.AirlineCode = (string)GetDSValue(lDSText, lTableName, "T_CodeAirline", 0);
                        lCurrentTicket.Emmited = true;
                        lCurrentTicket.ReIssued = false;
                        lCurrentTicket.Serial = (int)GetDSValue(lDSText, lTableName, "T_Serial", 0);
                        lCurrentTicket.Number = (int)GetDSValue(lDSText, lTableName, "T_Number", 0);
                        lCurrentTicket.Conjuntion = GetDSValue(lDSText, lTableName, "T_Conjuntion", 0).ToString();
                        lCurrentTicket.Voided = (Boolean)GetDSValue(lDSText, lTableName, "T_Voided", 0);
                        lCurrentTicket.VoidDate = ddMMM2DateTime((string)GetDSValue(lDSText, lTableName, "T_DateVoid", 0), this.DatePNR);
                        lCurrentTicket.VoidSignIn = (string)GetDSValue(lDSText, lTableName, "T_SignInVoided", 0);
                        lCurrentTicket.Signin = (string)GetDSValue(lDSText, lTableName, "T_SignIn", 0);                        
                        lCurrentTicket.Raw = (string)GetDSValue(lDSText, lTableName, "T_Raw", 0);

                        lTicketList.Add(lCurrentTicket);
                    }
                }

                // Add Ticket list to booking
                this.TicketList = lTicketList.ToArray( );

                // 23. Payment Form (if not booking or ticket void)
                lStep = "23. Payment Form";
                lTableName = "FormOfPayment";
                List<clsPaymentForm> lclsPaymentFormList = new List<clsPaymentForm>( );

                //int l = -1;
                foreach(DataRow dtrTax2 in lDSText.Tables[lTableName].Rows)
                {
                    //Decimal lTotalCC = 0;
                    //Decimal lTotalCash = 0;
                    //int lItemCash = -1;
                    //Decimal lTotal = 0;

                    clsPaymentForm lclsPaymentForm = new clsPaymentForm( );
                    lclsPaymentForm.Reissue = Boolean.Parse(dtrTax2["FP_Reissue"].ToString( ));
                    lclsPaymentForm.PaymentForm = GetPaymentForm(dtrTax2["FP_PaymentType"].ToString( ));
                    lclsPaymentForm.Amount = new clsAmount(dtrTax2["FP_CCAmountCurrency"].ToString( ), Decimal.Parse(dtrTax2["FP_CCAmount"].ToString( )));
                    if(lclsPaymentForm.PaymentForm == enuPaymentForm.CreditCard)
                    {
                        clsCreditCard lCC = new clsCreditCard( );
                        lCC.Issuer = dtrTax2["FP_CCIssuer"].ToString( );
                        lCC.Number = dtrTax2["FP_CCNumber"].ToString( );
                        lCC.Expiration = MMyy2DateTime(dtrTax2["FP_CCExpiration"].ToString( )).Value;
                        lCC.Authorization = dtrTax2["FP_CCAuthorization"].ToString( );
                        lclsPaymentForm.CreditCard = lCC;

                        //// If CC and Amount = 0 suppose whole Payment to CC
                        //if((lclsPaymentForm.Amount.Amount == 0) && (lTotalCC == 0))
                        //    lclsPaymentForm.Amount.Amount = lTotal;

                        //// Acumulate payments by CC
                        //lTotalCC += lclsPaymentForm.Amount.Amount;
                    }
                    //else    // Cash
                    //{
                    //    lTotalCash = lclsPaymentForm.Amount.Amount;
                    //    lItemCash = l;
                    //}
                    lclsPaymentForm.Raw = dtrTax2["FP_Raw"].ToString( );

                    //// Link Segments
                    //lclsPaymentForm.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "FP_Segment", j), this.SegmentList);

                    //// Link Pax
                    //lclsPaymentForm.PaxList = lPaymentPaxList;

                    lclsPaymentFormList.Add(lclsPaymentForm);
                }

                this.PaymentFormList = lclsPaymentFormList.ToArray( );

                /*
                // 23. Payment Form (if not booking or ticket void)
                if (this.TicketList.Length > 0)
                {
                    if (!this.TicketList[0].Voided)
                    {
                        lStep = "23. Payment Form";
                        lTableName = "FormOfPayment";
                        List<string> lPaymentLines = new List<string>();
                        // Delete equal Payments forms 
                        DataTable lTableFormOfPayment = lDSText.Tables[lTableName];
                        for (int i = 0; i < lTableFormOfPayment.Rows.Count; i++)
                        {
                            // Add new payment lines
                            if (!lPaymentLines.Exists(delegate(String Value) { return Value.Equals((string)lTableFormOfPayment.Rows[i]["FP_Raw"]); }))
                                lPaymentLines.Add((string)lTableFormOfPayment.Rows[i]["FP_Raw"]);

                            // Find for equal payments
                            for (int j = i + 1; j < lTableFormOfPayment.Rows.Count; j++)
                            {
                                string FormPayment_i = (string)lTableFormOfPayment.Rows[i]["FP_PaymentType"] + (string)lTableFormOfPayment.Rows[i]["FP_CCIssuer"] + (string)lTableFormOfPayment.Rows[i]["FP_CCNumber"];
                                string FormPayment_j = (string)lTableFormOfPayment.Rows[j]["FP_PaymentType"] + (string)lTableFormOfPayment.Rows[j]["FP_CCIssuer"] + (string)lTableFormOfPayment.Rows[j]["FP_CCNumber"];
                                //if (((string)lTableFormOfPayment.Rows[i]["FP_Raw"] == (string)lTableFormOfPayment.Rows[j]["FP_Raw"]) && ((string)lTableFormOfPayment.Rows[i]["FP_PaymentType"] == (string)lTableFormOfPayment.Rows[j]["FP_PaymentType"]))
                                if (((string)lTableFormOfPayment.Rows[i]["FP_Raw"] == (string)lTableFormOfPayment.Rows[j]["FP_Raw"]) && (FormPayment_i == FormPayment_j))
                                {
                                    lTableFormOfPayment.Rows.Remove(lTableFormOfPayment.Rows[j]);
                                    j--;
                                }
                            }
                        }

                        // Loop by payment lines
                        List<clsPaymentForm> lPaymentFormList = new List<clsPaymentForm>();
                        int l = -1;
                        foreach (String lCurrentPaymentLine in lPaymentLines)
                        {
                            Decimal lTotalCC = 0;
                            Decimal lTotalCash = 0;
                            int lItemCash = -1;
                            Decimal lTotal = 0;
                            clsPax[] lPaymentPaxList = null;

                            for (int j = 0; j < lTableFormOfPayment.Rows.Count; j++)
                            {
                                // Only payments from Current Payment Lines
                                if ((string)GetDSValue(lDSText, lTableName, "FP_Raw", j) != lCurrentPaymentLine)
                                    continue;
                                l++;

                                // Calculate total payment for related paxs
                                if (lTotal == 0)
                                {
                                    lPaymentPaxList = GetAssoccPax((string)GetDSValue(lDSText, lTableName, "FP_Pax", j), this.PaxList);
                                    foreach (clsPax lPax in lPaymentPaxList)
                                    {
                                        foreach (clsTicket lTicket in this.TicketList)
                                        {
                                            if ((lPax.Number == lTicket.PaxList[0].Number) && (lPax.Infant == lTicket.PaxList[0].Infant))
                                                lTotal += lTicket.Total.Amount;
                                        }
                                    }
                                }

                                // Fill Payment
                                clsPaymentForm lPaymentForm = new clsPaymentForm();
                                lPaymentForm.Reissue = (Boolean)GetDSValue(lDSText, lTableName, "FP_Reissue", j);
                                lPaymentForm.PaymentForm = GetPaymentForm((string)GetDSValue(lDSText, lTableName, "FP_PaymentType", j));
                                lPaymentForm.Amount = new clsAmount((string)GetDSValue(lDSText, lTableName, "FP_CCAmountCurrency", j), (Decimal)GetDSValue(lDSText, lTableName, "FP_CCAmount", j));
                                if (lPaymentForm.PaymentForm == enuPaymentForm.CreditCard)
                                {
                                    clsCreditCard lCC = new clsCreditCard();
                                    lCC.Issuer = (string)GetDSValue(lDSText, lTableName, "FP_CCIssuer", j);
                                    lCC.Number = (string)GetDSValue(lDSText, lTableName, "FP_CCNumber", j);
                                    lCC.Expiration = MMyy2DateTime((string)GetDSValue(lDSText, lTableName, "FP_CCExpiration", j)).Value;
                                    lCC.Authorization = (string)GetDSValue(lDSText, lTableName, "FP_CCAuthorization", j);
                                    lPaymentForm.CreditCard = lCC;

                                    // If CC and Amount = 0 suppose whole Payment to CC
                                    if ((lPaymentForm.Amount.Amount == 0) && (lTotalCC == 0))
                                        lPaymentForm.Amount.Amount = lTotal;

                                    // Acumulate payments by CC
                                    lTotalCC += lPaymentForm.Amount.Amount;
                                }
                                else    // Cash
                                {
                                    lTotalCash = lPaymentForm.Amount.Amount;
                                    lItemCash = l;
                                }
                                lPaymentForm.Raw = (string)GetDSValue(lDSText, lTableName, "FP_Raw", j);

                                // Link Segments
                                lPaymentForm.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "FP_Segment", j), this.SegmentList);

                                // Link Pax
                                lPaymentForm.PaxList = lPaymentPaxList;

                                lPaymentFormList.Add(lPaymentForm);
                            }
                            // Adjust payment by Cash with remainding 
                            if (lItemCash >= 0)
                            {
                                if (lPaymentFormList[lItemCash].Amount.Amount == 0)
                                {
                                    lPaymentFormList[lItemCash].Amount.Amount = lTotal - lTotalCC;
                                }
                                else
                                {
                                    // Adjust payment by CC
                                    foreach (clsPaymentForm lclsPaymentForm in lPaymentFormList)
                                    {
                                        if ((lclsPaymentForm.PaymentForm == enuPaymentForm.CreditCard) && (lclsPaymentForm.Amount.Amount == lTotal))
                                        {
                                            lclsPaymentForm.Amount.Amount -= lTotalCash;
                                        }
                                    }
                                }
                            }
                        }
                        this.PaymentFormList = lPaymentFormList.ToArray();
                    }
                }
                */

            }
            catch (Exception Ex)
            {
                ObjectCreateFileBookingReaderException NewEx = new ObjectCreateFileBookingReaderException(string.Format(this.GetMessage("Error_BuildObject"), lStep), Ex);
                throw NewEx;
            }
        }

        private List<clsTourCode> GetTourCodeByTicket(DataSet pDSText, string pTableName, string pTicketNumber, List<clsSegment> pSegmentList)
        {
            List<clsTourCode> lclsTourCodeList = new List<clsTourCode>( );
            try
            {
                foreach (DataRow dtrIssue in pDSText.Tables[pTableName].Select("FT_TourCodeNumber = " + pTicketNumber))
                {
                    if (dtrIssue["FT_Text"].ToString() != string.Empty)
                    {
                        clsTourCode lclsTourCode = new clsTourCode();
                        lclsTourCode.Text = dtrIssue["FT_Text"].ToString();
                        lclsTourCode.Raw = dtrIssue["FT_Raw"].ToString();
                        lclsTourCode.SegmentList = pSegmentList.ToArray();
                        lclsTourCodeList.Add(lclsTourCode);
                    }
                }
            }
            catch (Exception Ex)
            {
                throw new ApplicationException(string.Format("Error getting TourCode for ticket from ticket number {0} to table {1}: ", pTicketNumber, pTableName), Ex);

            }
            return lclsTourCodeList;
        }

        private List<clsTicketingCarrier> GetTicketingCarrierByTicket(DataSet pDSText, string pTableName, string pTicketNumber, List<clsSegment> pSegmentList)
        {
            List<clsTicketingCarrier> lclsTicketingCarrierList = new List<clsTicketingCarrier>( );
            try
            {
                foreach(DataRow dtrIssue in pDSText.Tables[pTableName].Select("FV_TicketCarrierNumber = " + pTicketNumber))
                {
                    clsTicketingCarrier lclsTicketingCarrier = new clsTicketingCarrier( );
                    lclsTicketingCarrier.Text = dtrIssue["FV_Text"].ToString( );
                    lclsTicketingCarrier.Raw = dtrIssue["FV_Raw"].ToString( );
                    lclsTicketingCarrier.SegmentList = pSegmentList.ToArray();
                    lclsTicketingCarrierList.Add(lclsTicketingCarrier);
                }
            }
            catch(Exception Ex)
            {
                throw new ApplicationException(string.Format("Error getting TicketingCarrier for ticket from ticket number {0} to table {1}: ", pTicketNumber, pTableName), Ex);
            }

            return lclsTicketingCarrierList;
        }

        private List<clsFareCommission> GetFareCommissionByTicket(DataSet pDSText, string pTableName, string pTicketNumber, List<clsSegment> pSegmentList)
        {
            List<clsFareCommission> lclsFareCommissionList = new List<clsFareCommission>( );
            try
            {
                foreach(DataRow dtrIssue in pDSText.Tables[pTableName].Select("FM_TicketNumber = " + pTicketNumber))
                {
                    clsFareCommission lclsFareCommission = new clsFareCommission( );                    
                    lclsFareCommission.Text = dtrIssue["FM_Text"].ToString( );
                    lclsFareCommission.Raw = dtrIssue["FM_Raw"].ToString( );
                    lclsFareCommission.SegmentList = pSegmentList.ToArray();
                    lclsFareCommissionList.Add(lclsFareCommission);
                }
            }
            catch(Exception Ex)
            {
                throw new ApplicationException(string.Format("Error getting FareCommission for ticket from ticket number {0} to table {1}: ", pTicketNumber, pTableName), Ex);
            }

            return lclsFareCommissionList;
        }

        private List<clsOriginalIssue> GetIssueByTicket(DataSet pDSText, string pTableName, string pTicketNumber, List<clsSegment> pSegmentList)
        {
            List<clsOriginalIssue> lclsOriginalIssueList = new List<clsOriginalIssue>( );
            try
            {
                foreach(DataRow dtrIssue in pDSText.Tables[pTableName].Select("FO_TicketNumber = " + pTicketNumber))
                {
                    clsOriginalIssue lclsOriginalIssue = new clsOriginalIssue( );
                    lclsOriginalIssue.TicketSerieNumber = dtrIssue["FO_TicketSerieNumber"].ToString( );
                    lclsOriginalIssue.Text = dtrIssue["FO_Text"].ToString();
                    lclsOriginalIssue.Raw = dtrIssue["FO_Raw"].ToString( );
                    lclsOriginalIssue.SegmentList = pSegmentList.ToArray();
                    lclsOriginalIssueList.Add(lclsOriginalIssue);
                }
            }
            catch(Exception Ex)
            {
                throw new ApplicationException(string.Format("Error getting issueticket for Originalissue InExchange from ticket number {0} to table {1}: ", pTicketNumber, pTableName), Ex);
            }

            return lclsOriginalIssueList;
        }

        private List<clsTax> GetTaxByTicket(DataSet pDSText, string pTableName, string pSerie, string pTicketNumber, ref decimal pTotalLocal, ref decimal pTotalForeign)
        {
            Boolean ExistTaxInM2 = false;
            Boolean ExistTaxInM6 = false;
            //Decimal lTotalLocal = 0;
            //Decimal lTotalForeign = 0;
            List<clsTax> lTaxList =  new List<clsTax>();
            try
            {
                string TableName = pTableName + "M6";
                if(pDSText.Tables[TableName].Rows.Count > 0)
                {
                    if(pDSText.Tables[TableName].Rows[0]["T6_Code"].ToString( ) != string.Empty) 
                        ExistTaxInM6 = true;
                }

                TableName = pTableName + "M2";
                if(pDSText.Tables[TableName].Rows.Count > 0)
                {
                    if(pDSText.Tables[TableName].Rows[0]["T2_Code"].ToString( ) != string.Empty) 
                    ExistTaxInM2 = true;
                }

                if(ExistTaxInM2) //Take taxes from M2 and M6
                {
                    foreach(DataRow dtrTax2 in pDSText.Tables[TableName].Select("T2_TicketSerial = " + pSerie + " AND T2_TicketNumber = " + pTicketNumber))
                    {
                        if (dtrTax2["T2_Code"].ToString() != this.GenericTax)
                        {
                            if(dtrTax2["T2_Code"].ToString( ).Trim() != string.Empty)
                            {
                                clsTax lTax = new clsTax( );
                                lTax.IssueIdentifier = dtrTax2["T2_IssueIdentifier"].ToString( );
                                lTax.Indicator = dtrTax2["T2_Indicator"].ToString( );
                                lTax.Airport = dtrTax2["T2_Airport"].ToString( );
                                lTax.Amount = new clsAmount(dtrTax2["T2_Currency"].ToString( ), decimal.Parse(dtrTax2["T2_Amount"].ToString( )));
                                lTax.Code = dtrTax2["T2_Code"].ToString( );
                                lTax.Nature = dtrTax2["T2_Nature"].ToString( );
                                lTax.IsLocal = this.IsLocalTax(lTax.Code);
                                lTax.Raw = dtrTax2["T2_Raw"].ToString( );
                                if(lTax.IsLocal)
                                    pTotalLocal += lTax.Amount.Amount;
                                else
                                    pTotalForeign += lTax.Amount.Amount;

                                lTaxList.Add(lTax);
                            }
                        }
                        else
                        {
                            string Associations = dtrTax2["T2_RelationWithCalculation"].ToString();
                            if(Associations != string.Empty)
                            {
                                TableName = pTableName + "M6";
                                // Get list of associations
                                List<string> llTaxAssoc = new List<string>( );
                                for(int i = 0; i < Associations.Length / 2; i++)
                                {
                                    llTaxAssoc.Add(Associations.Substring(i * 2, 2));
                                }

                                foreach(DataRow dtrTax6 in pDSText.Tables[TableName].Rows) // .Select("T6_Index = " + dtrTax2["T2_RelationWithCalculation"]))
                                {
                                    if(llTaxAssoc.Contains((int.Parse(dtrTax6["AutoLine"].ToString( )) + 1).ToString().PadLeft(2, '0')))
                                    {
                                        if(ExistTaxInM6)
                                        {
                                            clsTax lTax = new clsTax( );
                                            lTax.IssueIdentifier = dtrTax6["T6_IssueIdentifier"].ToString( );
                                            lTax.Indicator = dtrTax6["T6_Indicator"].ToString( );
                                            lTax.Airport = dtrTax6["T6_Airport"].ToString( );
                                            lTax.Amount = new clsAmount(dtrTax6["T6_Currency"].ToString( ), decimal.Parse(dtrTax6["T6_Amount"].ToString( )));
                                            lTax.Code = dtrTax6["T6_Code"].ToString( );
                                            lTax.Nature = dtrTax6["T6_Nature"].ToString( );
                                            lTax.IsLocal = this.IsLocalTax(lTax.Code);
                                            lTax.Raw = dtrTax6["T6_Raw"].ToString( );
                                            if(lTax.IsLocal)
                                                pTotalLocal += lTax.Amount.Amount;
                                            else
                                                pTotalForeign += lTax.Amount.Amount;

                                            lTaxList.Add(lTax);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else //Take taxes from M5
                {
                }
            }
            catch(Exception Ex)
            {
                throw new ApplicationException(string.Format("Error getting tax for ticket from ticket number {0} to table {1}: ", pSerie + pTicketNumber, pTableName), Ex);
            }
            return lTaxList;
        }

        private clsPax[] GetListPax(clsPax[] pclsPax, string pRelationWithPax)
        {
            
            // Get list of associations
            List<string> llPaxAssoc = new List<string>( );
            for(int i = 0; i < pRelationWithPax.Length / 2; i++)
            {
                llPaxAssoc.Add(pRelationWithPax.Substring(i * 2, 2));
            }

            List<clsPax> llPax = new List<clsPax>( );
            if(pRelationWithPax.Length > 0)
            {                
                // Create Pax List
                foreach(clsPax lPax in pclsPax)
                    if(llPaxAssoc.Contains(lPax.Number.ToString( ).PadLeft(2, '0')))
                        llPax.Add(lPax);
            }
            return llPax.ToArray( );
        }

        private DataRow[] GetDataRowByTicket(DataSet pDSText, string pTableName, string pSerial, string pTicketNumber)
        {
            DataRow[] dtrTicket = null;
            try
            {
                dtrTicket = pDSText.Tables[pTableName].Select("T_Serial = " + pSerial + " AND T_Number = " + pTicketNumber);
            }
            catch(Exception Ex)
            {
                throw new ApplicationException(string.Format("Error getting ticket for fare from ticket number {0} to table {1}: ", pSerial + pTicketNumber, pTableName), Ex);                
            }
            return dtrTicket;
        }

        /// <summary>
        /// Add remarks by type and Association
        /// </summary>
        /// <param name="plRemark">Remark List</param>
        /// <param name="pDTRemark">Remarks DataTable</param>
        /// <param name="pType">Remark's type</param>
        /// <param name="pRemarkAssoc">Remark's association list</param>
        private void AddRemarks(List<clsRemark> plRemark, DataTable pDTRemark, string pType, string pRemarkAssoc)
        {
            if (pRemarkAssoc.Length > 0)
            {
                // Get list of associations
                List<string> llRemarkAssoc = new List<string>();
                for (int i = 0; i < pRemarkAssoc.Length / 2; i++)
                {
                    llRemarkAssoc.Add(pRemarkAssoc.Substring(i * 2, 2));
                }

                // Add Remarks to list
                foreach (DataRow ldr in pDTRemark.Rows)
                {
                    if(((string)ldr["RM_Type"] == pType) && (llRemarkAssoc.Contains((string)ldr["RM_RemarkNumber"])))
                    {
                        // Items
                        clsRemark lRemark = new clsRemark();
                        lRemark.Type = (string)ldr["RM_Type"];
                        lRemark.Text = (string)ldr["RM_AssociateText"];
                        lRemark.Raw = (string)ldr["RM_Raw"];

                        // Link Segments
                        plRemark.Add(lRemark);
                    }
                }
            }
        }

        /// <summary>
        /// Get array of segments from AssociatedList
        /// </summary>
        /// <param name="clsSegment">Segment List</param>
        /// <param name="lRelationWithSegment">Relation List</param>
        /// <returns></returns>
        private clsSegment[] GetListSegments(clsSegment[] pclsSegmentList, string pRelationWithSegment)
        {
            List<clsSegment> llSegment = new List<clsSegment>();

            if (pRelationWithSegment.Length > 0)
            {
                // Get list of associations
                List<string> llSegmentAssoc = new List<string>();
                for (int i = 0; i < pRelationWithSegment.Length / 2; i++)
                {
                    llSegmentAssoc.Add(pRelationWithSegment.Substring(i*2, 2));
                }

                // Create Segment List
                foreach (clsSegment lSegment in pclsSegmentList)
	            {
            		 if (llSegmentAssoc.Contains(lSegment.Number.ToString().PadLeft(2, '0')))
                     {
                         llSegment.Add(lSegment);
                     }
	            }
            }

            return llSegment.ToArray();
        }

        /// <summary>
        /// Find s segment by segment's number
        /// </summary>
        /// <param name="pSegmentListCollection">Segment list</param>
        /// <param name="pNumber">Segment number</param>
        /// <returns></returns>
        private clsSegment[] FindSegmentByNumber(clsSegment[] pSegmentListCollection, int pNumber, Boolean pOnlySurface, enuSegmentType pType)
        {
            List<clsSegment> lSegment = new List<clsSegment>();
            for (int k = 0; k < pSegmentListCollection.Length; k++)
                if (pSegmentListCollection[k].Number == pNumber)
                {
                    if ((pOnlySurface) && (!pSegmentListCollection[k].Surface))
                        continue;
                    if (pType != enuSegmentType.NoApply)
                    {
                        if (pSegmentListCollection[k].Type == pType)
                            lSegment.Add(pSegmentListCollection[k]);
                    }
                    else
                        lSegment.Add(pSegmentListCollection[k]);
                }
            return lSegment.ToArray();
        }

        /// <summary>
        /// Get list of items that fit with all Pax and Current Pax (Index)
        /// </summary>
        /// <param name="pDataSet">DataSet to process</param>
        /// <param name="pTableName">Table Name</param>
        /// <param name="pCurrentIndex">Current index (broken file)</param>
        /// <param name="pColumnToEvaluate">Current index (broken file)</param>
        /// <returns></returns>
        private List<int> GetItemsByPax(DataSet pDataSet, string pTableName, int pCurrentIndex, string pColumnToEvaluate)
        {
            List<int> lList = null;
            try
            {
                lList = new List<int>();
                int lIndex = 0;

                // loop for table
                for (int i = 0; i < pDataSet.Tables[pTableName].Rows.Count; i++)
                {
                    lIndex = (int)pDataSet.Tables[pTableName].Rows[i][pColumnToEvaluate];
                    if ((lIndex == 0) || (lIndex == pCurrentIndex))
                        lList.Add(i);
                }
            }
            catch (Exception Ex)
            {
                throw new ApplicationException(string.Format("Error getting items for index {0} from table {1} column {2}: ", pCurrentIndex, pTableName, pColumnToEvaluate), Ex);
            }

            return lList;
        }

        /// <summary>
        /// Get SegmentType enum item
        /// </summary>
        /// <param name="pValue"></param>
        /// <returns></returns>
        private enuSegmentType GetSegmentType(string pValue)
        {
            switch (pValue)
            {
                case "H"    :   return enuSegmentType.Ticketed;
                case "U"    :   return enuSegmentType.Unticketed;
                default     :   return enuSegmentType.Other;
            }
        }

        /// <summary>
        /// Get PaymentForm enum item
        /// </summary>
        /// <param name="pValue"></param>
        /// <returns></returns>
        private enuPaymentForm GetPaymentForm(string pValue)
        {
            switch (pValue)
            {
                case "CASH": return enuPaymentForm.Cash;
                case "CA": return enuPaymentForm.Cash;
                case "CH": return enuPaymentForm.Check;
                case "CC": return enuPaymentForm.CreditCard;
                default: return enuPaymentForm.Other;
            }
        }

        /// <summary>
        /// Get SegmentModificationIndicator enum item
        /// </summary>
        /// <param name="pValue"></param>
        /// <returns></returns>
        private enuSegmentModificationIndicator GetSegmentModificationIndicator(string pValue)
        {
            switch (pValue)
            {
                case "N": return enuSegmentModificationIndicator.New;
                case "M": return enuSegmentModificationIndicator.Modified;
                case "U": return enuSegmentModificationIndicator.Unchanged;
                case "X": return enuSegmentModificationIndicator.NoAvailable;
                default: return enuSegmentModificationIndicator.Other;
            }
        }

        /// <summary>
        /// Get SegmentStepOver enum item
        /// </summary>
        /// <param name="pValue"></param>
        /// <returns></returns>
        private enuSegmentStepOver GetSegmentStepOver(string pValue)
        {
            switch (pValue)
            {
                case "X": return enuSegmentStepOver.NoPermitted;
                case "O": return enuSegmentStepOver.Permitted;
                default: return enuSegmentStepOver.Other;
            }
        }

        /// <summary>
        /// Ajust Arrival Date
        /// </summary>
        /// <param name="pDate">disajusted date</param>
        /// <param name="pAdjust">Ajust to apply</param>
        private DateTime? AjustArrivalDate(DateTime? pDate, int pAdjust)
        {
            if (!pDate.HasValue)
                return null;
            if (pAdjust < 4)
                return pDate.Value.AddDays(pAdjust);
            else
                return pDate.Value.AddDays(3 - pAdjust);
        }

        /// <summary>
        /// Fill DataSet with Test data
        /// </summary>
        public override DataSet FillTestData()
        {
            string lTableName = string.Empty;
            try
            {
                // Instanciate TextReader
                TReader lTextReader = new TReader();
                lTextReader.FileTemplate = this.TemplateFile;

                // Get DataSet
                DataSet lDS;
                DataRow lDR;
                lDS = lTextReader.CreateDataSet();

                //// 1. FileHeader
                //lTableName = "Raw_FileHeader";
                //lDR = lDS.Tables[lTableName].NewRow();
                //lDR["G_Index"] = 4;
                //lDS.Tables[lTableName].Rows.Add(lDR);

                // 2. File
                lTableName = "File";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["F_Input"] = "";
                lDR["F_Version"] = 17;
                lDR["F_Delimiter"] = "/";
                lDR["F_Type"] = "AIR";
                lDR["F_DateAIR"] = "05AUG";
                lDR["F_Raw"] = "AA05AUG1648M01170079780056                 76 50371 1  JSAFYN        611111100000110000 24YB * 34 68B9FD            05AUG 145524YB * 34   00030DECBOGBOGOTA           BOGBOGOTA           003003003004003002013017000000  03 164805AUG";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 3. Booking
                lTableName = "Booking";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["B_PNR"] = "JSAFYN";
                lDR["B_Signin"] = "";
                lDR["B_OfficeId"] = "";
                lDR["B_OfficeIATA"] = "";
                lDR["B_NPax"] = 3;
                lDR["B_DatePNR"] = "05AUG";
                lDR["B_DateChg"] = "05AUG";
                lDR["B_Raw"] = "AA05AUG1648M01170079780056                 76 50371 1  JSAFYN        611111100000110000 24YB * 34 68B9FD            05AUG 145524YB * 34   00030DECBOGBOGOTA           BOGBOGOTA           003003003004003002013017000000  03 164805AUG";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 4. Itinerary
                lTableName = "Itinerary";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["S_Number"] = 1;
                lDR["S_TattooNumber"] = 1;
                lDR["S_Type"] = "H";
                lDR["S_Surface"] = false;
                lDR["S_Open"] = false;
                lDR["S_Modification"] = "";
                lDR["S_Stopover"] = "";                    
                lDR["S_Origin"] = "BOG";
                lDR["S_OriginName"] = "BOGOTA";
                lDR["S_Destination"] = "MTR";
                lDR["S_DestinationName"] = "MONTERIA";
                lDR["S_Airline"] = "AV";
                lDR["S_Flight"] = "8506";
                lDR["S_ClassService"] = "X";
                lDR["S_ClassBooking"] = "X";
                lDR["S_DepartureDate"] = "30DEC";
                lDR["S_DepartureTime"] = "0845";
                lDR["S_ArrivalTime"] = "1005";
                lDR["S_ArrivalDateChange"] = 0;
                lDR["S_Status"] = "";
                lDR["S_StatusPNR"] = "HK";
                lDR["S_Meal"] = "B";
                lDR["S_Stops"] = 0;
                lDR["S_Equiment"] = "100";
                lDR["S_Entertainment"] = "";
                lDR["S_CommuterAirline"] = "";
                lDR["S_Baggage"] = "20K";
                lDR["S_CheckinTerminal"] = "";
                lDR["S_CheckinTime"] = "";
                lDR["S_ElectronicTicket"] = "ET";        
                lDR["S_FlightDuration"] = "1.20";
                lDR["S_NoSmoking"] = "N";
                lDR["S_TourSegment"] = "";
                lDR["S_Mileage"] = 304;
                lDR["S_Flown"] = false;
                lDR["S_Raw"] = "M3011 0HK30DECAIRNBOGBOGOTA           MTRMONTERIA         AV 8506X 0845 1005  1.20   B   000                  AV100000304      00TERMINAL 2                                                       0                                     1002008SFIR24  ";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["S_Number"] = 2;
                lDR["S_TattooNumber"] = 2;
                lDR["S_Type"] = "H";
                lDR["S_Surface"] = false;
                lDR["S_Open"] = false;
                lDR["S_Modification"] = "";
                lDR["S_Stopover"] = "O";
                lDR["S_Origin"] = "MTR";
                lDR["S_OriginName"] = "MONTERIA";
                lDR["S_Destination"] = "BOG";
                lDR["S_DestinationName"] = "BOGOTA";
                lDR["S_Airline"] = "AV";
                lDR["S_Flight"] = "8509";
                lDR["S_ClassService"] = "X";
                lDR["S_ClassBooking"] = "X";
                lDR["S_DepartureDate"] = "13JAN";
                lDR["S_DepartureTime"] = "1705";
                lDR["S_ArrivalTime"] = "1820";
                lDR["S_ArrivalDateChange"] = 0;
                lDR["S_Status"] = "";
                lDR["S_StatusPNR"] = "HK";
                lDR["S_Meal"] = "B";
                lDR["S_Stops"] = 0;
                lDR["S_Equiment"] = "100";
                lDR["S_Entertainment"] = "";
                lDR["S_CommuterAirline"] = "";
                lDR["S_Baggage"] = "20K";
                lDR["S_CheckinTerminal"] = "TERMINAL 2";
                lDR["S_CheckinTime"] = "";
                lDR["S_ElectronicTicket"] = "ET";               
                lDR["S_FlightDuration"] = "1.15";
                lDR["S_NoSmoking"] = "N";
                lDR["S_TourSegment"] = "";
                lDR["S_Mileage"] = 304;
                lDR["S_Flown"] = false;
                lDR["S_Raw"] = "M3021 0HK13JANAIRNMTRMONTERIA         BOGBOGOTA           AV 8509X 1705 1820  1.15   B   000                  AV100000304      00                              TERMINAL 2                         0                                     1002009SFIR24  ";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 5. Pax
                lTableName = "Pax";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["P_Index"] = 1;
                lDR["P_GCNumber"] = 1;
                lDR["P_Number"] = 1;
                lDR["P_Infant"] = false;
                lDR["P_Type"] = "";
                lDR["P_LastName"] = "KOLLER";
                lDR["P_FirstName"] = "JOHANN MR";
                lDR["P_ContactInfo"] = "";
                lDR["P_RelationWithSegment"] = "010203";
                lDR["P_RelationWithTicket"] = "01";
                lDR["P_RelationWithRemarkitinerary"] = "01020304050607080910111213";
                lDR["P_RelationWithRemarkBilling"] = "0102030405060708091011121314151617";
                lDR["P_RelationWithRemarkInterface"] = "";
                lDR["P_Raw"] = @"M101KOLLER/JOHANN MR                                                                                                        031 01131700  ";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["P_Index"] = 2;
                lDR["P_GCNumber"] = 2;
                lDR["P_Number"] = 2;
                lDR["P_Infant"] = false;
                lDR["P_Type"] = "";
                lDR["P_LastName"] = "GONZALEZ";
                lDR["P_FirstName"] = "ANA MARIA MRS";
                lDR["P_ContactInfo"] = @"";
                lDR["P_RelationWithSegment"] = "010203";
                lDR["P_RelationWithTicket"] = "02";
                lDR["P_RelationWithRemarkitinerary"] = "01020304050607080910111213";
                lDR["P_RelationWithRemarkBilling"] = "0102030405060708091011121314151617";
                lDR["P_RelationWithRemarkInterface"] = "";
                lDR["P_Raw"] = @"M102GONZALEZ/ANA MARIA MRS                                                                                                  031 01131700  ";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["P_Index"] = 3;
                lDR["P_GCNumber"] = 3;
                lDR["P_Number"] = 3;
                lDR["P_Infant"] = false;
                lDR["P_Type"] = "";
                lDR["P_LastName"] = "GONZALEZ";
                lDR["P_FirstName"] = "JERONIMO CNN";
                lDR["P_ContactInfo"] = @"";
                lDR["P_RelationWithSegment"] = "010203";
                lDR["P_RelationWithTicket"] = "03";
                lDR["P_RelationWithRemarkitinerary"] = "01020304050607080910111213";
                lDR["P_RelationWithRemarkBilling"] = "0102030405060708091011121314151617";
                lDR["P_RelationWithRemarkInterface"] = "";
                lDR["P_Raw"] = @"M103GONZALEZ/JERONIMO CNN                                                                                                   031 01131700  ";
                lDS.Tables[lTableName].Rows.Add(lDR);

                /*
                // 6. Special Service Request
                lTableName = "SpecialServiceRequest";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["SS_Index"] = 0;
                lDR["SS_Code"] = "NOSM";
                lDR["SS_Airline"] = "IB";
                lDR["SS_StatusCode"] = "HK";
                lDR["SS_Number"] = 1;
                lDR["SS_Text"] = "NO SMOKING ZONE";
                lDR["SS_Segment"] = "";
                lDR["SS_Pax"] = @"";
                lDR["SS_Raw"] = @"SSR NOSM IB  HK1/NO SMOKING;P1-3";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["SS_Index"] = 2;
                lDR["SS_Code"] = "CHLD";
                lDR["SS_Airline"] = "IB";
                lDR["SS_StatusCode"] = "HK";
                lDR["SS_Number"] = 1;
                lDR["SS_Text"] = "19APR04";
                lDR["SS_Segment"] = "";
                lDR["SS_Pax"] = @"3";
                lDR["SS_Raw"] = @"SSR CHLD IB  HK1/19APR04;P2";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 7. ClientBillingAddress
                lTableName = "ClientBillingAddress";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["AB_Index"] = 1;
                lDR["AB_Text"] = "CRA. 9 73-44 PISO 3RO";
                lDR["AB_Pax"] = "1-2";
                lDR["AB_Raw"] = "ABCRA. 9 73-44 PISO 3RO;P1-2";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["AB_Index"] = 2;
                lDR["AB_Text"] = "CRA. 9 73-44 PISO 3RO";
                lDR["AB_Pax"] = "1-2";
                lDR["AB_Raw"] = "ABCRA. 9 73-44 PISO 3RO;P1-2";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["AB_Index"] = 4;
                lDR["AB_Text"] = "CRA. 7 116-44 PISO 5TO";
                lDR["AB_Pax"] = "3-4";
                lDR["AB_Raw"] = "ABCRA. 7 116-44 PISO 5TO;P3";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 8. AddressForMail
                lTableName = "AddressForMail";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["AM_Index"] = 1;
                lDR["AM_Text"] = "chavarro@amadeus.com";
                lDR["AM_Pax"] = "1";
                lDR["AM_Raw"] = "AMchavarro@amadeus.com;P1";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["AM_Index"] = 4;
                lDR["AM_Text"] = "chavarro.nancy@amadeus.com";
                lDR["AM_Pax"] = "3";
                lDR["AM_Raw"] = "AMchavarro.nancy@amadeus.com;P3";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 9. MiscellaneousInformation
                lTableName = "MiscellaneousInformation";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["FZ_Index"] = 2;
                lDR["FZ_Type"] = "FZ";
                lDR["FZ_Text"] = "MISCELLANEOUS REMARKS";
                lDR["FZ_Segment"] = "5";
                lDR["FZ_Pax"] = "2-3";
                lDR["FZ_Raw"] = "FZMISCELLANEOUS REMARKS;S5;P2-3";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["FZ_Index"] = 4;
                lDR["FZ_Type"] = "FZ";
                lDR["FZ_Text"] = "MISCELLANEOUS REMARKS";
                lDR["FZ_Segment"] = "5";
                lDR["FZ_Pax"] = "2-3";
                lDR["FZ_Raw"] = "FZMISCELLANEOUS REMARKS;S5;P2-3";
                lDS.Tables[lTableName].Rows.Add(lDR);
                */ 

                // 10. Fare
                lTableName = "Fare";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["FA_Index"] = 1;
                lDR["FA_IssueIdentifier"] = "";
                lDR["FA_FareCurrency"] = "VEF";
                lDR["FA_TotalCurrency"] = "VEF";
                lDR["FA_IsLocal"] = true;
                lDR["FA_Fare"] = 438000;
                lDR["FA_EquFareCurrency"] = "";
                lDR["FA_EquFare"] = 0;
                lDR["FA_Total"] = 729860;
                lDR["FA_Rate1"] = 0;
                lDR["FA_Rate2"] = 0;
                lDR["FA_RelationWithCalculation"] = "01";
                lDR["FA_Raw"] = "M201ADT31570776324  2             COP  438000   97760YS   21100CO  173000YQ COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200050";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["FA_Index"] = 2;
                lDR["FA_IssueIdentifier"] = "";
                lDR["FA_FareCurrency"] = "VEF";
                lDR["FA_TotalCurrency"] = "VEF";
                lDR["FA_IsLocal"] = true;
                lDR["FA_Fare"] = 438000;
                lDR["FA_EquFareCurrency"] = "";
                lDR["FA_EquFare"] = 0;
                lDR["FA_Total"] = 729860;
                lDR["FA_Rate1"] = 0;
                lDR["FA_Rate2"] = 0;
                lDR["FA_RelationWithCalculation"] = "01";
                lDR["FA_Raw"] = "M202ADT31570776420  2             COP  438000   97760YS   21100CO  173000YQ COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200060";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["FA_Index"] = 3;
                lDR["FA_IssueIdentifier"] = "";
                lDR["FA_FareCurrency"] = "VEF";
                lDR["FA_TotalCurrency"] = "VEF";
                lDR["FA_IsLocal"] = true;
                lDR["FA_Fare"] = 438000;
                lDR["FA_EquFareCurrency"] = "";
                lDR["FA_EquFare"] = 0;
                lDR["FA_Total"] = 729860;
                lDR["FA_Rate1"] = 0;
                lDR["FA_Rate2"] = 0;
                lDR["FA_RelationWithCalculation"] = "02";
                lDR["FA_Raw"] = "M203C0431570776523  2             COP  438000   97760YS   21100CO  173000YQ COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200070";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 11. Ticket
                lTableName = "Ticket";
                lDR = lDS.Tables[lTableName].NewRow();
                // T1
                lDR["Code"] = 1;
                lDR["T_Index"] = 1;
                lDR["T_Airline"] = 0;
                lDR["T_CodeAirline"] = "AV";
                lDR["T_Serial"] = 9602;
                lDR["T_Number"] = 820005;
                lDR["T_Conjuntion"] = 1;
                lDR["T_Voided"] = false;
                lDR["T_DateVoid"] = "";
                lDR["T_SignInVoided"] = "";
                lDR["T_SignIn"] = "";
                lDR["T_OfficeId"] = "";
                lDR["T_OfficeIATA"] = "";
                lDR["T_RelationWithPax"] = "01";
                lDR["T_Raw"] = "M50101  AV#9602820005/  17520/COP  438000/ 194100/D97760/ONE/CCVI4182070301714809 1.1KOLLER JOHANN MR/1/D/E";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                // T2
                lDR["Code"] = 2;
                lDR["T_Index"] = 2;
                lDR["T_Airline"] = 0;
                lDR["T_CodeAirline"] = "AV";
                lDR["T_Serial"] = 9602;
                lDR["T_Number"] = 820005;
                lDR["T_Conjuntion"] = 1;
                lDR["T_Voided"] = false;
                lDR["T_DateVoid"] = "";
                lDR["T_SignInVoided"] = "";
                lDR["T_SignIn"] = "";
                lDR["T_OfficeId"] = "";
                lDR["T_OfficeIATA"] = "";
                lDR["T_RelationWithPax"] = "02";
                lDR["T_Raw"] = "M50202  AV#9602820006/  17520/COP  438000/ 194100/D97760/ONE/CCVI4182070301714809 2.1GONZALEZ ANA MARIA MRS/1/D/E";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                // T3
                lDR["Code"] = 3;
                lDR["T_Index"] = 4;
                lDR["T_Airline"] = 0;
                lDR["T_CodeAirline"] = "AV";
                lDR["T_Serial"] = 9602;
                lDR["T_Number"] = 820005;
                lDR["T_Conjuntion"] = 1;
                lDR["T_Voided"] = false;
                lDR["T_DateVoid"] = "";
                lDR["T_SignInVoided"] = "";
                lDR["T_SignIn"] = "";
                lDR["T_OfficeId"] = "";
                lDR["T_OfficeIATA"] = "";
                lDR["T_RelationWithPax"] = "03";
                lDR["T_Raw"] = "M50303  AV#9602820007/  17520/COP  438000/ 194100/D97760/ONE/CCVI4182070301714809 3.1GONZALEZ JERONIMO CNN CHD/1/D/E";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 13. TaxM5
                lTableName = "TaxM5";
                // M501
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 194100;
                lDR["TA_Code"] = "ZZ";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M50101  AV#9602820005/  17520/COP  438000/ 194100/D97760/ONE/CCVI4182070301714809 1.1KOLLER JOHANN MR/1/D/E";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 97760;
                lDR["TA_Code"] = "YS";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M50101  AV#9602820005/  17520/COP  438000/ 194100/D97760/ONE/CCVI4182070301714809 1.1KOLLER JOHANN MR/1/D/E";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // M502
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 194100;
                lDR["TA_Code"] = "ZZ";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M50202  AV#9602820006/  17520/COP  438000/ 194100/D97760/ONE/CCVI4182070301714809 2.1GONZALEZ ANA MARIA MRS/1/D/E";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 97760;
                lDR["TA_Code"] = "YS";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M50202  AV#9602820006/  17520/COP  438000/ 194100/D97760/ONE/CCVI4182070301714809 2.1GONZALEZ ANA MARIA MRS/1/D/E";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // M503
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 5;
                lDR["AutoLine"] = 3;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 194100;
                lDR["TA_Code"] = "ZZ";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M50303  AV#9602820007/  17520/COP  438000/ 194100/D97760/ONE/CCVI4182070301714809 3.1GONZALEZ JERONIMO CNN CHD/1/D/E";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 6;
                lDR["AutoLine"] = 3;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 97760;
                lDR["TA_Code"] = "YS";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M50303  AV#9602820007/  17520/COP  438000/ 194100/D97760/ONE/CCVI4182070301714809 3.1GONZALEZ JERONIMO CNN CHD/1/D/E";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 14. TaxM2
                lTableName = "TaxM2";
                // M201
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 97760;
                lDR["TA_Code"] = "YS";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M201ADT31570776324  2             COP  438000   97760YS   21100CO  173000XT COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200050";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 21100;
                lDR["TA_Code"] = "CO";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M201ADT31570776324  2             COP  438000   97760YS   21100CO  173000XT COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200050";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 173000;
                lDR["TA_Code"] = "XT";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M201ADT31570776324  2             COP  438000   97760YS   21100CO  173000XT COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200050";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // M202
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 97760;
                lDR["TA_Code"] = "YS";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M202ADT31570776420  2             COP  438000   97760YS   21100CO  173000XT COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200060";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 5;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 21100;
                lDR["TA_Code"] = "CO";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M202ADT31570776420  2             COP  438000   97760YS   21100CO  173000XT COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200060";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 6;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 173000;
                lDR["TA_Code"] = "XT";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M202ADT31570776420  2             COP  438000   97760YS   21100CO  173000XT COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200060";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // M203
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 7;
                lDR["AutoLine"] = 3;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 97760;
                lDR["TA_Code"] = "YS";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M203C0431570776523  2             COP  438000   97760YS   21100CO  173000XT COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200070";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 8;
                lDR["AutoLine"] = 3;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 21100;
                lDR["TA_Code"] = "CO";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M203C0431570776523  2             COP  438000   97760YS   21100CO  173000XT COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200070";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 9;
                lDR["AutoLine"] = 3;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 173000;
                lDR["TA_Code"] = "XT";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M203C0431570776523  2             COP  438000   97760YS   21100CO  173000XT COP  729860                                               4    17520   438000  D  291860               BOG  NM24YB A 34 24YB A 34  563518        0811  0201AV96028200070";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 15. TaxM6
                lTableName = "TaxM6";
                // M601
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 100000;
                lDR["TA_Code"] = "YQ";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M6ADT1   BOG AV MTR219000XECONO7 AV BOG219000XECONO7 COP438000END ROE1.00 PD 71520YS59100CO57300DG47800YQ XT 21100CO100000YQ73000DZ";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = "";
                lDR["TA_Indicator"] = "";
                lDR["TA_Currency"] = "";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 73000;
                lDR["TA_Code"] = "DZ";
                lDR["TA_Nature"] = "";
                lDR["TA_Raw"] = "M6ADT1   BOG AV MTR219000XECONO7 AV BOG219000XECONO7 COP438000END ROE1.00 PD 71520YS59100CO57300DG47800YQ XT 21100CO100000YQ73000DZ";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 16. Remarks
                lTableName = "Remarks";
                // M7
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["RM_Index"] = 1;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "01";
                lDR["RM_AssociateText"] = "FELIZ VIAJE";
                lDR["RM_Raw"] = "M701FELIZ VIAJE";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["RM_Index"] = 2;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "02";
                lDR["RM_AssociateText"] = "RECONFIRMAR SU REGRESO O CONEXIONES";
                lDR["RM_Raw"] = "M702RECONFIRMAR SU REGRESO O CONEXIONES";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["RM_Index"] = 3;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "03";
                lDR["RM_AssociateText"] = "72 HORAS ANTES DE SU VUELO";
                lDR["RM_Raw"] = "M70372 HORAS ANTES DE SU VUELO";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["RM_Index"] = 4;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "04";
                lDR["RM_AssociateText"] = "VI 4182 0703 0171 4809/0811  12 CUOTAS";
                lDR["RM_Raw"] = "M704 VI 4182 0703 0171 4809/0811  12 CUOTAS";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 5;
                lDR["RM_Index"] = 5;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "05";
                lDR["RM_AssociateText"] = "-*-*-* TARIFA ADMINISTRATIVA *-*-*";
                lDR["RM_Raw"] = "M705-*-*-* TARIFA ADMINISTRATIVA *-*-*";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 6;
                lDR["RM_Index"] = 6;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "06";
                lDR["RM_AssociateText"] = "RESOLUCION 03596  UAEAC";
                lDR["RM_Raw"] = "M706      RESOLUCION 03596  UAEAC";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 7;
                lDR["RM_Index"] = 7;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "07";
                lDR["RM_AssociateText"] = "BOLETO NACIONAL";
                lDR["RM_Raw"] = "M707          BOLETO NACIONAL";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 8;
                lDR["RM_Index"] = 8;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "08";
                lDR["RM_AssociateText"] = "";
                lDR["RM_Raw"] = "M708";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 9;
                lDR["RM_Index"] = 9;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "09";
                lDR["RM_AssociateText"] = "TARIFA ADMINISTRATIVA      COP 24943";
                lDR["RM_Raw"] = "M709 TARIFA ADMINISTRATIVA      COP 24943";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 10;
                lDR["RM_Index"] = 10;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "10";
                lDR["RM_AssociateText"] = "IVA TARIFA ADMINISTRATIVA  COP 3990.88";
                lDR["RM_Raw"] = "M710 IVA TARIFA ADMINISTRATIVA  COP 3990.88";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 11;
                lDR["RM_Index"] = 11;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "11";
                lDR["RM_AssociateText"] = "TOTAL A PAGAR  TA          COP 28933.88";
                lDR["RM_Raw"] = "M711 TOTAL A PAGAR  TA          COP 28933.88";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 12;
                lDR["RM_Index"] = 12;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "12";
                lDR["RM_AssociateText"] = "-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*";
                lDR["RM_Raw"] = "M712-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 13;
                lDR["RM_Index"] = 13;
                lDR["RM_Type"] = "M7";
                lDR["RM_RemarkNumber"] = "13";
                lDR["RM_AssociateText"] = "TARIFA SOLICITADA  INDIVIDUAL...   SON 3**************";
                lDR["RM_Raw"] = "M713   TARIFA SOLICITADA  INDIVIDUAL...   SON 3**************";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // M8
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 14;
                lDR["RM_Index"] = 14;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "01";
                lDR["RM_AssociateText"] = "TA";
                lDR["RM_Raw"] = "M801TA";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 15;
                lDR["RM_Index"] = 15;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "02";
                lDR["RM_AssociateText"] = "TIPO DE DOCUMENTO / 1";
                lDR["RM_Raw"] = "M802 TIPO DE DOCUMENTO / 1";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 16;
                lDR["RM_Index"] = 16;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "03";
                lDR["RM_AssociateText"] = "CLIENTE / 9001629794";
                lDR["RM_Raw"] = "M803 CLIENTE / 9001629794";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 17;
                lDR["RM_Index"] = 17;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "04";
                lDR["RM_AssociateText"] = "CENTRO DE COSTO /";
                lDR["RM_Raw"] = "M804 CENTRO DE COSTO / ";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 18;
                lDR["RM_Index"] = 18;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "05";
                lDR["RM_AssociateText"] = "CODIGO DEL EMPLEADO /";
                lDR["RM_Raw"] = "M805 CODIGO DEL EMPLEADO / ";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 19;
                lDR["RM_Index"] = 19;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "06";
                lDR["RM_AssociateText"] = "RAZON DE VIAJE /";
                lDR["RM_Raw"] = "M806 RAZON DE VIAJE /";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 20;
                lDR["RM_Index"] = 20;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "07";
                lDR["RM_AssociateText"] = "TARIFA DE REFERENCIA /";
                lDR["RM_Raw"] = "M807 TARIFA DE REFERENCIA / ";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 21;
                lDR["RM_Index"] = 21;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "08";
                lDR["RM_AssociateText"] = "ORDEN DE SERVICIO /";
                lDR["RM_Raw"] = "M808 ORDEN DE SERVICIO /";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 22;
                lDR["RM_Index"] = 22;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "09";
                lDR["RM_AssociateText"] = "DESTINO / NACIONAL";
                lDR["RM_Raw"] = "M809 DESTINO / NACIONAL";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 23;
                lDR["RM_Index"] = 23;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "09";
                lDR["RM_AssociateText"] = "DESTINO / NACIONAL";
                lDR["RM_Raw"] = "M809 DESTINO / NACIONAL";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 24;
                lDR["RM_Index"] = 24;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "10";
                lDR["RM_AssociateText"] = "TIPO DE VIAJE / COUNTER VACACIONAL";
                lDR["RM_Raw"] = "M810 TIPO DE VIAJE / COUNTER VACACIONAL";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 25;
                lDR["RM_Index"] = 25;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "11";
                lDR["RM_AssociateText"] = "CODIGO COMISION /";
                lDR["RM_Raw"] = "M811 CODIGO COMISION /";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 26;
                lDR["RM_Index"] = 26;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "12";
                lDR["RM_AssociateText"] = "FECHA DE RESERVA / 05AUG2008";
                lDR["RM_Raw"] = "M812 FECHA DE RESERVA / 05AUG2008";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 27;
                lDR["RM_Index"] = 27;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "13";
                lDR["RM_AssociateText"] = "VENDEDOR / 79162044";
                lDR["RM_Raw"] = "M813 VENDEDOR / 79162044";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 28;
                lDR["RM_Index"] = 28;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "14";
                lDR["RM_AssociateText"] = "AGENTE / 79162044";
                lDR["RM_Raw"] = "M814 AGENTE / 79162044";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 29;
                lDR["RM_Index"] = 29;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "15";
                lDR["RM_AssociateText"] = "OBSERVACIONES /";
                lDR["RM_Raw"] = "M815 OBSERVACIONES /";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 30;
                lDR["RM_Index"] = 30;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "16";
                lDR["RM_AssociateText"] = "AGENCIA / 1";
                lDR["RM_Raw"] = "M816 AGENCIA / 1";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 31;
                lDR["RM_Index"] = 31;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "17";
                lDR["RM_AssociateText"] = "CONVENIO /";
                lDR["RM_Raw"] = "M817 CONVENIO /";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 32;
                lDR["RM_Index"] = 32;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "18";
                lDR["RM_AssociateText"] = "DATOS PAGO TC TIQUETES / 168124958/563518";
                lDR["RM_Raw"] = "M818 DATOS PAGO TC TIQUETES / 168124958/563518";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 33;
                lDR["RM_Index"] = 33;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "19";
                lDR["RM_AssociateText"] = "FORMAPAGO TA /9602820005/CC/VI/4182070301714809/168124974/563520";
                lDR["RM_Raw"] = "M819 FORMAPAGO TA /9602820005/CC/VI/4182070301714809/168124974/563520";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 34;
                lDR["RM_Index"] = 34;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "20";
                lDR["RM_AssociateText"] = "FORMAPAGO TA /9602820006/CC/VI/4182070301714809/168124974/563520";
                lDR["RM_Raw"] = "M820 FORMAPAGO TA /9602820006/CC/VI/4182070301714809/168124974/563520";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 35;
                lDR["RM_Index"] = 35;
                lDR["RM_Type"] = "M8";
                lDR["RM_RemarkNumber"] = "21";
                lDR["RM_AssociateText"] = "FORMAPAGO TA /9602820007/CA";
                lDR["RM_Raw"] = "M821 FORMAPAGO TA /9602820007/CA";
                lDS.Tables[lTableName].Rows.Add(lDR);

                /*
                // 15. Original Issue
                lTableName = "Originalissue_InExchange";
                // S5,P2
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["FO_Index"] = 2;
                lDR["FO_Text"] = "0054-34077770001-012OPAR01NOV88/2020958/117-37088880001C4-023/MIA02FEB89/2020405/USD500.00";
                lDR["FO_Segment"] = "5";
                lDR["FO_Pax"] = "2";
                lDR["FO_Raw"] = "FO0054-34077770001-012OPAR01NOV88/2020958/117-37088880001C4-023/MIA02FEB89/2020405/USD500.00;S6;P2";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 16. Fare Commission
                lTableName = "FareCommission";
                // P1
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["FM_Index"] = 1;
                lDR["FM_Text"] = "*M*4";
                lDR["FM_Segment"] = "";
                lDR["FM_Pax"] = "";
                lDR["FM_Raw"] = "FM*M*4";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P2
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["FM_Index"] = 2;
                lDR["FM_Text"] = "*M*4";
                lDR["FM_Segment"] = "";
                lDR["FM_Pax"] = "";
                lDR["FM_Raw"] = "FM*M*4";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P3
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["FM_Index"] = 4;
                lDR["FM_Text"] = "*M*4";
                lDR["FM_Segment"] = "";
                lDR["FM_Pax"] = "";
                lDR["FM_Raw"] = "FM*M*4";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 17. Ticketing Carrier
                lTableName = "TicketingCarrier_Invoice_BP";
                // P1
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["FV_Index"] = 1;
                lDR["FV_Text"] = "IB";
                lDR["FV_Segment"] = "";
                lDR["FV_Pax"] = "";
                lDR["FV_Raw"] = "FVIB";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P2
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["FV_Index"] = 2;
                lDR["FV_Text"] = "IB";
                lDR["FV_Segment"] = "";
                lDR["FV_Pax"] = "";
                lDR["FV_Raw"] = "FVIB";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P3
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["FV_Index"] = 4;
                lDR["FV_Text"] = "IB";
                lDR["FV_Segment"] = "";
                lDR["FV_Pax"] = "";
                lDR["FV_Raw"] = "FVIB";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 18. Tour Code
                lTableName = "TourCode";
                // P3, S5
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["FT_Index"] = 4;
                lDR["FT_Text"] = "IT9AF1TOUR99";
                lDR["FT_Segment"] = "5";
                lDR["FT_Pax"] = "3";
                lDR["FT_Raw"] = "FTIT9AF1TOUR99;S5;P3";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 19. Payment Form
                lTableName = "FormOfPayment";
                // P1
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["FP_Index"] = 1;
                lDR["FP_Reissue"] = false;
                lDR["FP_PaymentType"] = "CASH";
                lDR["FP_CCIssuer"] = "";
                lDR["FP_CCNumber"] = "";
                lDR["FP_CCExpiration"] = "";
                lDR["FP_CCAmountCurrency"] = "";
                lDR["FP_CCAmount"] = 0;
                lDR["FP_CCAuthorization"] = "";
                lDR["FP_Segment"] = "";
                lDR["FP_Pax"] = "";
                lDR["FP_Raw"] = "FPO/CASH+/CASH+CCAX377815095527087/0710/COP3000000/N738325";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["FP_Index"] = 1;
                lDR["FP_Reissue"] = false;
                lDR["FP_PaymentType"] = "CC";
                lDR["FP_CCIssuer"] = "AX";
                lDR["FP_CCNumber"] = "377815095527087";
                lDR["FP_CCExpiration"] = "0710";
                lDR["FP_CCAmountCurrency"] = "VEF";
                lDR["FP_CCAmount"] = 3000000;
                lDR["FP_CCAuthorization"] = "N738325";
                lDR["FP_Segment"] = "";
                lDR["FP_Pax"] = "";
                lDR["FP_Raw"] = "FPO/CASH+/CASH+CCAX377815095527087/0710/COP3000000/N738325";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P2
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["FP_Index"] = 2;
                lDR["FP_Reissue"] = false;
                lDR["FP_PaymentType"] = "CASH";
                lDR["FP_CCIssuer"] = "";
                lDR["FP_CCNumber"] = "";
                lDR["FP_CCExpiration"] = "";
                lDR["FP_CCAmountCurrency"] = "";
                lDR["FP_CCAmount"] = 0;
                lDR["FP_CCAuthorization"] = "";
                lDR["FP_Segment"] = "";
                lDR["FP_Pax"] = "";
                lDR["FP_Raw"] = "FPO/CASH+/CASH+CCAX377815095527087/0710/COP3000000/N738325";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["FP_Index"] = 2;
                lDR["FP_Reissue"] = false;
                lDR["FP_PaymentType"] = "CC";
                lDR["FP_CCIssuer"] = "AX";
                lDR["FP_CCNumber"] = "377815095527087";
                lDR["FP_CCExpiration"] = "0710";
                lDR["FP_CCAmountCurrency"] = "VEF";
                lDR["FP_CCAmount"] = 3000000;
                lDR["FP_CCAuthorization"] = "N738325";
                lDR["FP_Segment"] = "";
                lDR["FP_Pax"] = "";
                lDR["FP_Raw"] = "FPO/CASH+/CASH+CCAX377815095527087/0710/COP3000000/N738325";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P3
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 5;
                lDR["FP_Index"] = 4;
                lDR["FP_Reissue"] = false;
                lDR["FP_PaymentType"] = "CASH";
                lDR["FP_CCIssuer"] = "";
                lDR["FP_CCNumber"] = "";
                lDR["FP_CCExpiration"] = "";
                lDR["FP_CCAmountCurrency"] = "";
                lDR["FP_CCAmount"] = 0;
                lDR["FP_CCAuthorization"] = "";
                lDR["FP_Segment"] = "";
                lDR["FP_Pax"] = "";
                lDR["FP_Raw"] = "FPO/CASH+/CASH+CCAX377815095527087/0710/COP3000000/N738325";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 6;
                lDR["FP_Index"] = 4;
                lDR["FP_Reissue"] = false;
                lDR["FP_PaymentType"] = "CC";
                lDR["FP_CCIssuer"] = "AX";
                lDR["FP_CCNumber"] = "377815095527087";
                lDR["FP_CCExpiration"] = "0710";
                lDR["FP_CCAmountCurrency"] = "VEF";
                lDR["FP_CCAmount"] = 3000000;
                lDR["FP_CCAuthorization"] = "N738325";
                lDR["FP_Segment"] = "";
                lDR["FP_Pax"] = "";
                lDR["FP_Raw"] = "FPO/CASH+/CASH+CCAX377815095527087/0710/COP3000000/N738325";
                lDS.Tables[lTableName].Rows.Add(lDR);


                // 20. TicketingArrangement
                //P1
                lTableName = "TicketingArrangement";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["TK_Index"] = 1;
                lDR["TK_Command"] = "TKOK";
                lDR["TK_Date"] = "22DEC";
                lDR["TK_Time"] = "2200";
                lDR["TK_Segment"] = "";
                lDR["TK_Pax"] = "";
                lDR["TK_Raw"] = "TKOK22DEC/BOG1A0900//ETAV";
                lDS.Tables[lTableName].Rows.Add(lDR);
                //P2
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["TK_Index"] = 2;
                lDR["TK_Command"] = "TKOK";
                lDR["TK_Date"] = "22DEC";
                lDR["TK_Time"] = "2200";
                lDR["TK_Segment"] = "";
                lDR["TK_Pax"] = "";
                lDR["TK_Raw"] = "TKOK22DEC/BOG1A0900//ETAV";
                lDS.Tables[lTableName].Rows.Add(lDR);
                //P3
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["TK_Index"] = 4;
                lDR["TK_Command"] = "TKOK";
                lDR["TK_Date"] = "22DEC";
                lDR["TK_Time"] = "2200";
                lDR["TK_Segment"] = "";
                lDR["TK_Pax"] = "";
                lDR["TK_Raw"] = "TKOK22DEC/BOG1A0900//ETAV";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 21. TSA
                lTableName = "TSA";
                lDR = lDS.Tables[lTableName].NewRow();
                // P1
                lDR["Code"] = 1;
                lDR["TS_Index"] = 1;
                lDR["TS_Segment"] = "5-6";
                lDR["TS_Raw"] = "TSA-X  ++BOGBOG;I+0+++ ;S5-6";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P2
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["TS_Index"] = 2;
                lDR["TS_Segment"] = "5-6";
                lDR["TS_Raw"] = "TSA-X  ++BOGBOG;I+0+++ ;S5-6";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P2 (INF)
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["TS_Index"] = 3;
                lDR["TS_Segment"] = "5-6";
                lDR["TS_Raw"] = "TSA-X  ++BOGBOG;I+0+++ ;S5-6";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P3
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["TS_Index"] = 4;
                lDR["TS_Segment"] = "5-6";
                lDR["TS_Raw"] = "TSA-X  ++BOGBOG;I+0+++ ;S5-6";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 22. Q-FareCalculation
                lTableName = "FareCalculation";
                // P1
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;                
                lDR["Q_Index"] = 1;
                lDR["Q_Text"] = "BOG CM MAD733.00CO BOG Q73.70 1148.00NUC1954.70END ROE1.000000XT67200CO63200DG11200YC32800US32800US10200XA14300XY10200AY15400XF LAX4.5IAH3";
                lDR["Q_Raw"] = "Q-BOG CM MAD733.00CO BOG Q73.70 1148.00NUC1954.70END ROE1.000000XT67200CO63200DG11200YC32800US32800US10200XA14300XY10200AY15400XF LAX4.5IAH3";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P2
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["Q_Index"] = 2;
                lDR["Q_Text"] = "BOG CM MAD733.00CO BOG Q73.70 1148.00NUC1954.70END ROE1.000000XT67200CO63200DG11200YC32800US32800US10200XA14300XY10200AY15400XF LAX4.5IAH3";
                lDR["Q_Raw"] = "Q-BOG CM MAD733.00CO BOG Q73.70 1148.00NUC1954.70END ROE1.000000XT67200CO63200DG11200YC32800US32800US10200XA14300XY10200AY15400XF LAX4.5IAH3";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P2 (INF)
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["Q_Index"] = 3;
                lDR["Q_Text"] = "BOG CM MAD733.00CO BOG Q73.70 1148.00NUC1954.70END ROE1.000000XT67200CO63200DG11200YC32800US32800US10200XA14300XY10200AY15400XF LAX4.5IAH3";
                lDR["Q_Raw"] = "Q-BOG CM MAD733.00CO BOG Q73.70 1148.00NUC1954.70END ROE1.000000XT67200CO63200DG11200YC32800US32800US10200XA14300XY10200AY15400XF LAX4.5IAH3";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P3
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["Q_Index"] = 4;
                lDR["Q_Text"] = "BOG CM MAD733.00CO BOG Q73.70 1148.00NUC1954.70END ROE1.000000XT67200CO63200DG11200YC32800US32800US10200XA14300XY10200AY15400XF LAX4.5IAH3";
                lDR["Q_Raw"] = "Q-BOG CM MAD733.00CO BOG Q73.70 1148.00NUC1954.70END ROE1.000000XT67200CO63200DG11200YC32800US32800US10200XA14300XY10200AY15400XF LAX4.5IAH3";
                lDS.Tables[lTableName].Rows.Add(lDR);
                */ 

                return lDS;
            }
            catch (Exception Ex)
            {
                throw new TemplateFileBookingReaderException(string.Format(GetMessage("Error_BuildSampleData"), lTableName), Ex);
            }
        }

    }
}
