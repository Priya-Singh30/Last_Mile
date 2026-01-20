using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DeliveryTrackingSystem.Models
{
    public class DeliveryRoute
    {
        [Key]
        public int RouteId { get; set; }
        [Required]
        public int DeliveryId { get; set; }
        [Required]
        public decimal Distance { get; set; }
        [Required]
        public int EstimatedTime { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [ForeignKey("DeliveryId")]
        public Delivery Delivery { get; set; }
    }
}