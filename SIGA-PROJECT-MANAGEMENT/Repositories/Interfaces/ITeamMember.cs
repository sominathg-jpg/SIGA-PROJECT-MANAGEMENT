namespace SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces
{
    public interface ITeamMember
    {
        public Task<List<TeamMember>> GetTeamMembersByTeamId(int id);
    }
}
