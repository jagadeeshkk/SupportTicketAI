using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketAI.Shared.Validation
{
    public class TicketValidation
    {
        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string IssueDescription { get; set; }

        [Required]
        public string UserId { get; set; }
    }
}
