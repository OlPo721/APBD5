namespace LegacyRenewalApp.Pricing.Discounts
{
    public class YearsWithCompanyDiscountRule : IDiscountRule
    {
        public DiscountApplication Calculate(RenewalPricingContext context)
        {
            var customer = context.Customer;
            var baseAmount = context.BaseAmount;

            if (customer.YearsWithCompany >= 5)
            {
                return new DiscountApplication { Amount = baseAmount * 0.07m, Note = "long-term loyalty discount; " };
            }

            if (customer.YearsWithCompany >= 2)
            {
                return new DiscountApplication { Amount = baseAmount * 0.03m, Note = "basic loyalty discount; " };
            }

            return new DiscountApplication();
        }
    }
}