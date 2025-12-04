using Microsoft.EntityFrameworkCore;
using SIGA_PROJECT_MANAGEMENT.Data;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;

namespace SIGA_PROJECT_MANAGEMENT.Repositories.Services
{
    public class IssueService : Iissue
    {
        private readonly ApplicationDbContext _context;

        public IssueService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<string> AddIssue(Issue issue)
        {
            await _context.Issues.AddAsync(issue);
            await _context.SaveChangesAsync();
            return "Issue Reised..";
        }

        public async Task<string> DeleteIssue(int id)
        {

            Issue issue = await _context.Issues.FirstOrDefaultAsync(x => x.Id == id);
            if (issue != null)
            {
                await _context.Issues.Where(x => x.Id == id).ExecuteDeleteAsync();
                return "Issue deleted...";
            }
            else
            {
                return "Issue not Found";
            }
        }

        public async Task<Issue> GetIssueById(int id)
        {
            return await _context.Issues.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Issue>> GetIssuesByProjectId(int projectId)
        {

            return await _context.Issues.Where(x => x.ProjectId == projectId).ToListAsync();

        }

        public Task<string> UpdateIssue(int id, Issue issue)
        {

            // change the issue infomation
            throw new NotImplementedException();
        }
        public Task<string> ChangeStatus(int issueId)
        {
            // change the status of the issue
            throw new NotImplementedException();
        }
    }
}
