using WebApp.Data.Enums;

namespace WebApp.Data.Entities
{
    public class OutboxMessage : BaseEntity
    {
        public string Type { get; set; } = default!;
        public string Payload { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public OutboxMessageStatusType Status { get; set; } 
    }
}
