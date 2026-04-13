namespace LegacyRenewalApp.Pricing.PaymentFees
{
    public class PayPalPaymentFeePolicy : IPaymentFeePolicy
    {
        public string Note => "paypal fee; ";

        public bool CanHandle(string normalizedPaymentMethod)
        {
            return normalizedPaymentMethod == "PAYPAL";
        }

        public decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee)
        {
            return (subtotalAfterDiscount + supportFee) * 0.035m;
        }
    }
}