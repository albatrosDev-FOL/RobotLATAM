using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities.Explorer
{
    public class UserDefinedDataField
    {
        public string remark { get; set; }
        public string name { get; set; }
        public string value { get; set; }

       
        public BookingDetail ObtenerRemakes(List<UserDefinedDataField> remakes, BookingDetail bookingDetail, out bool tieneRemakes)
        {
            tieneRemakes = false;
            foreach (var item in remakes)
            {
                if (item.remark != null && item.value != null)
                {
                    //item.name = bookingDetail.userDefinedDataFields[0].name;
                    //item.remark = bookingDetail.userDefinedDataFields[0].remark;
                    //item.value = bookingDetail.userDefinedDataFields[0].value;

                    if (item.remark == "RM*SUCURSAL")
                    {
                        bookingDetail.agency.AgencyBranchID = Convert.ToInt32(item.value);
                        tieneRemakes = true;
                    }
                    if (item.remark == "RM*DT")
                    {
                        bookingDetail.agency.AgencyBranchID = Convert.ToInt32(item.value);
                        tieneRemakes = true;
                    }
                    if (item.remark == "RM*VENDEDOR" || item.remark == "RM*TIQUETEADOR")
                    {
                        bookingDetail.EmpSalesmanID = (item.value);
                        tieneRemakes = true;
                    }
                    if (item.remark == " RM*OB")
                    {
                        bookingDetail.Observation = (item.value);
                        tieneRemakes = true;
                    }
                    if (item.remark == "RM*TV")
                    {
                        bookingDetail.SalesTypeID = Convert.ToInt32(item.value);
                        tieneRemakes = true;
                    }
                }
            }

            return bookingDetail;
        }
    }


}
