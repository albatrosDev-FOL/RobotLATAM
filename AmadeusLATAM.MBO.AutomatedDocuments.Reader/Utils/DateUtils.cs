using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Reader.Utils
{
    public static class DateUtils
    {

        //MSDN REFERENCE FOR DATE FORMATS
        // http://msdn.microsoft.com/fr-fr/library/az4se3k1(v=vs.80).aspx

        //'''<summary>Returns the date as a date type</summary>
        //'''<param name="sDate">must be numeric and follows this format ddmmyy</param>
        public static DateTime GetDateFromDateDDMMYY(string sDate)
        {
            try
            {
                int year = Convert.ToInt32(sDate.Substring(4));
                if (year > 90)
                {
                    year += 1900;
                }
                else
                {
                    year += 2000;
                }
                return new DateTime(year, Convert.ToInt32(sDate.Substring(2, 2)), Convert.ToInt32(sDate.Substring(0, 2)));
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }

        //'''<summary>Returns the date as a date type</summary>
        //'''<param name="sDate">must be numeric and follows this format yymmdd</param>
        public static DateTime GetDateFromDateYYMMDD(string sDate)
        {
            try
            {
                int year = Convert.ToInt32(sDate.Substring(0,2));
                if (year > 90)
                {
                    year += 1900;
                }
                else
                {
                    year += 2000;
                }
                return new DateTime(year, Convert.ToInt32(sDate.Substring(2, 2)), Convert.ToInt32(sDate.Substring(4, 2)));
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }

        //'''<summary>Returns the date as a date type</summary>
        //'''<param name="sDate">must be numeric and follows this format ddmmyy</param>
        public static DateTime GetDateFromDateDDMMYYandTimeHHMM(string sDate, string time)
        {
            try
            {
                int year = Convert.ToInt32(sDate.Substring(4));
                if (year > 90)
                {
                    year += 1900;
                }
                else
                {
                    year += 2000;
                }

                string temptime;

                if (string.IsNullOrEmpty(time))
                    temptime = "0000";
                else
                    temptime = time;

                return new DateTime(year, Convert.ToInt32(sDate.Substring(2, 2)), Convert.ToInt32(sDate.Substring(0, 2)), Convert.ToInt32(temptime.Substring(0, 2)), Convert.ToInt32(temptime.Substring(2, 2)), 0);
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }

        //'''<summary>Returns the date as a date type</summary>
        //'''<param name="sDate">must be numeric and follows this format ddmmyy</param>
        public static DateTime GetDateFromDateDDMMYYYY(string sDate)
        {
            try
            {
                return new DateTime(Convert.ToInt32(sDate.Substring(4)), Convert.ToInt32(sDate.Substring(2, 2)), Convert.ToInt32(sDate.Substring(0, 2)));
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }


        /// <summary>
        /// return a date type from a cs date 01MAY
        /// </summary>
        /// <param name="sdate">date string- example 01MAY</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static DateTime GetDateFromCentralSystemDateDDMMM(string sdate, DateTime RefTodayDate, int NumberOfDaysInPastRule)
        {
            if (sdate.Length != 5)
            {
                throw new Exception("GetDateFromCentralSystemDateDDMMM date(" + sdate + ") not a valid CS date");
            }

            string s = sdate.ToUpper();

            //29FEB
            if (s == "29FEB")
            {
                int currentyear = RefTodayDate.Year;

                if (DateTime.IsLeapYear(currentyear - 1))
                {
                    return new DateTime(currentyear - 1, 2, 29);
                }
                else if (DateTime.IsLeapYear(currentyear))
                {
                    return new DateTime(currentyear, 2, 29);
                }
                else if (DateTime.IsLeapYear(currentyear))
                {
                    return new DateTime(currentyear + 1, 2, 29);
                }
                else
                {
                    throw new ApplicationException("Unable to determine the year of the date 29FEB");
                }
            }
            else
            {
                int month = 0;
                int day = 0;
                DateTime minreferencedate = DateTime.MinValue;
                DateTime maxreferencedate = DateTime.MinValue;

                //calculate min ref date window and max ref date window - Time window to determine the year
                minreferencedate = RefTodayDate.AddDays(0 - NumberOfDaysInPastRule);

                //max reference date
                if (minreferencedate.Month == 2 && minreferencedate.Day == 29)
                {
                    maxreferencedate = new DateTime(minreferencedate.Year + 1, 2, 28);
                }
                else
                {
                    maxreferencedate = new DateTime(minreferencedate.Year + 1, minreferencedate.Month, minreferencedate.Day);
                }

                //01MAY
                month = GetMonthIndexFromIATAMonth(s.Substring(2));
                day = Convert.ToInt32(s.Substring(0, 2));

                DateTime d1 = DateTime.MinValue;
                DateTime d2 = DateTime.MinValue;
                DateTime d3 = DateTime.MinValue;
                d1 = new DateTime(RefTodayDate.Year - 1, month, day);
                d2 = new DateTime(RefTodayDate.Year, month, day);
                d3 = new DateTime(RefTodayDate.Year + 1, month, day);

                foreach (DateTime d in new DateTime[] { d1, d2, d3 })
                {
                    if (DateTime.Compare(d, minreferencedate) >= 0 && DateTime.Compare(d, maxreferencedate) <= 0)
                    {
                        return d;
                    }
                }

            }
            throw new ApplicationException("Unable to convert the date " + sdate);

        }

        /// <summary>
        /// return a date type from a cs date 01MAY and Time 1458
        /// </summary>
        /// <param name="sdate">date string- example 01MAY</param>
        /// <param name="stime">1458</param>
        /// <param name="RefTodayDate">reference date for today to determine the year</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static DateTime GetDateFromCentralSystemDateDDMMMandTimeHHmm(string sdate, string stime, DateTime RefTodayDate, int DaysInPastRule)
        {
            DateTime temp = DateTime.MinValue;
            temp = GetDateFromCentralSystemDateDDMMM(sdate, RefTodayDate, DaysInPastRule);

            return new DateTime(temp.Year, temp.Month, temp.Day, 0, 0, 0);
        }

        /// <summary>
        /// return a date type from a cs date 01MAY10
        /// </summary>
        /// <param name="sdate">date string- example 01MAY10</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static DateTime GetDateFromCentralSystemDateDDMMMYY(string sdate)
        {
            if (sdate.Length != 7)
            {
                return DateTime.MinValue;
            }
            string s = sdate.ToUpper();

            int year = Convert.ToInt32(sdate.Substring(5));
            if (year > 90)
            {
                year += 1900;
            }
            else
            {
                year += 2000;
            }

            return new DateTime(year, GetMonthIndexFromIATAMonth(s.Substring(2, 3)), Convert.ToInt32(s.Substring(0, 2)));
        }

        public static DateTime GetDateFromCentralSystemDateDDMMMYYandTimeHHmm(string sdate, string sTime)
        {
            DateTime temp = DateTime.MinValue;
            temp = GetDateFromCentralSystemDateDDMMMYY(sdate);

            return new DateTime(temp.Year, temp.Month, temp.Day, Convert.ToInt32(sTime.Substring(0, 2)), Convert.ToInt32(sTime.Substring(2)), 0);
        }

        public static string GetW3cDateTimeFormat(DateTime d)
        {
            return d.ToString("u");
        }

        public static string GetCentralSystemDateDDMMM(DateTime d)
        {
            return d.Day.ToString().PadLeft(2, '0') + GetIATAMonthFromMonthIndex(d.Month);
        }

        public static string GetDDMMYYDatefromADate(DateTime d)
        {
            return d.ToString("ddMMyy");
        }

        /// <summary>
        /// compare the 2 dates at the day level.
        /// </summary>
        /// <param name="d1"></param>
        /// <param name="d2"></param>
        /// <returns> return lower than 0 if d1 is lower than  d2, 0 if d1 =d2 and greater than 0 if d1 is greater than d2
        /// </returns>
        public static int CompareDatesIndependentlyFromTheTimes(DateTime d1, DateTime d2)
        {
            return d1.Date.CompareTo(d2.Date);
        }

        #region Private methods

        private static string GetIATAMonthFromMonthIndex(int iMonth)
        {
            string[] Months = { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
            return Months[iMonth - 1];
        }

        private static int GetMonthIndexFromIATAMonth(string sMonth)
        {
            string[] Months = { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
            return Array.FindIndex(Months, (k) => k == sMonth.ToUpper()) + 1;
        }

        #endregion
    }
}
