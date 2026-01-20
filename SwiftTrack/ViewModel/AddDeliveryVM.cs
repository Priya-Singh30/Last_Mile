namespace SwiftTrack.ViewModel
{
    public class AddDeliveryVM
    {

        
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }
        public int AssignedAgentId { get; set; }
        public string Destination { get; set; }
        public string Status { get; set; }
        public DateTime DeliveryDate { get; set; }
        public TimeSpan? ETA { get; set; }
        public string Notes { get; set; }
    }
}
