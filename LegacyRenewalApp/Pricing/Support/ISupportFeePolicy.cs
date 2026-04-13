namespace LegacyRenewalApp.Pricing.Support
{
    public interface ISupportFeePolicy
    {
        decimal Calculate(string normalizedPlanCode, bool includePremiumSupport, out string note);
    }
}