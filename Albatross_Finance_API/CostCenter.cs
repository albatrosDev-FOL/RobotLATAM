using System;

namespace Albatross_Finance_API
{
    public class CostCenterA
    {
        private int _Id;
        private string _CostCenter;
        private string _Name;
        private string _Address;
        private string _Phone;
        private Boolean _Active;

        public int Id { get => _Id; set => _Id = value; }
        public string CostCenter { get => _CostCenter; set => _CostCenter = value; }
        public string Name { get => _Name; set => _Name = value; }
        public string Address { get => _Address; set => _Address = value; }
        public string Phone { get => _Phone; set => _Phone = value; }
        public bool Active { get => _Active; set => _Active = value; }
    }
}