using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces
{
    public interface ITeam
    {
        public Task<string> AddTeam(TeamViewModel team);
        public Task<string> DeleteTeam(int teamId);
        public Task<Team> GetTeamByID(int teamId);
        public Task<List<Team>> SelectTeamsByUserId(string userId);
        public Task<List<Team>> GetTeams();
        public Task<string> UpdateTeam(int id, TeamViewModel team);
        public Task<string> AddMember(string userId, string role, int teamId);
        public Task<string> ChnageVisibility(Vicibility vicibility);
    }
}
