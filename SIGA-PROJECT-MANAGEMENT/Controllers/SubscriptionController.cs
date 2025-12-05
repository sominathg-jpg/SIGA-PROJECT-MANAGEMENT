using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SIGA_PROJECT_MANAGEMENT.Constants;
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
        private readonly IOrganization organization;
        private readonly StripeSettings _stripe;
        public SubscriptionController(IOrganization organization, IOptions<StripeSettings> stripeOptions)
        {
            this.organization = organization;
            _stripe = stripeOptions.Value;
        }
        public async Task<IActionResult> StarterMonthly()
        {
            StripeConfiguration.ApiKey = _stripe.SecretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                Price =  _stripe.PriceIds.StarterMonthly,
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
            StripeConfiguration.ApiKey = _stripe.SecretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                 Price =  _stripe.PriceIds.ProfessionalMonthly,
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

            StripeConfiguration.ApiKey = _stripe.SecretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
               Price =  _stripe.PriceIds.EnterpriseMonthly,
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

            StripeConfiguration.ApiKey = _stripe.SecretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                 Price =  _stripe.PriceIds.StarterYearly,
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

            StripeConfiguration.ApiKey = _stripe.SecretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                 Price =  _stripe.PriceIds.ProfessionalYearly,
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

            StripeConfiguration.ApiKey = _stripe.SecretKey;
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                Price =  _stripe.PriceIds.EnterpriseYearly,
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


    }
}
