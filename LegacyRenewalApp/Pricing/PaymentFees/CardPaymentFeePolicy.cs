namespace LegacyRenewalApp.Pricing.PaymentFees
{
    public class CardPaymentFeePolicy : IPaymentFeePolicy
    {
        public string Note => "card payment fee; ";

        public bool CanHandle(string normalizedPaymentMethod)
        {
            return normalizedPaymentMethod == "CARD";
        }

        public decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee)
        {
            return (subtotalAfterDiscount + supportFee) * 0.02m;
        }
    }
}