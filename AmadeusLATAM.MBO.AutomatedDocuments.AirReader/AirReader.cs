using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;
using System.Configuration;
using AmadeusLATAM.MBO.AutomatedDocuments.Sabre.TextReader;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Sabre.FileBookingReader.Sources
{
    public class AirReader : AbstractBooking 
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
                string lTableName = "Booking";
                this.PNR  = (string)GetDSValue(lDSText, lTableName, "B_PNR", 0);
                this.Signin = (string)GetDSValue(lDSText, lTableName, "B_Signin", 0);
                this.Officeid = (string)GetDSValue(lDSText, lTableName, "B_OfficeId", 0);
                this.OfficeIATAI = (string)GetDSValue(lDSText, lTableName, "B_OfficeIATA", 0);
                this.NPax = (int)GetDSValue(lDSText, lTableName, "B_NPax", 0);
                this.DatePNR = (DateTime)GetDSValue(lDSText, lTableName, "B_DatePNR", 0);
                this.DateChg = (DateTime)GetDSValue(lDSText, lTableName, "B_DateChg", 0);
                if (lDSText.Tables["Ticket"].Rows.Count > 0)
                  this.Voided = lDSText.Tables["Itinerary"].Rows.Count == 0 && !(Boolean.Parse(lDSText.Tables["Ticket"].Rows[0]["T_Voided"].ToString())) ? true : false;                  
                else
                  this.Voided = lDSText.Tables["Itinerary"].Rows.Count == 0 ? true : false;
                this.Raw = (string)GetDSValue(lDSText, lTableName, "B_Raw", 0);

                // 2. File
                lStep = "2. File";
                lTableName = "File";
                this.File = new clsFile();
                this.File.Input = (string)GetDSValue(lDSText, lTableName, "F_Input", 0);
                this.File.Version = (int)GetDSValue(lDSText, lTableName, "F_Version", 0);
                this.File.Delimiter = ((char)GetDSValue(lDSText, lTableName, "F_Delimiter", 0)).ToString();
                this.File.Type = (string)GetDSValue(lDSText, lTableName, "F_Type", 0);
                this.File.Date = (DateTime)GetDSValue(lDSText, lTableName, "F_DateAIR", 0);
                this.File.Raw = (string)GetDSValue(lDSText, lTableName, "F_Raw", 0);

                // 3. Segment List   
                lStep = "3. Segment List";
                lTableName = "Itinerary";
                List<clsSegment> lSegmentList = new List<clsSegment>();
                for (int i = 0; i < lDSText.Tables[lTableName].Rows.Count; i++)
                {
                    clsSegment lCurrentSegment = new clsSegment();
                    lCurrentSegment.Number = (int)GetDSValue(lDSText, lTableName, "S_Number", i);
                    lCurrentSegment.TattooNumber = (int)GetDSValue(lDSText, lTableName, "S_TattooNumber", i);
                    lCurrentSegment.Type = GetSegmentType(((char)GetDSValue(lDSText, lTableName, "S_Type", i)).ToString());
                    lCurrentSegment.Surface = (Boolean)GetDSValue(lDSText, lTableName, "S_Surface", i);
                    lCurrentSegment.Open = (Boolean)GetDSValue(lDSText, lTableName, "S_Open", i);
                    lCurrentSegment.Modification = GetSegmentModificationIndicator(((char)GetDSValue(lDSText, lTableName, "S_Modification", i)).ToString());
                    lCurrentSegment.StepOver = GetSegmentStepOver(((char)GetDSValue(lDSText, lTableName, "S_Stopover", i)).ToString());
                    lCurrentSegment.Origin = (string)GetDSValue(lDSText, lTableName, "S_Origin", i);
                    lCurrentSegment.OriginName = (string)GetDSValue(lDSText, lTableName, "S_OriginName", i);
                    lCurrentSegment.Destination = (string)GetDSValue(lDSText, lTableName, "S_Destination", i);
                    lCurrentSegment.DestinationName = (string)GetDSValue(lDSText, lTableName, "S_DestinationName", i);
                    lCurrentSegment.Airline = (string)GetDSValue(lDSText, lTableName, "S_Airline", i);
                    lCurrentSegment.Flight = (string)GetDSValue(lDSText, lTableName, "S_Flight", i);
                    lCurrentSegment.ClassService = (string)GetDSValue(lDSText, lTableName, "S_ClassService", i);
                    lCurrentSegment.ClassBooking = (string)GetDSValue(lDSText, lTableName, "S_ClassBooking", i);
                    //JARD - TEMPORAL
                    //lCurrentSegment.DepartureDateTime = ddMMMHHMM2DateTime((string)GetDSValue(lDSText, lTableName, "S_DepartureDate", i), this.DatePNR, (string)GetDSValue(lDSText, lTableName, "S_DepartureTime", i), 1);
                    lCurrentSegment.DepartureDateTime = MMMddHHMM2DateTime((string)GetDSValue(lDSText, lTableName, "S_DepartureDate", i), this.DatePNR, (string)GetDSValue(lDSText, lTableName, "S_DepartureTime", i));
                    //lCurrentSegment.ArrivalDateTime = ddMMMHHMM2DateTime((string)GetDSValue(lDSText, lTableName, "S_ArrivalDate", i), this.DatePNR, (string)GetDSValue(lDSText, lTableName, "S_ArrivalTime", i), 1);
                    lCurrentSegment.ArrivalDateTime = MMMddHHMM2DateTime((string)GetDSValue(lDSText, lTableName, "S_ArrivalDate", i), this.DatePNR, (string)GetDSValue(lDSText, lTableName, "S_ArrivalTime", i));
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

                this.SegmentList = lSegmentList.ToArray();

                // 4. Pax List
                lStep = "4. Pax List";
                lTableName = "Pax";
                List<clsPax> lPaxList = new List<clsPax>();
                int lCurrentIndex;
                for (int i = 0; i < lDSText.Tables[lTableName].Rows.Count; i++)
                {
                    lTableName = "Pax";
                    lCurrentIndex = (int)GetDSValue(lDSText, lTableName, "P_Index", i);
                    // Basic pax info
                    clsPax lCurrentPax = new clsPax();
                    lCurrentPax.GCNumber = (int)GetDSValue(lDSText, lTableName, "P_GCNumber", i);
                    lCurrentPax.Number = (int)GetDSValue(lDSText, lTableName, "P_Number", i);
                    lCurrentPax.Infant = (Boolean)GetDSValue(lDSText, lTableName, "P_Infant", i);
                    lCurrentPax.Type = (string)GetDSValue(lDSText, lTableName, "P_Type", i);
                    lCurrentPax.LastName = (string)GetDSValue(lDSText, lTableName, "P_LastName", i);
                    lCurrentPax.FirstName = (string)GetDSValue(lDSText, lTableName, "P_FirstName", i);
                    lCurrentPax.ContactInfo = (string)GetDSValue(lDSText, lTableName, "P_ContactInfo", i);
                    lCurrentPax.Raw = (string)GetDSValue(lDSText, lTableName, "P_Raw", i);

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
                            lSSR.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "SS_Segment", j), this.SegmentList);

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
                            lMI.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "FZ_Segment", j), this.SegmentList);

                            lMiscellaneousInfotList.Add(lMI);
                        }
                        lCurrentPax.MiscellaneousInfoList = lMiscellaneousInfotList.ToArray();
                    }

                    // Add pax
                    lPaxList.Add(lCurrentPax);

                    // Return to Pax table for loop
                    lTableName = "Pax";
                }
                // Pax list to booking
                this.PaxList = lPaxList.ToArray();

                // 9. Fare (Start form Fares to specify tickets/bookings) 
                lStep = "9. Fare";
                List<clsTicket> lTicketList = new List<clsTicket>();
                lCurrentIndex = 0;
                Dictionary<int, Decimal> lTotalByPax = new Dictionary<int, decimal>();
                foreach (clsPax lCurrentPax in this.PaxList)
                {
                    lCurrentIndex++;
                    lTableName = "Fare";
                    List<int> lItemByPax = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "FA_Index");
                    foreach (int j in lItemByPax)
                    {
                        lTableName = "Fare";
                        clsFare lFare = new clsFare();
                        lFare.IssueIdentifier = GetDSValue(lDSText, lTableName, "FA_IssueIdentifier", j).ToString();
                        lFare.IsLocal = (Boolean)GetDSValue(lDSText, lTableName, "FA_IsLocal", j);
                        lFare.FareAmount = new clsAmount((string)GetDSValue(lDSText, lTableName, "FA_FareCurrency", j), (Decimal)GetDSValue(lDSText, lTableName, "FA_Fare", j));
                        lFare.EquFareAmount = new clsAmount((string)GetDSValue(lDSText, lTableName, "FA_EquFareCurrency", j), (Decimal)GetDSValue(lDSText, lTableName, "FA_EquFare", j));
                        lFare.Rate1 = (Decimal)GetDSValue(lDSText, lTableName, "FA_Rate1", j);
                        lFare.Rate2 = (Decimal)GetDSValue(lDSText, lTableName, "FA_Rate2", j);
                        lFare.Raw = (string)GetDSValue(lDSText, lTableName, "FA_Raw", j);
                        int lFareCode = (int)GetDSValue(lDSText, "Fare", "Code", j);

                        // 10. Ticket
                        lStep = "10. Ticket";
                        lTableName = "Ticket";
                        List<int> lItemByPaxAux = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "T_Index");
                        clsTicket lCurrentTicket = new clsTicket();
                        if (lItemByPaxAux.Count > 0)                                                        // Emmitted ticket
                        {
                            lCurrentTicket.Airline = (string)GetDSValue(lDSText, lTableName, "T_Airline", lItemByPaxAux[0]);
                            lCurrentTicket.AirlineCode = (string)GetDSValue(lDSText, lTableName, "T_CodeAirline", lItemByPaxAux[0]);
                            lCurrentTicket.Officeid = (string)GetDSValue(lDSText, lTableName, "T_OfficeId", lItemByPaxAux[0]);
                            lCurrentTicket.OfficeIATAI = (string)GetDSValue(lDSText, lTableName, "T_OfficeIATA", lItemByPaxAux[0]);
                            lCurrentTicket.Emmited = true;
                            lCurrentTicket.ReIssued = false;
                            lCurrentTicket.Serial = (int)GetDSValue(lDSText, lTableName, "T_Serial", lItemByPaxAux[0]);
                            lCurrentTicket.Number = (int)GetDSValue(lDSText, lTableName, "T_Number", lItemByPaxAux[0]);
                            lCurrentTicket.Conjuntion = (string)GetDSValue(lDSText, lTableName, "T_Conjuntion", lItemByPaxAux[0]);
                            lCurrentTicket.Voided = (Boolean)GetDSValue(lDSText, lTableName, "T_Voided", lItemByPaxAux[0]);
                            //JARD - TEMPORAL
                            //lCurrentTicket.VoidDate = ddMMM2DateTime((string)GetDSValue(lDSText, lTableName, "T_DateVoid", lItemByPaxAux[0]), this.DatePNR, 1);
                            lCurrentTicket.VoidDate = MMMdd2DateTime((string)GetDSValue(lDSText, lTableName, "T_DateVoid", lItemByPaxAux[0]), this.DatePNR);
                            lCurrentTicket.VoidSignIn = (string)GetDSValue(lDSText, lTableName, "T_SignInVoided", lItemByPaxAux[0]);
                            lCurrentTicket.Signin = (string)GetDSValue(lDSText, lTableName, "T_SignIn", lItemByPaxAux[0]);
                            lCurrentTicket.Fare = lFare;
                            lCurrentTicket.FareToPay = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), 0);
                            lCurrentTicket.TotalTax = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), 0);
                            lCurrentTicket.TotalLocalTax = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), 0);
                            lCurrentTicket.TotalForeignTax = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), 0);
                            lCurrentTicket.Total = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), (Decimal)GetDSValue(lDSText, "Fare", "FA_Total", j));
                            lCurrentTicket.Raw = (string)GetDSValue(lDSText, lTableName, "T_Raw", lItemByPaxAux[0]);
                        }
                        else                                                                                // Booking
                        {
                            lCurrentTicket.Airline = string.Empty;                                          // Unknown
                            lCurrentTicket.AirlineCode = string.Empty;                                      // Unknown
                            lCurrentTicket.Emmited = false;
                            lCurrentTicket.ReIssued = false;
                            lCurrentTicket.Serial = 0;
                            lCurrentTicket.Number = 0;
                            lCurrentTicket.Conjuntion = string.Empty;
                            lCurrentTicket.Voided = false;
                            lCurrentTicket.VoidDate = DateTime.MinValue;
                            lCurrentTicket.VoidSignIn = string.Empty;
                            lCurrentTicket.Signin = this.Signin;                                                   // SignIn from Booking
                            lCurrentTicket.Fare = lFare;
                            lCurrentTicket.FareToPay = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), 0);
                            lCurrentTicket.TotalTax = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), 0);
                            lCurrentTicket.TotalLocalTax = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), 0);
                            lCurrentTicket.TotalForeignTax = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), 0);
                            lCurrentTicket.Total = new clsAmount((string)GetDSValue(lDSText, "Fare", "FA_TotalCurrency", j), (Decimal)GetDSValue(lDSText, "Fare", "FA_Total", j));
                            lCurrentTicket.Raw = string.Empty;
                        }

                        // Skip if all fare and total are 0 (infants)
                        if ((lFare.FareAmount.Amount == 0) && (lCurrentTicket.Total.Amount == 0))
                            continue;

                        // 11. Segment list
                        lStep = "11. Segment list";
                        if (this.File.Type == "AIR")        // If AIR only Ticketed
                        {
                            List<clsSegment> lSegmentListTicket = new List<clsSegment>();
                            foreach (clsSegment lSegment in this.SegmentList)
                            {
                                if (lSegment.Type == enuSegmentType.Ticketed)
                                {
                                    lSegmentListTicket.Add(lSegment);
                                }
                            }
                            lCurrentTicket.SegmentList = lSegmentListTicket.ToArray();
                        }
                        else                                // If IMR all segments
                        {
                            // Get TSA
                            lStep = "12. TSA";
                            lTableName = "TSA";
                            if (lDSText.Tables[lTableName].Rows.Count > 0)
                            {
                                // Segments associate by TSA
                                lCurrentTicket.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "TS_Segment", lFareCode), this.SegmentList);
                            }
                            else
                            {
                                // All segments
                                lCurrentTicket.SegmentList = this.SegmentList;
                            }

                            // Analyze Q-FareCalculation (Only for IMR)
                            lStep = "13. FareCalculation";
                            lTableName = "FareCalculation";
                            UpdateSegmentStepOver(lCurrentTicket.SegmentList, (string)GetDSValue(lDSText, lTableName, "Q_Raw", lFareCode));
                        }

                        // 14. Pax List
                        lStep = "14. Pax List";
                        List<clsPax> lPaxListTicket = new List<clsPax>();
                        lPaxListTicket.Add(lCurrentPax);
                        // Find if any Infant associated
                        if (!lCurrentPax.Infant)
                        {
                            foreach (clsPax lPax in this.PaxList)
                            {
                                if ((lPax.Number == lCurrentPax.Number) && (lPax.Infant))
                                {
                                    lPaxListTicket.Add(lPax);
                                }
                            }
                        }
                        lCurrentTicket.PaxList = lPaxListTicket.ToArray();
                        // Update totals by Pax
                        if (lTotalByPax.ContainsKey(lCurrentPax.Number))
                            lTotalByPax[lCurrentPax.Number] += lCurrentTicket.Total.Amount;
                        else
                            lTotalByPax.Add(lCurrentPax.Number, lCurrentTicket.Total.Amount);

                        // 15. Tax List
                        lStep = "15. Tax List";
                        Decimal lTotalLocal = 0;
                        Decimal lTotalForeign = 0;
                        lTableName = "Tax";
                        List<int> lItemByPaxAux2;
                        lItemByPaxAux.Clear();
                        lItemByPaxAux2 = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "TA_Index");
                        // If using TSA delete taxes of other fares/tsa
                        if (lDSText.Tables["TSA"].Rows.Count > 0)
                        {
                            foreach (int k in lItemByPaxAux2)
                            {
                                if ((int)GetDSValue(lDSText, lTableName, "AutoLine", k) == lFareCode)
                                {
                                    lItemByPaxAux.Add(k);
                                }
                            }
                        }
                        else
                        {
                            // If not TSA all taxes
                            lItemByPaxAux = lItemByPaxAux2;
                        }
                        List<clsTax> lTaxList = new List<clsTax>();
                        foreach (int k in lItemByPaxAux)
                        {
                            if ((char)GetDSValue(lDSText, lTableName, "TA_Indicator", k) == ' ')        // Only new taxes
                            {
                                clsTax lTax = new clsTax();
                                lTax.IssueIdentifier = GetDSValue(lDSText, lTableName, "TA_IssueIdentifier", k).ToString();
                                lTax.Indicator = GetDSValue(lDSText, lTableName, "TA_Indicator", k).ToString();
                                lTax.Airport = (string)GetDSValue(lDSText, lTableName, "TA_Airport", k);
                                lTax.Amount = new clsAmount((string)GetDSValue(lDSText, lTableName, "TA_Currency", k), (Decimal)GetDSValue(lDSText, lTableName, "TA_Amount", k));
                                lTax.Code = (string)GetDSValue(lDSText, lTableName, "TA_Code", k);
                                lTax.Nature = (string)GetDSValue(lDSText, lTableName, "TA_Nature", k);
                                lTax.IsLocal = this.IsLocalTax(lTax.Code);
                                lTax.Raw = (string)GetDSValue(lDSText, lTableName, "TA_Raw", k);
                                if (lTax.IsLocal)
                                    lTotalLocal += lTax.Amount.Amount;
                                else
                                    lTotalForeign += lTax.Amount.Amount;

                                lTaxList.Add(lTax);
                            }
                        }
                        lCurrentTicket.TaxList = lTaxList.ToArray();
                        // Calculate Totals
                        lCurrentTicket.TotalLocalTax.Amount = lTotalLocal;
                        lCurrentTicket.TotalForeignTax.Amount = lTotalForeign;
                        lCurrentTicket.TotalTax.Amount = lTotalLocal + lTotalForeign;
                        lCurrentTicket.FareToPay.Amount = lCurrentTicket.Total.Amount - lCurrentTicket.TotalTax.Amount;
                        // Fix Fare Amount when must be calculated
                        if (lFare.EquFareAmount.Amount == -1)
                            lFare.EquFareAmount.Amount = lFare.FareAmount.Amount * lFare.Rate1; 

                        // 16. Remarks List
                        lStep = "16. Remarks List";
                        lTableName = "Remarks";
                        lItemByPaxAux = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "RM_Index");
                        List<clsRemark> lRemarkList = new List<clsRemark>();
                        foreach (int k in lItemByPaxAux)
                        {
                            // Items
                            clsRemark lRemark = new clsRemark();
                            lRemark.Type = (string)GetDSValue(lDSText, lTableName, "RM_Type", k);
                            lRemark.Text = (string)GetDSValue(lDSText, lTableName, "RM_Text", k);
                            lRemark.Raw = (string)GetDSValue(lDSText, lTableName, "RM_Raw", k);

                            // Link Segments
                            lRemark.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "RM_Segment", k), this.SegmentList);

                            lRemarkList.Add(lRemark);
                        }
                        lCurrentTicket.RemarksList = lRemarkList.ToArray();

                        // 17. Original Issue List
                        lStep = "17. Original Issue List";
                        lTableName = "Originalissue_InExchange";
                        lItemByPaxAux = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "FO_Index");
                        List<clsOriginalIssue> lOriginalIssueList = new List<clsOriginalIssue>();
                        foreach (int k in lItemByPaxAux)
                        {
                            // Items
                            clsOriginalIssue lOriginalIssue = new clsOriginalIssue();
                            lOriginalIssue.Text = (string)GetDSValue(lDSText, lTableName, "FO_Text", k);
                            lOriginalIssue.Raw = (string)GetDSValue(lDSText, lTableName, "FO_Raw", k);

                            // Link Segments
                            lOriginalIssue.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "FO_Segment", k), this.SegmentList);

                            lOriginalIssueList.Add(lOriginalIssue);
                        }
                        lCurrentTicket.OriginalIssueList = lOriginalIssueList.ToArray();
                        // Update ReIssued on ticket
                        if (lOriginalIssueList.Count > 0)
                            lCurrentTicket.ReIssued = true;

                        // 18. Fare Commission List
                        lStep = "18. Fare Commission List";
                        lTableName = "FareCommission";
                        lItemByPaxAux = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "FM_Index");
                        List<clsFareCommission> lFareCommissionList = new List<clsFareCommission>();
                        foreach (int k in lItemByPaxAux)
                        {
                            // Items
                            clsFareCommission lFareCommission = new clsFareCommission();
                            lFareCommission.Text = (string)GetDSValue(lDSText, lTableName, "FM_Text", k);
                            lFareCommission.Raw = (string)GetDSValue(lDSText, lTableName, "FM_Raw", k);

                            // Link Segments
                            lFareCommission.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "FM_Segment", k), this.SegmentList);

                            lFareCommissionList.Add(lFareCommission);
                        }
                        lCurrentTicket.FareCommissionList = lFareCommissionList.ToArray();

                        // 19. Ticketing Carrier List
                        lStep = "19. Ticketing Carrier List";
                        lTableName = "TicketingCarrier_Invoice_BP";
                        lItemByPaxAux = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "FV_Index");
                        List<clsTicketingCarrier> lTicketingCarrierList = new List<clsTicketingCarrier>();
                        foreach (int k in lItemByPaxAux)
                        {
                            // Items
                            clsTicketingCarrier lTicketingCarrier = new clsTicketingCarrier();
                            lTicketingCarrier.Text = (string)GetDSValue(lDSText, lTableName, "FV_Text", k);
                            lTicketingCarrier.Raw = (string)GetDSValue(lDSText, lTableName, "FV_Raw", k);

                            // Link Segments
                            lTicketingCarrier.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "FV_Segment", k), this.SegmentList);

                            lTicketingCarrierList.Add(lTicketingCarrier);
                        }
                        lCurrentTicket.TicketingCarrierList = lTicketingCarrierList.ToArray();

                        // 20. Tour Code List
                        lStep = "20. Tour Code List";
                        lTableName = "TourCode";
                        lItemByPaxAux = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "FT_Index");
                        List<clsTourCode> lTourCodeList = new List<clsTourCode>();
                        foreach (int k in lItemByPaxAux)
                        {
                            // Items
                            clsTourCode lTourCode = new clsTourCode();
                            lTourCode.Text = (string)GetDSValue(lDSText, lTableName, "FT_Text", k);
                            lTourCode.Raw = (string)GetDSValue(lDSText, lTableName, "FT_Raw", k);

                            // Link Segments
                            lTourCode.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "FT_Segment", k), this.SegmentList);

                            lTourCodeList.Add(lTourCode);
                        }
                        lCurrentTicket.TourCodeList = lTourCodeList.ToArray();

                        // 21. Ticketing Arrangement
                        lStep = "21. Ticketing Arrangement";
                        lTableName = "TicketingArrangement";
                        lItemByPaxAux = GetItemsByPax(lDSText, lTableName, lCurrentIndex, "TK_Index");                        
                        if (lItemByPaxAux.Count > 0)                        
                        {
                          clsTicketingArrangement lTicketingArrangement = new clsTicketingArrangement();
                          // Items
                          lTicketingArrangement.Command = (string)GetDSValue(lDSText, lTableName, "TK_Command", 0);
                          //JARD - TEMPORAL
                          //lTicketingArrangement.DateTime = ddMMMHHMM2DateTime((string)GetDSValue(lDSText, lTableName, "TK_Date", 0), this.DatePNR, (string)GetDSValue(lDSText, lTableName, "TK_Time", 0), 1).Value;
                          lTicketingArrangement.DateTime = MMMddHHMM2DateTime((string)GetDSValue(lDSText, lTableName, "TK_Date", 0), this.DatePNR, (string)GetDSValue(lDSText, lTableName, "TK_Time", 0)).Value;
                          lTicketingArrangement.SegmentList = GetAssoccSegment((string)GetDSValue(lDSText, lTableName, "TK_Segment", 0), this.SegmentList);
                          lTicketingArrangement.Raw = (string)GetDSValue(lDSText, lTableName, "TK_Raw", 0);

                          lCurrentTicket.TicketingArrangement = lTicketingArrangement;
                        }
                        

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
                        lCurrentTicket.Conjuntion = (string)GetDSValue(lDSText, lTableName, "T_Conjuntion", 0);
                        lCurrentTicket.Voided = (Boolean)GetDSValue(lDSText, lTableName, "T_Voided", 0);
                        //JARD - TEMPORAL
                        //lCurrentTicket.VoidDate = ddMMM2DateTime((string)GetDSValue(lDSText, lTableName, "T_DateVoid", 0), DateTime.Today, 1);
                        lCurrentTicket.VoidDate = MMMdd2DateTime((string)GetDSValue(lDSText, lTableName, "T_DateVoid", 0), DateTime.Today);
                        lCurrentTicket.VoidSignIn = (string)GetDSValue(lDSText, lTableName, "T_SignInVoided", 0);
                        lCurrentTicket.Signin = (string)GetDSValue(lDSText, lTableName, "T_SignIn", 0);
                        lCurrentTicket.Raw = (string)GetDSValue(lDSText, lTableName, "T_Raw", 0);

                        lTicketList.Add(lCurrentTicket);
                    }
                }
                
                // Add Ticket list to booking
                this.TicketList = lTicketList.ToArray();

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
                                string FormPayment_i = (string)lTableFormOfPayment.Rows[i]["FP_PaymentType"] + (string)lTableFormOfPayment.Rows[i]["FP_CCIssuer"] + (string)lTableFormOfPayment.Rows[i]["FP_CCNumber"] + lTableFormOfPayment.Rows[i]["FP_CCAmount"].ToString();
                                string FormPayment_j = (string)lTableFormOfPayment.Rows[j]["FP_PaymentType"] + (string)lTableFormOfPayment.Rows[j]["FP_CCIssuer"] + (string)lTableFormOfPayment.Rows[j]["FP_CCNumber"] + lTableFormOfPayment.Rows[j]["FP_CCAmount"].ToString();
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
                                    //lPaymentFormList[lItemCash].Amount.Amount = lTotal - lTotalCC;
                                    lPaymentFormList[lItemCash].Amount.Amount = (lTotal / lPaymentFormList[lItemCash].PaxList.Length) - lTotalCC;
                                    //lPaymentFormList[lItemCash].Amount.Amount = lTotal - (lTotalCC * this.TicketList.Length);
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

            }
            catch (Exception Ex)
            {
                ObjectCreateFileBookingReaderException NewEx = new ObjectCreateFileBookingReaderException(string.Format(this.GetMessage("Error_BuildObject"), lStep), Ex);
                    throw NewEx;
            }
        }
        
        /// <summary>
        /// Get a list of Pax
        /// </summary>
        /// <param name="pSegmentText">Pax List using ranges</param>
        /// <param name="pSegmentList">List of all paxs</param>
        /// <returns></returns>
        private clsPax[] GetAssoccPax(string pPaxText, clsPax[] pPaxListCollection)
        {
            try
            {
                List<clsPax> lPaxListCollection = new List<clsPax>();

                // If empty, all
                if (string.IsNullOrEmpty(pPaxText.Trim()))
                    pPaxText = string.Format("{0}-{1}", pPaxListCollection[0].Number, pPaxListCollection[pPaxListCollection.Length - 1].Number);

                // Loop for list
                string[] lPaxList = pPaxText.Split(',');
                for (int i = 0; i < lPaxList.Length; i++)
                {
                    // Get Range
                    string[] lPaxRange = lPaxList[i].Split('-');
                    int lInicial = Convert.ToInt32(lPaxRange[0]);
                    int lFinal = lInicial;
                    if (lPaxRange.Length > 1)
                    {
                        lFinal = Convert.ToInt32(lPaxRange[1]);
                    }

                    // Loop for range
                    for (int j = lInicial; j <= lFinal; j++)
                    {
                        // Find segment
                        for (int k = 0; k < pPaxListCollection.Length; k++)
                            if (pPaxListCollection[k].Number == j)
                                lPaxListCollection.Add(pPaxListCollection[k]);
                    }
                }

                return lPaxListCollection.ToArray();
            }
            catch (Exception Ex)
            {
                throw new ApplicationException("Error getting pax list: " + pPaxText, Ex);
            }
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
        /// Get a list of segments
        /// </summary>
        /// <param name="pSegmentText">Segment List using ranges</param>
        /// <param name="pSegmentList">List of all segments</param>
        /// <returns></returns>
        private clsSegment[] GetAssoccSegment (string pSegmentText, clsSegment[] pSegmentListCollection)
        {
            try
            {
                List<clsSegment> lSegmentListCollection = new List<clsSegment>();
                Boolean lHaveTicketedSegment = false;

                // If empty, all segments or all Ticketed (Air)
                if (string.IsNullOrEmpty(pSegmentText.Trim()))
                {
                    StringBuilder pAllSegments = new StringBuilder();
                    foreach (clsSegment lclsSegment in pSegmentListCollection)
                    {
                        if (lclsSegment.Type == enuSegmentType.Ticketed)
                        {
                            lHaveTicketedSegment = true;
                            pAllSegments.AppendFormat("{0},", lclsSegment.Number);
                        }
                    }
                    if (pAllSegments.Length > 0)
                        pSegmentText = pAllSegments.ToString().Substring(0, pAllSegments.Length - 1);
                    else
                        pSegmentText = string.Format("{0}-{1}", pSegmentListCollection[0].Number, pSegmentListCollection[pSegmentListCollection.Length - 1].Number);
                }

                // Loop for list
                string[] lSegmentList = pSegmentText.Split(',');
                for (int i = 0; i < lSegmentList.Length; i++)
                {
                    // Get Range
                    string[] lSegmentRange = lSegmentList[i].Split('-');
                    int lInicial = Convert.ToInt32(lSegmentRange[0]);
                    int lFinal = lInicial;
                    if (lSegmentRange.Length > 1)
                    {
                        lFinal = Convert.ToInt32(lSegmentRange[1]);
                    }

                    // Loop for range
                    for (int j = lInicial; j <= lFinal; j++)
                    {
                        // Find and add segment
                        lSegmentListCollection.AddRange(FindSegmentByNumber(pSegmentListCollection, j, false, (lHaveTicketedSegment ? enuSegmentType.Ticketed : enuSegmentType.NoApply)));
                    }
                }

                // Delete Surfaces on extreme points of Itinerary (better don´t delete them)
                //if (lSegmentListCollection[0].Surface)
                //    lSegmentListCollection.RemoveAt(0);
                //if (lSegmentListCollection[lSegmentListCollection.Count - 1].Surface)
                //    lSegmentListCollection.RemoveAt(lSegmentListCollection.Count - 1);
                //if (lSegmentListCollection.Count >= 2)
                //{
                //    if ((lSegmentListCollection[0].Number == lSegmentListCollection[1].Number) && (lSegmentListCollection[1].Surface))
                //        lSegmentListCollection.RemoveAt(1);
                //    if ((lSegmentListCollection[lSegmentListCollection.Count - 1].Number == lSegmentListCollection[lSegmentListCollection.Count - 2].Number) && (lSegmentListCollection[lSegmentListCollection.Count - 2].Surface))
                //        lSegmentListCollection.RemoveAt(lSegmentListCollection.Count - 2);
                //}

                // Fix for surface segments. Add correct surface segments
                for (int i = 0; i < lSegmentListCollection.Count - 1; i++)
                {
                    // One segment to consecutive
                    if (lSegmentListCollection[i+1].Number == lSegmentListCollection[i].Number + 2)
                    {
                        lSegmentListCollection.AddRange(FindSegmentByNumber(pSegmentListCollection, lSegmentListCollection[i].Number + 1, true, (lHaveTicketedSegment ? enuSegmentType.Ticketed : enuSegmentType.NoApply)));
                    }
                }

                // Sort Segments by Number and Surface(Reverse) (Again)
                lSegmentListCollection.Sort(delegate(clsSegment s1, clsSegment s2)
                {
                    if (s1.Number.CompareTo(s2.Number) == 0)
                        return s2.Surface.CompareTo(s1.Surface);        // Reverse
                    else
                        return s1.Number.CompareTo(s2.Number);      
                });

                return lSegmentListCollection.ToArray();
            }
            catch (Exception Ex)
            {
                throw new ApplicationException("Error getting segment list: " + pSegmentText, Ex);
            }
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
                lDR["F_Input"] = "TTP";
                lDR["F_Version"] = 206;
                lDR["F_Delimiter"] = ";";
                lDR["F_Type"] = "AIR";
                lDR["F_DateAIR"] = new DateTime(2008, 11, 12);
                lDR["F_Raw"] = "AIR-BLK206;IM;T;238;1200020053;1A1133989;001001";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 3. Booking
                lTableName = "Booking";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["B_PNR"] = "Z53KEM";
                lDR["B_Signin"] = "1904EASU";
                lDR["B_OfficeId"] = "BOG1A0900";
                lDR["B_OfficeIATA"] = "00379024";
                lDR["B_NPax"] = 4;
                lDR["B_DatePNR"] = new DateTime(2008, 11, 12);
                lDR["B_DateChg"] = new DateTime(2008, 11, 12);
                lDR["B_Raw"] = "MUC1A Z53KEM016;0404;BOG1A0900;00379024;BOG1A0900;00379024;BOG1A0900;00379024;BOG1A0900;00379024;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 4. Itinerary
                lTableName = "Itinerary";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["S_Number"] = 5;
                lDR["S_TattooNumber"] = 1;
                lDR["S_Type"] = "H";
                lDR["S_Surface"] = false;
                lDR["S_Open"] = false;
                lDR["S_Modification"] = "X";
                lDR["S_Stopover"] = "O";
                lDR["S_Origin"] = "BOG";
                lDR["S_OriginName"] = "BOGOTA";
                lDR["S_Destination"] = "MAD";
                lDR["S_DestinationName"] = "MADRID";
                lDR["S_Airline"] = "IB";
                lDR["S_Flight"] = "6740";
                lDR["S_ClassService"] = "Y";
                lDR["S_ClassBooking"] = "Y";
                lDR["S_DepartureDate"] = "05APR";
                lDR["S_DepartureTime"] = "1705";
                lDR["S_ArrivalTime"] = "1000";
                lDR["S_ArrivalDate"] = "06APR";
                lDR["S_Status"] = "HK04";
                lDR["S_StatusPNR"] = "HK04";
                lDR["S_Meal"] = "BL";
                lDR["S_Stops"] = 0;
                lDR["S_Equiment"] = "346";
                lDR["S_Entertainment"] = "";
                lDR["S_CommuterAirline"] = "";
                lDR["S_Baggage"] = "";
                lDR["S_CheckinTerminal"] = "1";
                lDR["S_CheckinTime"] = "";
                lDR["S_ElectronicTicket"] = "ET";
                lDR["S_FlightDuration"] = "0955";
                lDR["S_NoSmoking"] = "N";
                lDR["S_TourSegment"] = "";
                lDR["S_Mileage"] = 4992;
                lDR["S_Flown"] = false;
                lDR["S_Raw"] = "U-003X;005OBOG;BOGOTA           ;MAD;MADRID BARAJAS   ;IB    6740 Y Y 05APR1705 1000 06APR;HK04;HK04;BL;0;346;;;;1 ;;ET;0955 ;N;;4992;;4S";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["S_Number"] = 6;
                lDR["S_TattooNumber"] = 2;
                lDR["S_Type"] = "H";
                lDR["S_Surface"] = false;
                lDR["S_Open"] = false;
                lDR["S_Modification"] = "X";
                lDR["S_Stopover"] = "O";
                lDR["S_Origin"] = "MAD";
                lDR["S_OriginName"] = "MADRID";
                lDR["S_Destination"] = "BOG";
                lDR["S_DestinationName"] = "BOGOTA";
                lDR["S_Airline"] = "IB";
                lDR["S_Flight"] = "6740";
                lDR["S_ClassService"] = "Y";
                lDR["S_ClassBooking"] = "Y";
                lDR["S_DepartureDate"] = "25APR";
                lDR["S_DepartureTime"] = "1220";
                lDR["S_ArrivalTime"] = "1530";
                lDR["S_ArrivalDate"] = "25APR";
                lDR["S_Status"] = "HK04";
                lDR["S_StatusPNR"] = "HK04";
                lDR["S_Meal"] = "LS";
                lDR["S_Stops"] = 0;
                lDR["S_Equiment"] = "346";
                lDR["S_Entertainment"] = "";
                lDR["S_CommuterAirline"] = "";
                lDR["S_Baggage"] = "";
                lDR["S_CheckinTerminal"] = "4S";
                lDR["S_CheckinTime"] = "";
                lDR["S_ElectronicTicket"] = "ET";
                lDR["S_FlightDuration"] = "1010";
                lDR["S_NoSmoking"] = "N";
                lDR["S_TourSegment"] = "";
                lDR["S_Mileage"] = 4992;
                lDR["S_Flown"] = false;
                lDR["S_Raw"] = "U-004X;006OMAD;MADRID BARAJAS   ;BOG;BOGOTA           ;IB    6741 Y Y 25APR1220 1530 25APR;HK04;HK04;LS;0;346;;;;4S;;ET;1010 ;N;;4992;;1 ";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 5. Pax
                lTableName = "Pax";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["P_Index"] = 1;
                lDR["P_GCNumber"] = 1;
                lDR["P_Number"] = "001";
                lDR["P_Infant"] = false;
                lDR["P_Type"] = "ADT";
                lDR["P_LastName"] = "CHAVARRO";
                lDR["P_FirstName"] = "EDGAR";
                lDR["P_ContactInfo"] = "APBOG  571 3256464 - AMADEUS BOGOTA TRAINING ROOM - A";
                lDR["P_Raw"] = @"I-001;01CHAVARRO/EDGAR MR;;APBOG  571 3256464 - AMADEUS BOGOTA TRAINING ROOM - A";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["P_Index"] = 2;
                lDR["P_GCNumber"] = 2;
                lDR["P_Number"] = "002";
                lDR["P_Infant"] = false;
                lDR["P_Type"] = "ADT";
                lDR["P_LastName"] = "CHAVARRO";
                lDR["P_FirstName"] = "PAOLA";
                lDR["P_ContactInfo"] = @"APBOG  571 3256464 - AMADEUS BOGOTA TRAINING ROOM - A//M3003659874";
                lDR["P_Raw"] = @"I-002;02CHAVARRO/PAOLA MS;;APBOG  571 3256464 - AMADEUS BOGOTA TRAINING ROOM - A";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["P_Index"] = 3;
                lDR["P_GCNumber"] = 3;
                lDR["P_Number"] = "002";
                lDR["P_Infant"] = true;
                lDR["P_Type"] = "INF";
                lDR["P_LastName"] = "CHAVARRO";
                lDR["P_FirstName"] = "VALERY";
                lDR["P_ContactInfo"] = @"BOG  571 3256464 - AMADEUS BOGOTA TRAINING ROOM - A";
                lDR["P_Raw"] = @"I-003;03CHAVARRO/VALERY(CHDqAPBOG  571 3256464 - AMADEUS BOGOTA TRAINING ROOM - A//M3003659874;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["P_Index"] = 4;
                lDR["P_GCNumber"] = 4;
                lDR["P_Number"] = "003";
                lDR["P_Infant"] = false;
                lDR["P_Type"] = "CHD";
                lDR["P_LastName"] = "CHAVARRO";
                lDR["P_FirstName"] = "MIGUEL";
                lDR["P_ContactInfo"] = @"BOG  571 3256464 - AMADEUS BOGOTA TRAINING ROOM - A";
                lDR["P_Raw"] = @"I-003;04CHAVARRO/MIGUEL(YTHqAPBOG  571 3256464 - AMADEUS BOGOTA TRAINING ROOM - A//M3003659874;;";
                lDS.Tables[lTableName].Rows.Add(lDR);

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

                // 10. Fare
                lTableName = "Fare";
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["FA_Index"] = 1;
                lDR["FA_IssueIdentifier"] = "F";
                lDR["FA_IsLocal"] = false;
                lDR["FA_FareCurrency"] = "USD";
                lDR["FA_Fare"] = 1164.00;
                lDR["FA_EquFareCurrency"] = "VEF";
                lDR["FA_EquFare"] = 2805200;
                lDR["FA_TotalCurrency"] = "VEF";
                lDR["FA_Total"] = 4156368;
                lDR["FA_Rate1"] = 2410.00;
                lDR["FA_Rate2"] = 0;
                lDR["FA_Raw"] = "K-FUSD1164.00    ;COP2805200    ;;;;;;;;;;;COP4156368    ;2410.00    ;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["FA_Index"] = 2;
                lDR["FA_IssueIdentifier"] = "F";
                lDR["FA_IsLocal"] = false;
                lDR["FA_FareCurrency"] = "USD";
                lDR["FA_Fare"] = 1164.00;
                lDR["FA_EquFareCurrency"] = "VEF";
                lDR["FA_EquFare"] = 2805200;
                lDR["FA_TotalCurrency"] = "VEF";
                lDR["FA_Total"] = 4156368;
                lDR["FA_Rate1"] = 2410.00;
                lDR["FA_Rate2"] = 0;
                lDR["FA_Raw"] = "K-FUSD1164.00    ;COP2805200    ;;;;;;;;;;;COP4156368    ;2410.00    ;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["FA_Index"] = 3;
                lDR["FA_IssueIdentifier"] = "F";
                lDR["FA_IsLocal"] = false;
                lDR["FA_FareCurrency"] = "USD";
                lDR["FA_Fare"] = 0;
                lDR["FA_EquFareCurrency"] = "VEF";
                lDR["FA_EquFare"] = 0;
                lDR["FA_TotalCurrency"] = "VEF";
                lDR["FA_Total"] = 0;
                lDR["FA_Rate1"] = 0;
                lDR["FA_Rate2"] = 0;
                lDR["FA_Raw"] = "K-FCOP0          ;;;;;;;;;;;;COP0          ;;; ";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["FA_Index"] = 4;
                lDR["FA_IssueIdentifier"] = "F";
                lDR["FA_IsLocal"] = false;
                lDR["FA_FareCurrency"] = "USD";
                lDR["FA_Fare"] = 1164.00;
                lDR["FA_EquFareCurrency"] = "VEF";
                lDR["FA_EquFare"] = 2805200;
                lDR["FA_TotalCurrency"] = "VEF";
                lDR["FA_Total"] = 4156368;
                lDR["FA_Rate1"] = 2410.00;
                lDR["FA_Rate2"] = 0;
                lDR["FA_Raw"] = "K-FUSD1164.00    ;COP2805200    ;;;;;;;;;;;COP4156368    ;2410.00    ;;";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 11. Ticket
                lTableName = "Ticket";
                lDR = lDS.Tables[lTableName].NewRow();
                // T1
                lDR["Code"] = 1;
                lDR["T_Index"] = 1;
                lDR["T_Airline"] = 57;
                lDR["T_CodeAirline"] = "AV";
                lDR["T_Serial"] = 5655;
                lDR["T_Number"] = 518563;
                lDR["T_Conjuntion"] = "";
                lDR["T_Voided"] = false;
                lDR["T_DateVoid"] = "29DEC";
                lDR["T_SignInVoided"] = "EASU";
                lDR["T_SignIn"] = "1904EASU";
                lDR["T_OfficeId"] = "BOG1A0900";
                lDR["T_OfficeIATA"] = "00379024";
                lDR["T_Raw"] = "T-K057-5655518563";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                // T2
                lDR["Code"] = 2;
                lDR["T_Index"] = 2;
                lDR["T_Airline"] = 57;
                lDR["T_CodeAirline"] = "AV";
                lDR["T_Serial"] = 5655;
                lDR["T_Number"] = 518564;
                lDR["T_Conjuntion"] = "";
                lDR["T_Voided"] = false;
                lDR["T_DateVoid"] = "29DEC";
                lDR["T_SignInVoided"] = "EASU";
                lDR["T_SignIn"] = "1904EASU";
                lDR["T_OfficeId"] = "BOG1A0900";
                lDR["T_OfficeIATA"] = "00379024";
                lDR["T_Raw"] = "T-K057-5655518564";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                // T3
                lDR["Code"] = 3;
                lDR["T_Index"] = 4;
                lDR["T_Airline"] = 57;
                lDR["T_CodeAirline"] = "AV";
                lDR["T_Serial"] = 5655;
                lDR["T_Number"] = 518565;
                lDR["T_Conjuntion"] = "";
                lDR["T_Voided"] = false;
                lDR["T_DateVoid"] = "29DEC";
                lDR["T_SignInVoided"] = "EASU";
                lDR["T_SignIn"] = "1904EASU";
                lDR["T_OfficeId"] = "BOG1A0900";
                lDR["T_OfficeIATA"] = "00379024";
                lDR["T_Raw"] = "T-K057-5655518565";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 13. Taxes
                lTableName = "Tax";
                // P1
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 79600;
                lDR["TA_Code"] = "CO";
                lDR["TA_Nature"] = "VO";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 289168;
                lDR["TA_Code"] = "YS";
                lDR["TA_Nature"] = "TR";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 809400;
                lDR["TA_Code"] = "YQ";
                lDR["TA_Nature"] = "AC";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 57000;
                lDR["TA_Code"] = "DG";
                lDR["TA_Nature"] = "VZ";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 5;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 52900;
                lDR["TA_Code"] = "QX";
                lDR["TA_Nature"] = "AP";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 6;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 12200;
                lDR["TA_Code"] = "IZ";
                lDR["TA_Nature"] = "EB";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 7;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 21500;
                lDR["TA_Code"] = "FR";
                lDR["TA_Nature"] = "SE";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 8;
                lDR["AutoLine"] = 1;
                lDR["TA_Index"] = 1;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 29400;
                lDR["TA_Code"] = "FR";
                lDR["TA_Nature"] = "TI";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P2
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 9;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 2;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 79600;
                lDR["TA_Code"] = "CO";
                lDR["TA_Nature"] = "VO";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 10;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 2;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 289168;
                lDR["TA_Code"] = "YS";
                lDR["TA_Nature"] = "TR";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 11;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 2;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 809400;
                lDR["TA_Code"] = "YQ";
                lDR["TA_Nature"] = "AC";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 12;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 2;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 57000;
                lDR["TA_Code"] = "DG";
                lDR["TA_Nature"] = "VZ";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 13;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 2;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 52900;
                lDR["TA_Code"] = "QX";
                lDR["TA_Nature"] = "AP";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 14;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 2;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 12200;
                lDR["TA_Code"] = "IZ";
                lDR["TA_Nature"] = "EB";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 15;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 2;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 21500;
                lDR["TA_Code"] = "FR";
                lDR["TA_Nature"] = "SE";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 16;
                lDR["AutoLine"] = 2;
                lDR["TA_Index"] = 2;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 29400;
                lDR["TA_Code"] = "FR";
                lDR["TA_Nature"] = "TI";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P3
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 17;
                lDR["AutoLine"] = 4;
                lDR["TA_Index"] = 4;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 79600;
                lDR["TA_Code"] = "CO";
                lDR["TA_Nature"] = "VO";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 18;
                lDR["AutoLine"] = 4;
                lDR["TA_Index"] = 4;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 289168;
                lDR["TA_Code"] = "YS";
                lDR["TA_Nature"] = "TR";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 19;
                lDR["AutoLine"] = 4;
                lDR["TA_Index"] = 4;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 809400;
                lDR["TA_Code"] = "YQ";
                lDR["TA_Nature"] = "AC";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 20;
                lDR["AutoLine"] = 4;
                lDR["TA_Index"] = 4;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 57000;
                lDR["TA_Code"] = "DG";
                lDR["TA_Nature"] = "VZ";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 21;
                lDR["AutoLine"] = 4;
                lDR["TA_Index"] = 4;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 52900;
                lDR["TA_Code"] = "QX";
                lDR["TA_Nature"] = "AP";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 22;
                lDR["AutoLine"] = 4;
                lDR["TA_Index"] = 4;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 12200;
                lDR["TA_Code"] = "IZ";
                lDR["TA_Nature"] = "EB";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 23;
                lDR["AutoLine"] = 4;
                lDR["TA_Index"] = 4;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 21500;
                lDR["TA_Code"] = "FR";
                lDR["TA_Nature"] = "SE";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 24;
                lDR["AutoLine"] = 4;
                lDR["TA_Index"] = 4;
                lDR["TA_IssueIdentifier"] = 'F';
                lDR["TA_Indicator"] = ' ';
                lDR["TA_Currency"] = "VEF";
                lDR["TA_Airport"] = "";
                lDR["TA_Amount"] = 29400;
                lDR["TA_Code"] = "FR";
                lDR["TA_Nature"] = "TI";
                lDR["TA_Raw"] = "KFTF; COP79600    CO VO; COP289168   YS TR; COP809400   YQ AC; COP57000    DG VZ; COP52900    QX AP; COP12200    IZ EB; COP21500    FR SE; COP29400    FR TI;;;;;;;;;;;;;;;;;;;;;;";
                lDS.Tables[lTableName].Rows.Add(lDR);

                // 14. Remarks
                lTableName = "Remarks";
                // ALL
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 1;
                lDR["RM_Index"] = 1;
                lDR["RM_Type"] = "RM";
                lDR["RM_Text"] = "PENDIENTE DE FACTURAR EN INTEGRA";
                lDR["RM_Segment"] = "";
                lDR["RM_Pax"] = "";
                lDR["RM_Raw"] = "RM PENDIENTE DE FACTURAR EN INTEGRA";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 2;
                lDR["RM_Index"] = 2;
                lDR["RM_Type"] = "RM";
                lDR["RM_Text"] = "PENDIENTE DE FACTURAR EN INTEGRA";
                lDR["RM_Segment"] = "";
                lDR["RM_Pax"] = "";
                lDR["RM_Raw"] = "RM PENDIENTE DE FACTURAR EN INTEGRA";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 3;
                lDR["RM_Index"] = 4;
                lDR["RM_Type"] = "RM";
                lDR["RM_Text"] = "PENDIENTE DE FACTURAR EN INTEGRA";
                lDR["RM_Segment"] = "";
                lDR["RM_Pax"] = "";
                lDR["RM_Raw"] = "RM PENDIENTE DE FACTURAR EN INTEGRA";
                lDS.Tables[lTableName].Rows.Add(lDR);
                // P1, P3 and segment 6
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 4;
                lDR["RM_Index"] = 1;
                lDR["RM_Type"] = "RIR";
                lDR["RM_Text"] = "LLEVA PERRITO(VIVO)";
                lDR["RM_Segment"] = "6";
                lDR["RM_Pax"] = "1,3";
                lDR["RM_Raw"] = "RIRLLEVA PERRITO(VIVO);S6;P1,3";
                lDS.Tables[lTableName].Rows.Add(lDR);
                lDR = lDS.Tables[lTableName].NewRow();
                lDR["Code"] = 5;
                lDR["RM_Index"] = 4;
                lDR["RM_Type"] = "RIR";
                lDR["RM_Text"] = "LLEVA PERRITO(VIVO)";
                lDR["RM_Segment"] = "6";
                lDR["RM_Pax"] = "1,3";
                lDR["RM_Raw"] = "RIRLLEVA PERRITO(VIVO);S6;P1,3";
                lDS.Tables[lTableName].Rows.Add(lDR);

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

                return lDS;
            }
            catch (Exception Ex)
            {
                throw new TemplateFileBookingReaderException(string.Format(GetMessage("Error_BuildSampleData"), lTableName), Ex);
            }
        }

    }
}
