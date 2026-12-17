namespace OOP5
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            TrackingStatus = "In Transit";
        }

        public StandardShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            string city,
            string street,
            int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            TrackingStatus = "In Transit";
        }

        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5m);

        public decimal CalculateInsurance()
        {
            return 0.05m * EstimatedCost;
        }

        public override void PrintShipment()
        {
            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
