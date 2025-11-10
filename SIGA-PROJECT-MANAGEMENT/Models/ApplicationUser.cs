using Microsoft.AspNetCore.Identity;


namespace SIGA_PROJECT_MANAGEMENT.Models
{

    public enum UserRoles
    {
        Admin = 1, Client = 2, Manager = 3, Developer = 4, Tester = 5
    }
    public class ApplicationUser : IdentityUser
    {
        public DateTime LastLoginDate { get; set; } = DateTime.Now;
        public DateTime CreateAtDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = false; 
        public bool IsFirstLogin { get; set; } = true;
        public string? ProfilePic { get; set; }
        public UserRoles? Role { get; set; } = UserRoles.Client;
        //public Team? Team { get; set; }

        public Team OwnedTeam { get; set; }

        public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}