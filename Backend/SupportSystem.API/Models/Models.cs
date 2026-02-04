using System.ComponentModel.DataAnnotations;

namespace SupportSystem.API.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = "User"; // User or Admin
    }

    public class Ticket
    {
        public int Id { get; set; }
        [Required]
        public string Subject { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string Priority { get; set; } = "Low"; // Low, Medium, High
        public string Status { get; set; } = "Open"; // Open, Assigned, Resolved, Closed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public int UserId { get; set; }
        public User? User { get; set; }

        public int? AssignedToId { get; set; }
        public User? AssignedTo { get; set; }
        
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }

    public class Comment
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public Ticket? Ticket { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        [Required]
        public string Content { get; set; } = string.Empty;
        public bool IsInternal { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
