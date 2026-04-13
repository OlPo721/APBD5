namespace LegacyRenewalApp.Pricing.Discounts
{
    public class SegmentDiscountRule : IDiscountRule
    {
        public DiscountApplication Calculate(RenewalPricingContext context)
        {
            var customer = context.Customer;
            var plan = context.Plan;
            var baseAmount = context.BaseAmount;

            if (customer.Segment == "Silver")
            {
                return new DiscountApplication { Amount = baseAmount * 0.05m, Note = "silver discount; " };
            }

            if (customer.Segment == "Gold")
            {
                return new DiscountApplication { Amount = baseAmount * 0.10m, Note = "gold discount; " };
            }

            if (customer.Segment == "Platinum")
            {
                return new DiscountApplication { Amount = baseAmount * 0.15m, Note = "platinum discount; " };
            }

            if (customer.Segment == "Education" && plan.IsEducationEligible)
            {
                return new DiscountApplication { Amount = baseAmount * 0.20m, Note = "education discount; " };
            }

            return new DiscountApplication();
        }
    }
}