using Microsoft.AspNetCore.Mvc;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.ViewModels;
using Stripe;
using Stripe.Checkout;
using System.Security.Claims;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{
    public class SubscriptionController : Controller
    {

        string publicshableKey = "pk_test_51SaEsB8DP2YcVWYite9ufMjy0i0aklge2fZfpMdvugFtdp6CoJKOiomgATqM9S8kusfknL3yKBOCKokfSforJWWs00YhREloqF";
        string secretKey = "sk_test_51SaEsB8DP2YcVWYijEMIgJwXYLM0FEStb7XDl1h5jy0S6bhLY9sMZMbuHOZxOwnAWRnjfWXi8MLsBD3uS9sVEWvy00Lcw4rXCt";

        private readonly IOrganization organization;

        public SubscriptionController(IOrganization organization)
        {
            this.organization = organization;
        }


        public async Task<IActionResult> StarterMonthly()
        {
            //Checkout("price_1SaakU8DP2YcVWYimm62yPsM");
            StripeConfiguration.ApiKey = secretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                Price = "price_1SaakU8DP2YcVWYimm62yPsM",
                Quantity = 1,
            },
        },
                SuccessUrl = Url.Action("Success", "Subscription", new { plan = "Starter", duration = "Monthly" }, Request.Scheme),
                CancelUrl = Url.Action("Cancel", "Subscription", null, Request.Scheme),
            };

            var service = new SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);

        }
        public IActionResult ProfessionalMonthly()
        {
            //Checkout("price_1SaalB8DP2YcVWYiYGQHUigK");
            StripeConfiguration.ApiKey = secretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                Price = "price_1SaalB8DP2YcVWYiYGQHUigK",
                Quantity = 1,
            },
        },
                SuccessUrl = Url.Action("Success", "Subscription", new { plan = "Professional", duration = "Monthly" }, Request.Scheme),
                CancelUrl = Url.Action("Cancel", "Subscription", null, Request.Scheme),
            };

            var service = new SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);
        }
        public IActionResult EnterpriseMonthly()
        {
            //Checkout("price_1Saalc8DP2YcVWYiYLf02vAM");
            StripeConfiguration.ApiKey = secretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                Price = "price_1Saalc8DP2YcVWYiYLf02vAM",
                Quantity = 1,
            },
        },
                SuccessUrl = Url.Action("Success", "Subscription", new { plan = "Enterprise", duration = "Monthly" }, Request.Scheme),
                CancelUrl = Url.Action("Cancel", "Subscription", null, Request.Scheme),
            };

            var service = new SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);
        }
        public IActionResult StarterYearly()
        {
            //Checkout("price_1SaamR8DP2YcVWYizctCzyiC");
            StripeConfiguration.ApiKey = secretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                Price = "price_1SaamR8DP2YcVWYizctCzyiC",
                Quantity = 1,
            },
        },
                SuccessUrl = Url.Action("Success", "Subscription", new { plan = "Starter", duration = "Yearly" }, Request.Scheme),
                CancelUrl = Url.Action("Cancel", "Subscription", null, Request.Scheme),
            };

            var service = new SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);
        }
        public IActionResult ProfessionalYearly()
        {
            //Checkout("price_1Saamp8DP2YcVWYiXuvlcXUv");
            StripeConfiguration.ApiKey = secretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                Price = "price_1Saamp8DP2YcVWYiXuvlcXUv",
                Quantity = 1,
            },
        },
                SuccessUrl = Url.Action("Success", "Subscription", new { plan = "Professional", duration = "Yearly" }, Request.Scheme),
                CancelUrl = Url.Action("Cancel", "Subscription", null, Request.Scheme),
            };

            var service = new SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);
        }
        public IActionResult EnterpriseYearly()
        {
            //Checkout("price_1Saan98DP2YcVWYix9vyjHBY");
            StripeConfiguration.ApiKey = secretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                Price = "price_1Saan98DP2YcVWYix9vyjHBY",
                Quantity = 1,
            },
        },
                SuccessUrl = Url.Action("Success", "Subscription", new { plan = "Enterprise", duration = "Yearly" }, Request.Scheme),
                CancelUrl = Url.Action("Cancel", "Subscription", null, Request.Scheme),
            };

            var service = new SessionService();
            var session = service.Create(options);

            return Redirect(session.Url);
        }
        public async Task<IActionResult> Success(string plan, string duration)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            List<Organization> org = await organization.GetOrganizationByUserrId(userId);

            if (org[0] != null)
            {

                // send to the update

                OrganizationViewModel model = new OrganizationViewModel
                {
                    subscriptionPlan = plan,
                    Subcriptionexpiration = duration == "Monthly" ? DateTime.UtcNow.AddMonths(1) : DateTime.UtcNow.AddYears(1)
                };
                await organization.UpdateOrganization(org[0].Id, model);
            }

            return View();
        }
        public IActionResult Cancel()
        {

            return View();
        }


        //public IActionResult Checkout(string priceId)
        //{

        //    if (string.IsNullOrEmpty(priceId))
        //        return BadRequest("Invalid plan or duration");
        //    StripeConfiguration.ApiKey = secretKey;
        //    var options = new SessionCreateOptions
        //    {
        //        PaymentMethodTypes = new List<string> { "card" },
        //        Mode = "subscription",
        //        LineItems = new List<SessionLineItemOptions>
        //    {
        //        new SessionLineItemOptions
        //        {
        //            Price = priceId,
        //            Quantity = 1,
        //        },
        //    },
        //        SuccessUrl = Url.Action("Success", "Subscription", null, Request.Scheme),
        //        CancelUrl = Url.Action("Cancel", "Subscription", null, Request.Scheme),
        //    };

        //    var service = new SessionService();
        //    Session session = service.Create(options);

        //    return Redirect(session.Url);
        //}

        //private string GetStripePriceId(string plan, string duration)
        //{
        //    // Replace with your actual Stripe Price IDs
        //    var priceMap = new Dictionary<string, string>
        //{
        //    { "starter-monthly", "price_1SaakU8DP2YcVWYimm62yPsM" },
        //    { "starter-yearly", "price_1SaamR8DP2YcVWYizctCzyiC" },
        //    { "professional-monthly", "price_1SaalB8DP2YcVWYiYGQHUigK" },
        //    { "professional-yearly", "price_1Saamp8DP2YcVWYiXuvlcXUv" },
        //    { "enterprise-monthly", "price_1Saalc8DP2YcVWYiYLf02vAM" },
        //    { "enterprise-yearly", "price_1Saan98DP2YcVWYix9vyjHBY" }
        //};

        //    return priceMap.ContainsKey($"{plan}-{duration}") ? priceMap[$"{plan}-{duration}"] : null;
        //}

    }
}
