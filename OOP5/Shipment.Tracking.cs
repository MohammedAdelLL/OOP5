namespace OOP5
{
    public abstract partial class Shipment
    {
        private string _trackingStatus = "In Transit";

        public string TrackingStatus
        {
            get => _trackingStatus;
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingStatus = value.Trim();
            }
        }

        public virtual string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {TrackingStatus}";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            TrackingStatus = newStatus.Trim();
            OnTrackingStatusChanged(TrackingStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
