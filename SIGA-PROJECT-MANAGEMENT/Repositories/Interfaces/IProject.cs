using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces
{
    public interface IProject
    {
        public Task<string> AddProject(ProjectViewModel project);
        public Task<string> DeleteProject(int id);
        public Task<string> UpdateProject(int id, ProjectViewModel model);
        public Task<List<Project>> GetProjectByUserID(string userId);

        public Task<Project> GetProjectById(int id);
        public Task<List<Project>> GetProjectByOrganizationId(int id);
        public Task<List<Project>> GetProjectsByTeamId(int id);
    }
}
