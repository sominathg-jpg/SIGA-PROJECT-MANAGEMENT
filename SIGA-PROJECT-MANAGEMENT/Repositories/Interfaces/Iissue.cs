using SIGA_PROJECT_MANAGEMENT.Models;

namespace SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces
{
    public interface Iissue
    {
        public Task<string> AddIssue(Issue issue);
        public Task<string> UpdateIssue(int id, Issue issue);
        public Task<string> DeleteIssue(int id);
        public Task<List<Issue>> GetIssuesByProjectId(int projectId);
        public Task<Issue> GetIssueById(int id);
        public Task<string> ChangeStatus(int issueId);
    }
}
