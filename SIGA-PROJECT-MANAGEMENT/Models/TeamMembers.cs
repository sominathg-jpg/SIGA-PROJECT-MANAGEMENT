using SIGA_PROJECT_MANAGEMENT.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class TeamMember
{



    [Key]
    public int TeamMemberID { get; set; }

    // Foreign Key to Team
    [Required]
    public int TeamID { get; set; }
    [ForeignKey("Id")]
    public Team Team { get; set; }

    // Foreign Key to ApplicationUser
    [Required]
    public string UserId { get; set; }
    [ForeignKey("Id")]
    public ApplicationUser User { get; set; }

    // Extra attribute

    [Column(TypeName = "nvarchar(50)")]
    public UserRoles Role { get; set; }

}