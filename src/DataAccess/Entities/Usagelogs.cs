using System;

namespace Marketplace.SaaS.Accelerator.DataAccess.Entities
{
    public class UsageLog
    {
        public int Id { get; set; }

        public string SubscriptionId { get; set; }

        public string Dimension { get; set; }  // tokens / api_calls

        public int Quantity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsProcessed { get; set; } = false;
    }
}