using Microsoft.EntityFrameworkCore;
using SIGA_PROJECT_MANAGEMENT.Data;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Repositories.Services
{

    public class ProjectService : IProject
    {
        private readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> AddProject(ProjectViewModel project)
        {

            Project project1 = new Project
            {
                ProjectTitle = project.ProjectTitle,
                Description = project.Description,
                OwnerID = project.OwnerID,
                TeamID = (int)project.TeamID,
                OrgID = (int)project.OrgID,
                ProcessStatus = (int)project.ProcessStatu
            };
            await _context.AddAsync(project1);
            await _context.SaveChangesAsync();
            return "Project is Created..";
        }

        public async Task<string> UpdateProject(int id, ProjectViewModel model)
        {
            Project project = await _context.Projects.FirstOrDefaultAsync(project => project.Id == id);
            if (project == null)
            {
                return "There is no project found!";
            }
            if (!string.IsNullOrEmpty(model.ProjectTitle))
                project.ProjectTitle = model.ProjectTitle;
            if (!string.IsNullOrEmpty(model.Description))
                project.Description = model.Description;
            if (!string.IsNullOrEmpty(model.OwnerID))
                project.OwnerID = model.OwnerID;
            if (model.TeamID != null)
                project.TeamID = (int)model.TeamID;
            if (model.OrgID != null)
                project.OrgID = (int)model.OrgID;
            if (model.ProcessStatu != null)
                project.ProcessStatus = model.ProcessStatu.Value;
            if (model.StartedAt != null)

                project.StartedAt = model.StartedAt.Value;

            if (model.EndingAt != null)

                project.EndingAt = model.EndingAt.Value;

            Console.WriteLine(project);
            await _context.Projects.Where(c => c.Id == id).ExecuteUpdateAsync(
              prt => prt
              .SetProperty(p => p.ProjectTitle, project.ProjectTitle)
              .SetProperty(p => p.OwnerID, project.OwnerID)
              .SetProperty(p => p.Description, project.Description)
              .SetProperty(p => p.OrgID, project.OrgID)
              .SetProperty(p => p.TeamID, project.TeamID)
              .SetProperty(p => p.StartedAt, project.StartedAt)
              .SetProperty(p => p.EndingAt, project.EndingAt)
              .SetProperty(p => p.ProcessStatus, project.ProcessStatus)
                );
            await _context.SaveChangesAsync();
            return "Project Update SuccessFully";
        }
        public async Task<string> DeleteProject(int id)
        {
            Project? project = await _context.Projects.FirstOrDefaultAsync(pro => pro.Id == id);
            if (project == null)
            {
                return "No Project Found";
            }
            else
            {
                await _context.Projects.Where(project => project.Id == id
                ).ExecuteDeleteAsync();
                return "Project Deleted Successfully!";
            }
        }
        public async Task<Project> GetProjectById(int id)
        {
            return await _context.Projects.FirstOrDefaultAsync(project => project.Id == id);
        }
        public async Task<List<Project>> GetProjectByOrganizationId(int id)
        {
            return await _context.Projects.Where(project => project.OrgID == id).ToListAsync();
        }

        public async Task<List<Project>> GetProjectByUserID(string userId)
        {
            // firstly we are fetching a teams id where user id is given
            var teamIds = await _context.TeamMembers.Where(tm => tm.UserId == userId).Select(tm => tm.TeamID).ToListAsync();
            // based on the that we are fetching all the project those have teamId who present in the list

            return await _context.Projects.Where(p => teamIds.Contains(p.TeamID)).ToListAsync();
        }
        public async Task<List<Project>> GetProjectsByTeamId(int id)
        {
            return await _context.Projects.Where(project => project.TeamID == id).ToListAsync();
        }

    }

}
