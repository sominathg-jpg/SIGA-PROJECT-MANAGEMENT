using Microsoft.AspNetCore.Mvc.Rendering;
using SIGA_PROJECT_MANAGEMENT.Models;

namespace SIGA_PROJECT_MANAGEMENT.ViewModels
{
    public class AddMemberViewModel
    {
        public int? Id { get; set; }
        public string? teamName { get; set; }
        public string? TeamDescription { get; set; }
        public ApplicationUser? Owner { get; set; }
        public List<TeamMember> Members { get; set; }
        public List<Project> Projects { get; set; }
        public int? OrgId { get; set; }
        public Vicibility? Vicibility { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // for input data 
        public List<SelectListItem>? roles { get; set; }
        public List<SelectListItem> Users { get; set; }
    }
}
