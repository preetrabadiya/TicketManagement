using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Text.Json.Serialization;

namespace TicketManagementAPI.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        [Required]
        [MaxLength(255)]
        public string Name { get; set; }
        [Required]
        [MaxLength(255)]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }

        [ForeignKey("Role")]
        public int RoleId { get; set; }
        [JsonIgnore]
        public Role Role { get; set; }
        [JsonIgnore]
        public ICollection<Tickets> CreatedTickets { get; set; }
        [JsonIgnore]
        public ICollection<Tickets> AssignedTickets { get; set; }
        [JsonIgnore]
        public ICollection<TicketComment> TicketComments { get; set; }

    }
}


