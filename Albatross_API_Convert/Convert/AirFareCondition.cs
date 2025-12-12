using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Albatross_API_Convert
{
    public class AirFareCondition
    {
        private string _Id;
        private string _AirReservationsId;
        private int _Sector;
        private string _Flight;
        private bool _CancellationAllowed;
        private bool _ChangesAllowed;
        private Amount _ChangesAmount;
        private bool _CancellationAllowedAfter;
        private bool _ChangesAllowedAfter;
        private Amount _ChangesAmountAfter;
        private int _NoShow;
        private int _NoShowAfter;

        public string Id { get => _Id; set => _Id = value; }
        public string AirReservationsId { get => _AirReservationsId; set => _AirReservationsId = value; }
        public int Sector { get => _Sector; set => _Sector = value; }
        public string Flight { get => _Flight; set => _Flight = value; }
        public bool CancellationAllowed { get => _CancellationAllowed; set => _CancellationAllowed = value; }
        public bool ChangesAllowed { get => _ChangesAllowed; set => _ChangesAllowed = value; }
        public Amount ChangesAmount { get => _ChangesAmount; set => _ChangesAmount = value; }
        public bool CancellationAllowedAfter { get => _CancellationAllowedAfter; set => _CancellationAllowedAfter = value; }
        public bool ChangesAllowedAfter { get => _ChangesAllowedAfter; set => _ChangesAllowedAfter = value; }
        public Amount ChangesAmountAfter { get => _ChangesAmountAfter; set => _ChangesAmountAfter = value; }
        public int NoShow { get => _NoShow; set => _NoShow = value; }
        public int NoShowAfter { get => _NoShowAfter; set => _NoShowAfter = value; }
    }
}
