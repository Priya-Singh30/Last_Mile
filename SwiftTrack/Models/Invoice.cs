using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DeliveryTrackingSystem.Models
{
    public class Invoice
    {
        //[Key]
        public int InvoiceId { get; set; }
        //[Required]
        //[MaxLength(50)]
        public string InvoiceNumber { get; set; }
        //[Required]
        public decimal ShippingCost { get; set; }
        //[Required]
        public double DistanceKm { get; set; }
        //[Required]
        public double Weight { get; set; }
        //[Required]
        //[MaxLength(10)]
        public string PickupPincode { get; set; }
        //[Required]
        //[MaxLength(10)]
        public string DropPincode { get; set; }
        
        public int? DeliveryId { get; set; }
        [Required]
        [MaxLength(20)]
        public string PaymentStatus { get; set; }
        [MaxLength(20)]
        public string InvoiceStatus { get; set; } = "Generated";
        public DateTime GeneratedAt { get; set; } = DateTime.Now;
        
        public Delivery Delivery { get; set; }
    }
}
