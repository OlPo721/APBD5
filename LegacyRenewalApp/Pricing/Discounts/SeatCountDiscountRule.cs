namespace LegacyRenewalApp.Pricing.Discounts
{
    public class SeatCountDiscountRule : IDiscountRule
    {
        public DiscountApplication Calculate(RenewalPricingContext context)
        {
            var seatCount = context.SeatCount;
            var baseAmount = context.BaseAmount;

            if (seatCount >= 50)
            {
                return new DiscountApplication { Amount = baseAmount * 0.12m, Note = "large team discount; " };
            }

            if (seatCount >= 20)
            {
                return new DiscountApplication { Amount = baseAmount * 0.08m, Note = "medium team discount; " };
            }

            if (seatCount >= 10)
            {
                return new DiscountApplication { Amount = baseAmount * 0.04m, Note = "small team discount; " };
            }

            return new DiscountApplication();
        }
    }
}