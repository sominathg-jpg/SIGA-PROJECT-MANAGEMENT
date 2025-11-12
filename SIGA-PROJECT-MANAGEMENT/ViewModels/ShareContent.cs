using SIGA_PROJECT_MANAGEMENT.Models;

namespace SIGA_PROJECT_MANAGEMENT.ViewModels
{
    public class ShareContent
    {
        public List<ApplicationUser> users { get; set; }
        public List<Team> Teams { get; set; }
        public List<UserRoles> Roles { get; set; }
    }
}
