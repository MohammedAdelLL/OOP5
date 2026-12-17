namespace OOP5
{
    public abstract partial class Shipment : ITrackable
    {
        private static int TotalShipmentsCreated;

        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        public abstract decimal EstimatedCost { get; }
        public DeliveryAddress Destination { get; private set; }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment(string trackingCode)
        {
            _trackingCode = "TRK-DEFAULT";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            TrackingCode = trackingCode;
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingCode = "TRK-DEFAULT";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress(destination.City, destination.Street, destination.BuildingNumber);

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, string city, string street, int buildingNumber)
            : this(trackingCode, description, weight, deliveryFee, new DeliveryAddress(city, street, buildingNumber))
        {
        }

        public string TrackingCode
        {
            get => _trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value.Trim();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value.Trim();
            }
        }

        public double Weight
        {
            get => _weight;
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        public void UpdateDeliveryFee(decimal delivery)
        {
            DeliveryFee = delivery;
        }

        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        protected void PrintBaseFields()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        public abstract void PrintShipment();
    }
}
