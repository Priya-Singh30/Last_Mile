using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DeliveryTrackingSystem.Models
{
    public class Delivery
    {
        [Key]
        public int DeliveryId { get; set; }
        public string OrderNumber { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string Status { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public TimeSpan? ETA { get; set; }
        [Required]
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public User Customer { get; set; }
        public int? AssignedAgentId { get; set; }
        [ForeignKey("AssignedAgentId")]
        public User AssignedAgent { get; set; }
        public string Notes { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        
        // Navigation Properties
       
       
        
        public ICollection<DeliveryRoute> Routes { get; set; }
        public ICollection<ProofOfDelivery> ProofOfDeliveries { get; set; }
        //public ICollection<Notification> Notifications { get; set; }
        public Invoice Invoice { get; set; }
    }

}
