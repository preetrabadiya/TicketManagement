using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TicketManagementAPI.Models
{
    public class Role
    {
        [Key]
        public int RoleID {  get; set; }
        [Required]
        public string EName { get; set; }
        [JsonIgnore]
        public ICollection<User> Users { get; set; }
    }
}