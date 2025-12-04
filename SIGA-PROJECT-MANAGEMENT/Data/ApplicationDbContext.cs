using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SIGA_PROJECT_MANAGEMENT.Models;

namespace SIGA_PROJECT_MANAGEMENT.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Issue> Issues { get; set; }
        public DbSet<Comment> Comments { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Team>()
                .HasOne(t => t.Organization)
                .WithMany(o => o.Teams)
                .HasForeignKey(t => t.OrgID)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Project>()
                .HasOne(p => p.Organization)
                .WithMany(o => o.Projects)
                .HasForeignKey(p => p.OrgID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Organization>()
          .HasMany(o => o.Users)
          .WithOne(u => u.Organization)
          .HasForeignKey(u => u.OrganizationId)
          .OnDelete(DeleteBehavior.SetNull);

            // 2️⃣ One-to-one: Organization -> Owner
            modelBuilder.Entity<Organization>()
                .HasOne(o => o.Owner)
                .WithMany()
                .HasForeignKey(o => o.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Team>()
                .HasOne(t => t.Owner)
                .WithOne(u => u.OwnedTeam)
                .HasForeignKey<Team>(t => t.OwnerID)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Project>()
                .HasOne(p => p.Team)
                .WithMany(t => t.Projects)
                .HasForeignKey(p => p.TeamID)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<TeamMember>()
                .HasOne(tm => tm.Team)
                .WithMany(t => t.TeamMembers)
                .HasForeignKey(tm => tm.TeamID)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<TeamMember>()
                .HasOne(tm => tm.User)
                .WithMany(u => u.TeamMembers)
                .HasForeignKey(tm => tm.UserId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Project>()
                .HasOne(p => p.ProjectOwner)
                .WithMany()
                .HasForeignKey(p => p.OwnerID)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Issue>()
                .HasOne(i => i.ReportedUser)
                .WithMany()
                .HasForeignKey(i => i.ReportedUserId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Issue>()
                .HasOne(i => i.AssignedUser)
                .WithMany()
                .HasForeignKey(i => i.AssignedUserId)
                .OnDelete(DeleteBehavior.SetNull);


            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Issue)
                .WithMany(i => i.Comments)
                .HasForeignKey(c => c.IssueId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Issue>()
                .HasOne(i => i.ParentIssue)
                .WithMany(i => i.SubTasks)
                .HasForeignKey(i => i.ParentIssueId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>()
                    .Property(u => u.IsFirstLogin)
                  .HasDefaultValue(true);

            modelBuilder.Entity<TeamMember>()
                .Property(e => e.Role)
                .HasConversion<string>();

            // ---- Issue -> ReportedUser (Required) ----
            modelBuilder.Entity<Issue>()
                .HasOne(i => i.ReportedUser)
                .WithMany() // or .WithMany(u => u.ReportedIssues) if you want collection
                .HasForeignKey(i => i.ReportedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---- Issue -> AssignedUser (Optional) ----
            modelBuilder.Entity<Issue>()
                .HasOne(i => i.AssignedUser)
                .WithMany() // or .WithMany(u => u.AssignedIssues)
                .HasForeignKey(i => i.AssignedUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---- Issue -> Project (Required) ----
            modelBuilder.Entity<Issue>()
                .HasOne(i => i.Project)
                .WithMany(p => p.Issues)   // must exist inside Project model
                .HasForeignKey(i => i.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---- Issue -> ParentIssue (Self Reference) ----
            modelBuilder.Entity<Issue>()
                .HasOne(i => i.ParentIssue)
                .WithMany(i => i.SubTasks)
                .HasForeignKey(i => i.ParentIssueId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
