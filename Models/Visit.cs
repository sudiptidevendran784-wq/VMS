
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VisitorManagementSystem.Models
{
    public class Visit
    {
        public int VisitId { get; set; }

        [Required]
        public int VisitorId { get; set; }

        [ForeignKey("VisitorId")]
        public Visitor? Visitor { get; set; }

        public DateTime CheckInTime { get; set; }

        public DateTime? CheckOutTime { get; set; }

        public string Status { get; set; } = "Inside";
    }
}
