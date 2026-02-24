using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TicketManagementAPI.Models;

public class TicketComment
{
    [Key]
    public int TicketCommentId { get; set; }  // fixed spelling

    public int TicketId { get; set; }
    public Tickets Ticket { get; set; }

    public int UserId { get; set; }
    [JsonIgnore]
    public User User { get; set; }

    [Required]
    public string Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}