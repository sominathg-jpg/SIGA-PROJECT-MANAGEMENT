using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace SIGA_PROJECT_MANAGEMENT.Models
{
    public enum UserRoles
    {
        Admin = 1,
        Client = 2,
        Manager = 3,
        Developer = 4,
        Tester = 5
    }

    public enum UserType
    {
        NormalUser = 1,
        Organization = 2
    }

    public class ApplicationUser : IdentityUser
    {
        // Multi-Tenancy
        public UserType UserType { get; set; } = UserType.NormalUser;

        // Nullable FK to Organization
        public int? OrganizationId { get; set; }
        public virtual Organization? Organization { get; set; }

        // User Details
        public DateTime LastLoginDate { get; set; } = DateTime.Now;
        public DateTime CreateAtDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = false;
        public bool IsFirstLogin { get; set; } = true;

        public string? ProfilePic { get; set; }
        public string? MobileNo { get; set; }
        public string? Description { get; set; }

        // Navigation Properties
        public Team? OwnedTeam { get; set; }
        public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
