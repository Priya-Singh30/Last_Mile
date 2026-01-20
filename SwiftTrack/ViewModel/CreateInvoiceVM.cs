namespace DeliveryTrackingSystem.ViewModel
{
    public class CreateInvoiceVM
    {
        //public int? DeliveryId { get; set; }
        public string PickupPincode { get; set; }
        public string DropPincode { get; set; }
        public double Weight { get; set; }
        public decimal ShippingCost { get; set; }
        public double DistanceKm { get; set; }
    }
}
