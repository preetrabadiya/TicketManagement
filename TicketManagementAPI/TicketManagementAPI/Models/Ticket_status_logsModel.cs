using System.Text.Json.Serialization;
using TicketManagementAPI.Models;

public class TicketStatusLog
{
    public int TicketStatusLogId { get; set; }

    public int TicketId { get; set; }
    [JsonIgnore]
    public Tickets Ticket { get; set; }

    public string OldStatus { get; set; }
    public string NewStatus { get; set; }

    public int ChangedById { get; set; }
    [JsonIgnore]
    public User ChangedBy { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}