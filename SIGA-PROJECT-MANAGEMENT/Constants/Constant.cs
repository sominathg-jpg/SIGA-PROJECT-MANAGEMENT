namespace SIGA_PROJECT_MANAGEMENT.Constants
{
    public class StripeSettings
    {
        public string PublishableKey { get; set; }
        public string SecretKey { get; set; }
        public PriceIds PriceIds { get; set; }
    }

    public class PriceIds
    {
        public string StarterMonthly { get; set; }
        public string ProfessionalMonthly { get; set; }
        public string EnterpriseMonthly { get; set; }
        public string StarterYearly { get; set; }
        public string ProfessionalYearly { get; set; }
        public string EnterpriseYearly { get; set; }
        
    }
}
