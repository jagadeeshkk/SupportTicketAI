namespace SupportTicketAI.Shared.Models
{
    public class TicketResponseDto
    {
        public string TicketId { get; set; }
        public string Status { get; set; }
        public string Resolution { get; set; }
        public double ConfidenceScore { get; set; }
    }
}
