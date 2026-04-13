namespace LegacyRenewalApp.Pricing.Discounts
{
    public interface IDiscountRule
    {
        DiscountApplication Calculate(RenewalPricingContext context);
    }
}