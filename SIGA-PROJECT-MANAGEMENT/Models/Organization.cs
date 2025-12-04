using System;
using System.Collections.Generic;

namespace SIGA_PROJECT_MANAGEMENT.Models
{
    public class Organization
    {
        public int Id { get; set; }

        // Basic Details
        public string OrganizationName { get; set; }
        public string? Description { get; set; }
        public string? ProfilePic { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.Now;

        // Owner (first registered organization user)
        public string? OwnerId { get; set; } // matches IdentityUser.Id type
        public virtual ApplicationUser? Owner { get; set; }

        // Multi-Tenant Users
        public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();

        // Subscription Details
        public string? SubscriptionPlan { get; set; }  // Basic, Pro, Enterprise
        public DateTime? SubscriptionExpires { get; set; }

        // Organization Assets
        public ICollection<Team>? Teams { get; set; } = new List<Team>();
        public ICollection<Project>? Projects { get; set; } = new List<Project>();
    }
}
