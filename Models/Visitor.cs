
using System.ComponentModel.DataAnnotations;

namespace VisitorManagementSystem.Models
{
    public class Visitor
    {
        public int VisitorId { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        // Combined name for existing project pages
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required.")]
        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "Enter a valid 10-digit mobile number.")]
        public string MobileNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        public string? City { get; set; }

        public string? PurposeOfVisit { get; set; }
    }
}
