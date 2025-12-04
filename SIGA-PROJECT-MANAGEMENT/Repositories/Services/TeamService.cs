
using Microsoft.EntityFrameworkCore;
using SIGA_PROJECT_MANAGEMENT.Data;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Repositories.Services
{
    public class TeamService : ITeam
    {
        private readonly ApplicationDbContext _applicationDbContext;


        public TeamService(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }


        public async Task<string> AddMember(string userId, string role, int teamId)
        {

            List<TeamMember> list = await _applicationDbContext.TeamMembers.Where(te => te.TeamID == teamId && te.UserId == userId).ToListAsync();
            if (list.Any())
            {
                return "User Is already Present in same Team with same role";
            }

            TeamMember member = new TeamMember
            {
                UserId = userId,
                TeamID = teamId

            };
            //Admin = 1, Client = 2, Manager = 3, Developer = 4, Tester = 5
            if (role == "Admin")
                member.Role = UserRoles.Admin;
            else if (role == "Client")
                member.Role = UserRoles.Client;
            else if (role == "Manager")
                member.Role = UserRoles.Manager;
            else if (role == "Developer")
                member.Role = UserRoles.Developer;
            else if (role == "Tester")
                member.Role = UserRoles.Tester;

            await _applicationDbContext.TeamMembers.AddAsync(member);
            await _applicationDbContext.SaveChangesAsync();
            return "role is added";
        }

        public async Task<string> AddTeam(TeamViewModel team)
        {

            Team team1 = new Team
            {
                TeamName = team.TeamName,
                Description = team.TeamDescription,
                Vicibility = Vicibility.Private,
                OrgID = (int)team.OrgId,
                OwnerID = team.OwnerId
            };


            // ading a members in memberlist
            var result = await _applicationDbContext.Teams.AddAsync(team1);
            await _applicationDbContext.SaveChangesAsync();
            if (result == null)
            {
                return "Unable to Add";
            }
            return " team Added";
        }

        public async Task<string> DeleteTeam(int teamId)
        {
            await _applicationDbContext.Teams.Where(t => t.Id == teamId).ExecuteDeleteAsync();
            await _applicationDbContext.TeamMembers.Where(obje => obje.TeamID == teamId).ExecuteDeleteAsync();
            await _applicationDbContext.SaveChangesAsync();

            return "Team Deleted";
        }

        public async Task<List<Team>> SelectTeamsByUserId(string userId)
        {

            return await _applicationDbContext.Teams
                .Include(t => t.TeamMembers)
                    .ThenInclude(tm => tm.User)
                .Where(t => t.OwnerID == userId || t.TeamMembers.Any(tm => tm.UserId == userId))
                .ToListAsync();
        }

        public async Task<string> UpdateTeam(int id, TeamViewModel team)
        {



            Team existingTeam = await _applicationDbContext.Teams.FirstOrDefaultAsync(te => te.Id == id);
            if (existingTeam == null)
            {
                return "Team Not Found!";
            }


            if (team.OrgId != null)
            {
                bool orgExists = await _applicationDbContext.Organizations.AnyAsync(o => o.Id == team.OrgId.Value);
                if (!orgExists)
                {
                    return "Organization not found!";
                }
            }


            await _applicationDbContext.Teams
                .Where(c => c.Id == id)
                .ExecuteUpdateAsync(t => t
                    .SetProperty(p => p.TeamName, team.TeamName ?? existingTeam.TeamName)
                    .SetProperty(p => p.Description, team.TeamDescription ?? existingTeam.Description)
                    .SetProperty(p => p.Vicibility, team.vicibility ?? existingTeam.Vicibility)
                    .SetProperty(p => p.OrgID, team.OrgId ?? existingTeam.OrgID)
                );

            return "Team is Updated!";

        }
        public Task<string> ChnageVisibility(Vicibility vicibility)
        {
            throw new NotImplementedException();
        }
        public async Task<Team> GetTeamByID(int teamId)
        {
            return await _applicationDbContext.Teams.Where(team => team.Id == teamId).FirstOrDefaultAsync();
        }
        public async Task<Team> GetMembersByTeamId(int teamId)
        {
            return await _applicationDbContext.Teams.Where(team => team.Id == teamId).FirstOrDefaultAsync();
        }
        public async Task<List<Team>> GetTeams()
        {

            return await _applicationDbContext.Teams.ToListAsync();
        }
    }
}
