using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces
{
    public interface IOrganization
    {
        public Task<string> CreateOrganization(Organization organization);
        public Task<string> UpdateOrganization(int id, OrganizationViewModel organization);
        public Task<string> DeleteOrganization(int Id);
        public Task<List<Organization>> GetOrganizationByUserrId(string id);
        public Task<List<Organization>> GetOrganizations();
        public Task<Organization> GetOrganizationById(int id);



    }
}
