using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DeliveryTrackingSystem.Models
{
    public class DelNotification
    {
        [Key]
        public int NotificationId { get; set; }
        [Required]
        public int DeliveryId { get; set; }
        [Required]
        public string DelMessage { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;
        [ForeignKey("DeliveryId")]
        public Delivery Delivery { get; set; }
    }
}
