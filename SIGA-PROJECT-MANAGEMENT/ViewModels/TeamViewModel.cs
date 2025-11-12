using Microsoft.AspNetCore.Mvc.Rendering;
using SIGA_PROJECT_MANAGEMENT.Models;

namespace SIGA_PROJECT_MANAGEMENT.ViewModels
{


    public class UserRoleSelection
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string SelectedRole { get; set; }
        public List<SelectListItem> RoleList { get; set; }
    }

    public class TeamViewModel
    {
        public int? Id { set; get; }
        public string? TeamName { get; set; }
        public string? TeamDescription { get; set; }
        public Vicibility? vicibility { get; set; }
        public string? OwnerId { get; set; }
        public int? OrgId { get; set; }
        //public List<UserRoleSelection>? MemberList { get; set; }

        // provideing
        public List<UserRoleSelection> Users { get; set; } = new List<UserRoleSelection>();
        public List<SelectListItem> organizationlist { get; set; }
        public List<SelectListItem> visibilities { get; set; }

    }
}