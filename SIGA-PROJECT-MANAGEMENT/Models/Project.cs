namespace SIGA_PROJECT_MANAGEMENT.Models
{
    public enum ProcessStatus
    {
        OnHold = 1, Active = 2, Pending = 3
    }
    public class Project
    {

        public int Id { get; set; }

        public string ProjectTitle { get; set; }
        public string Description { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.Now;
        public DateTime EndingAt { get; set; } = DateTime.Now;

        public ProcessStatus ProcessStatu = ProcessStatus.OnHold;

        public string OwnerID { get; set; }
        public ApplicationUser ProjectOwner { get; set; }
        // Foreign Key
        public int OrgID { get; set; }
        // Navigation Property (Many-to-One)
        public Organization Organization { get; set; }

        // Foreign key to Team (One Team → Many Projects)
        public int TeamID { get; set; }
        public Team Team { get; set; }
    }
}
