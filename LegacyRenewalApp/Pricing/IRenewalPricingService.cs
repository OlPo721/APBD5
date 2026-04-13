namespace LegacyRenewalApp.Pricing
{
    public interface IRenewalPricingService
    {
        RenewalPricingResult Calculate(RenewalPricingContext context);
    }
}