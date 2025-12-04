using Microsoft.AspNetCore.Mvc.Rendering;
using SIGA_PROJECT_MANAGEMENT.Models;

namespace SIGA_PROJECT_MANAGEMENT.ViewModels
{
    public class Member
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
    }
    public class ProjectViewModel
    {
        public int? ProjectId { get; set; }
        public string? ProjectTitle { get; set; }
        public string? Description { get; set; }
        public DateTime? StartedAt { get; set; } = DateTime.Now;
        public DateTime? EndingAt { get; set; } = DateTime.Now;

        public int? ProcessStatu = (int)ProcessStatus.OnHold;
        public string? OwnerID { get; set; }
        public int? OrgID { get; set; }
        // Navigation Property (Many-to-One)
        public int? TeamID { get; set; }
        public List<Member> members { get; set; } = new List<Member>();

        // this is a fields that we are providing for the forms for getting list items 

        public List<SelectListItem> orgnizationslist { get; set; }
        public List<SelectListItem> teamList { get; set; }
        public List<SelectListItem> statulist { get; set; }

    }
}
