namespace LegacyRenewalApp.Pricing.PaymentFees
{
    public interface IPaymentFeePolicy
    {
        bool CanHandle(string normalizedPaymentMethod);
        decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee);
        string Note { get; }
    }
}