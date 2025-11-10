using SIGA_PROJECT_MANAGEMENT.Models;

public class TeamMember
{
    public int TeamMemberID { get; set; }

    // Foreign keys
    public int TeamID { get; set; }
    public Team Team { get; set; }

    public string UserId { get; set; }
    public ApplicationUser User { get; set; }

    // Extra attributes for membership
    public string Role { get; set; }  // e.g., "Developer", "Tester", "Manager"
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}