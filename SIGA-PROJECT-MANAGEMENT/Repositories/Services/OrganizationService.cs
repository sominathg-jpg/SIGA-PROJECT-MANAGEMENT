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

        public Task<string> DeleteOrganization(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Organization>> GetOrganizationByUserrId(int id)
        {
            throw new NotImplementedException();
        }

        public Task<string> UpdateOrganization(int id, OrganizationViewModel organization)
        {
            throw new NotImplementedException();
        }
    }
}
