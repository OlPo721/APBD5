namespace LegacyRenewalApp.Pricing.Tax
{
    public interface ITaxPolicy
    {
        decimal GetTaxRate(string country);
    }
}