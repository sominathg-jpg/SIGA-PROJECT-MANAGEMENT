using Microsoft.EntityFrameworkCore;
using SIGA_PROJECT_MANAGEMENT.Data;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;

namespace SIGA_PROJECT_MANAGEMENT.Repositories.Services
{
    public class TeamMemberService : ITeamMember
    {
        private readonly ApplicationDbContext _applicationDbContext;


        public TeamMemberService(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task<List<TeamMember>> GetTeamMembersByTeamId(int id)
        {
            return await _applicationDbContext.TeamMembers.Where(tm => tm.TeamID == id).ToListAsync();
        }


    }
}
