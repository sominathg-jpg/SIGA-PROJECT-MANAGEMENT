using Microsoft.EntityFrameworkCore;
using SIGA_PROJECT_MANAGEMENT.Data;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Repositories.Services
{
    public class OrganizationService : IOrganization
    {
        private readonly ApplicationDbContext _context;

        public OrganizationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateOrganization(Organization organization)
        {
            var result = await _context.Organizations.AddAsync(organization);
            await _context.SaveChangesAsync();
            if (result.Entity != null)
            {
                return "Organization Created!";
            }
            else
            {
                return "Something is missing, Unable to Create a Organization!";
            }
        }

        public async Task<string> DeleteOrganization(int Id)
        {
            var result = await _context.Organizations.FirstOrDefaultAsync(org => org.Id == Id);
            if (result == null)
            {
                return "Could Not found the Organization";
            }
            else
            {
                await _context.Organizations.Where(org => org.Id == Id).ExecuteDeleteAsync();
                return "Organization Deleted..!";
            }
        }

        public async Task<List<Organization>> GetOrganizationByUserrId(string id)
        {
            List<Organization> organizations = await _context.Organizations.Where(o => o.OwnerId == id).ToListAsync();
            return organizations;
        }

        public async Task<string> UpdateOrganization(int id, OrganizationViewModel organization)
        {

            Organization organization1 = await _context.Organizations.FirstOrDefaultAsync(org => org.Id == id);
            if (organization1 == null)
            {
                return "No such Organization Found!";
            }
            else
            {

                if (!string.IsNullOrEmpty(organization.OrganizationName))
                {
                    organization1.OrganizationName = organization.OrganizationName;
                }
                if (!string.IsNullOrEmpty(organization.Description))
                {
                    organization1.Description = organization.Description;
                }
                if (organization.File != null)
                {
                    organization1.ProfilePic = organization.FilePath;
                }
                if (organization.Subcriptionexpiration != null)
                {
                    organization1.SubscriptionExpires = organization.Subcriptionexpiration;
                }
                if (organization.subscriptionPlan != null)
                {
                    organization1.SubscriptionPlan = organization.subscriptionPlan;
                }
                await _context.Organizations.Where(c => c.Id == id).ExecuteUpdateAsync(org =>
                org.SetProperty(p => p.OrganizationName, organization1.OrganizationName)
                .SetProperty(p => p.Description, organization1.Description)
                .SetProperty(p => p.ProfilePic, organization1.ProfilePic)
                .SetProperty(p => p.SubscriptionPlan, organization1.SubscriptionPlan)
                .SetProperty(p => p.SubscriptionExpires, organization1.SubscriptionExpires)
                );
                await _context.SaveChangesAsync();
                return "Organization Update SuccessFully";
            }
        }
        public async Task<Organization> GetOrganizationById(int id)
        {
            Organization organization = await _context.Organizations.FirstOrDefaultAsync(o => o.Id == id);
            return organization;
        }

        public async Task<List<Organization>> GetOrganizations()
        {
            List<Organization> organizations = await _context.Organizations.ToListAsync();
            return organizations;
        }

      
    }
}
