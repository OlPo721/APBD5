using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LegacyRenewalApp.Pricing.Discounts;
using LegacyRenewalApp.Pricing.PaymentFees;
using LegacyRenewalApp.Pricing.Support;
using LegacyRenewalApp.Pricing.Tax;

namespace LegacyRenewalApp.Pricing
{
    public class RenewalPricingService : IRenewalPricingService
    {
        private readonly IEnumerable<IDiscountRule> _discountRules;
        private readonly IEnumerable<IPaymentFeePolicy> _paymentFeePolicies;
        private readonly ISupportFeePolicy _supportFeePolicy;
        private readonly ITaxPolicy _taxPolicy;

        public RenewalPricingService(
            IEnumerable<IDiscountRule> discountRules,
            IEnumerable<IPaymentFeePolicy> paymentFeePolicies,
            ISupportFeePolicy supportFeePolicy,
            ITaxPolicy taxPolicy)
        {
            _discountRules = discountRules;
            _paymentFeePolicies = paymentFeePolicies;
            _supportFeePolicy = supportFeePolicy;
            _taxPolicy = taxPolicy;
        }

        public RenewalPricingResult Calculate(RenewalPricingContext context)
        {
            var notes = new StringBuilder();

            decimal discountAmount = 0m;
            foreach (var rule in _discountRules)
            {
                var application = rule.Calculate(context);
                discountAmount += application.Amount;

                if (!string.IsNullOrWhiteSpace(application.Note))
                {
                    notes.Append(application.Note);
                }
            }

            decimal subtotalAfterDiscount = context.BaseAmount - discountAmount;
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes.Append("minimum discounted subtotal applied; ");
            }

            decimal supportFee = _supportFeePolicy.Calculate(
                context.NormalizedPlanCode,
                context.IncludePremiumSupport,
                out var supportNote);

            if (!string.IsNullOrWhiteSpace(supportNote))
            {
                notes.Append(supportNote);
            }

            var paymentPolicy = _paymentFeePolicies.FirstOrDefault(
                policy => policy.CanHandle(context.NormalizedPaymentMethod));

            if (paymentPolicy == null)
            {
                throw new ArgumentException("Unsupported payment method");
            }

            decimal paymentFee = paymentPolicy.Calculate(subtotalAfterDiscount, supportFee);
            notes.Append(paymentPolicy.Note);

            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxRate = _taxPolicy.GetTaxRate(context.Customer.Country);
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes.Append("minimum invoice amount applied; ");
            }

            return new RenewalPricingResult
            {
                BaseAmount = context.BaseAmount,
                DiscountAmount = discountAmount,
                SupportFee = supportFee,
                PaymentFee = paymentFee,
                TaxAmount = taxAmount,
                FinalAmount = finalAmount,
                Notes = notes.ToString().Trim()
            };
        }
    }
}