namespace LegacyRenewalApp.Pricing.PaymentFees
{
    public class BankTransferPaymentFeePolicy : IPaymentFeePolicy
    {
        public string Note => "bank transfer fee; ";

        public bool CanHandle(string normalizedPaymentMethod)
        {
            return normalizedPaymentMethod == "BANK_TRANSFER";
        }

        public decimal Calculate(decimal subtotalAfterDiscount, decimal supportFee)
        {
            return (subtotalAfterDiscount + supportFee) * 0.01m;
        }
    }
}