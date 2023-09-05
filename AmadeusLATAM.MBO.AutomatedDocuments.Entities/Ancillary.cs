namespace AmadeusLATAM.MBO.AutomatedDocuments.Entities
{
    public class Ancillary
    {
        public string Id { get; set; }

        public string Description { get; set; }

        public Fare Fare { get; set; }

        public int PassengerId { get; set; }

        public string IataCode { get; set; }

        public string CarrierCode { get; set; }
    }
}
