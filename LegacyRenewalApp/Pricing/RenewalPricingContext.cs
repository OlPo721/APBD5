

namespace LegacyRenewalApp.Pricing
{
    public class RenewalPricingContext
    {
        public Customer Customer { get; set; } = null!;
        public SubscriptionPlan Plan { get; set; } = null!;
        public int SeatCount { get; set; }
        public string NormalizedPlanCode { get; set; } = string.Empty;
        public string NormalizedPaymentMethod { get; set; } = string.Empty;
        public bool IncludePremiumSupport { get; set; }
        public bool UseLoyaltyPoints { get; set; }
        public decimal BaseAmount { get; set; }
    }
}