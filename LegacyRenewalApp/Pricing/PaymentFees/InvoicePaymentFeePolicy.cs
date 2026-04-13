namespace LegacyRenewalApp.Pricing.PaymentFees
{
    public class InvoicePaymentFeePolicy : IPaymentFeePolicy
    {
        public string Note => "invoice payment; ";

        public bool CanHandle(string normalizedPaymentMethod)
        {
            return normalizedPaymentMethod == "INVOICE";
        }

        public decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee)
        {
            return 0m;
        }
    }
}