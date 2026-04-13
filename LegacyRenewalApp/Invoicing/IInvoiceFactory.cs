
using LegacyRenewalApp.Pricing;

namespace LegacyRenewalApp.Invoicing
{
    public interface IInvoiceFactory
    {
        RenewalInvoice Create(
            Customer customer,
            string normalizedPlanCode,
            string normalizedPaymentMethod,
            int seatCount,
            RenewalPricingResult pricing);
    }
}