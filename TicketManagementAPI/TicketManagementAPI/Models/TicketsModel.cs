using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TicketManagementAPI.Models
{
    public class Tickets
    {
        [Key]
        public int TicketID { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public string Status { get; set; } = ("open");

        public string Priority { get; set; } = ("MEDIUM");

        public int CreatedById { get; set; }
        [JsonIgnore]
        public User CreatedBy { get; set; }

        public int? AssignedToId { get; set; }
        [JsonIgnore]
        public User AssignedTo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [JsonIgnore]
        public ICollection<TicketComment> Comments { get; set; }
        [JsonIgnore]
        public ICollection<TicketStatusLog> StatusLogs { get; set; }
    }
}