using SupportTicketAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Shared.Models
{
    /// <summary>
    /// Request model used by UI to create a support ticket
    /// </summary>
    public class TicketCreateRequest
    {
        [Required(ErrorMessage = "Issue description is required")]
        [MinLength(10, ErrorMessage = "Issue description must be at least 10 characters")]
        [MaxLength(1000, ErrorMessage = "Issue description cannot exceed 1000 characters")]
        public string IssueDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [MaxLength(50)]
        public string Category { get; set; } = "Login";

        [Required(ErrorMessage = "Priority is required")]
        public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;
    }
}
