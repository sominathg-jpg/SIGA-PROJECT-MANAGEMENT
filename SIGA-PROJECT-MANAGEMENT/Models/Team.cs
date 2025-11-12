
namespace SIGA_PROJECT_MANAGEMENT.Models
{


    public enum Vicibility
    {
        Private = 1, Public = 3, Organization = 2
    }
    public class Team
    {
        public int Id { get; set; }

        public string TeamName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public Vicibility Vicibility { get; set; } = Vicibility.Private;

        // nevigation relations between another tables 
        public int OrgID { get; set; }
        public Organization Organization { get; set; }

        public string OwnerID { get; set; }
        public ApplicationUser Owner { get; set; }
        public List<Project> Projects { get; set; } = new List<Project>();
        public List<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();

    }
}