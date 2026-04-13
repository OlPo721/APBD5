namespace LegacyRenewalApp.Pricing.Support
{
    public class SupportFeePolicy : ISupportFeePolicy
    {
        public decimal Calculate(string normalizedPlanCode, bool includePremiumSupport, out string note)
        {
            note = string.Empty;

            if (!includePremiumSupport)
            {
                return 0m;
            }

            note = "premium support included; ";

            if (normalizedPlanCode == "START")
            {
                return 250m;
            }

            if (normalizedPlanCode == "PRO")
            {
                return 400m;
            }

            if (normalizedPlanCode == "ENTERPRISE")
            {
                return 700m;
            }

            return 0m;
        }
    }
}