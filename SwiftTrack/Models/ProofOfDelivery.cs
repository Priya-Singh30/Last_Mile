using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DeliveryTrackingSystem.Models
{
    public class ProofOfDelivery
    {
        [Key]
        public int ProofId { get; set; }
        [Required]
        public int DeliveryId { get; set; }
        public string PhotoUrl { get; set; }
        public string ProofSignature { get; set; }
        public DateTime ProofTimeStamp { get; set; } = DateTime.Now;
        [ForeignKey("DeliveryId")]
        public Delivery Delivery { get; set; }
    }
}