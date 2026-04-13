namespace LegacyRenewalApp.Pricing.Discounts
{
    public class LoyaltyPointsDiscountRule : IDiscountRule
    {
        public DiscountApplication Calculate(RenewalPricingContext context)
        {
            var customer = context.Customer;

            if (context.UseLoyaltyPoints && customer.LoyaltyPoints > 0)
            {
                int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;

                return new DiscountApplication
                {
                    Amount = pointsToUse,
                    Note = $"loyalty points used: {pointsToUse}; "
                };
            }

            return new DiscountApplication();
        }
    }
}