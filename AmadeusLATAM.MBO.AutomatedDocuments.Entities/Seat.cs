using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Seat
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _airSegmentId;

        public int AirSegmentId
        {
            get { return _airSegmentId; }
            set { _airSegmentId = value; }
        }

        private int _passengerId;

        public int PassengerId
        {
            get { return _passengerId; }
            set { _passengerId = value; }
        }

        private string _seatValue;

        public string SeatValue
        {
            get { return _seatValue; }
            set { _seatValue = value; }
        }
    }
}
