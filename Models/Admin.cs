using System.ComponentModel.DataAnnotations;

namespace VisitorManagementSystem.Models
{
    public class Admin
    {
        public int AdminId { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}