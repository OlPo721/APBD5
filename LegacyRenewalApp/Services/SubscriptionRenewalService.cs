using LegacyRenewalApp.Billing;
using LegacyRenewalApp.Invoicing;
using LegacyRenewalApp.Pricing;
using LegacyRenewalApp.Pricing.Discounts;
using LegacyRenewalApp.Pricing.PaymentFees;
using LegacyRenewalApp.Pricing.Support;
using LegacyRenewalApp.Pricing.Tax;
using LegacyRenewalApp.Repositories;
using LegacyRenewalApp.Validation;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _planRepository;
        private readonly IRenewalValidator _validator;
        private readonly IRenewalPricingService _pricingService;
        private readonly IInvoiceFactory _invoiceFactory;
        private readonly IBillingGateway _billingGateway;

        public SubscriptionRenewalService()
            : this(
                new CustomerRepository(),
                new SubscriptionPlanRepository(),
                new RenewalValidator(),
                new RenewalPricingService(
                    new IDiscountRule[]
                    {
                        new SegmentDiscountRule(),
                        new YearsWithCompanyDiscountRule(),
                        new SeatCountDiscountRule(),
                        new LoyaltyPointsDiscountRule()
                    },
                    new IPaymentFeePolicy[]
                    {
                        new CardPaymentFeePolicy(),
                        new BankTransferPaymentFeePolicy(),
                        new PayPalPaymentFeePolicy(),
                        new InvoicePaymentFeePolicy()
                    },
                    new SupportFeePolicy(),
                    new CountryTaxPolicy()),
                new RenewalInvoiceFactory(),
                new BillingGatewayAdapter())
        {
        }

        internal SubscriptionRenewalService(
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository planRepository,
            IRenewalValidator validator,
            IRenewalPricingService pricingService,
            IInvoiceFactory invoiceFactory,
            IBillingGateway billingGateway)
        {
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _validator = validator;
            _pricingService = pricingService;
            _invoiceFactory = invoiceFactory;
            _billingGateway = billingGateway;
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            _validator.ValidateInput(customerId, planCode, seatCount, paymentMethod);

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();

            var customer = _customerRepository.GetById(customerId);
            var plan = _planRepository.GetByCode(normalizedPlanCode);

            _validator.ValidateCustomer(customer);

            var pricingContext = new RenewalPricingContext
            {
                Customer = customer,
                Plan = plan,
                SeatCount = seatCount,
                NormalizedPlanCode = normalizedPlanCode,
                NormalizedPaymentMethod = normalizedPaymentMethod,
                IncludePremiumSupport = includePremiumSupport,
                UseLoyaltyPoints = useLoyaltyPoints,
                BaseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee
            };

            var pricing = _pricingService.Calculate(pricingContext);

            var invoice = _invoiceFactory.Create(
                customer,
                normalizedPlanCode,
                normalizedPaymentMethod,
                seatCount,
                pricing);

            _billingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                _billingGateway.SendEmail(customer.Email, subject, body);
            }

            return invoice;
        }
    }
}