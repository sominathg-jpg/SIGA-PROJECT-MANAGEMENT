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
        public DateTime EndingAt { get; set; }
        public int ProcessStatus { get; set; }

        public string OwnerID { get; set; }
        public ApplicationUser ProjectOwner { get; set; }
        // Foreign Key
        public int OrgID { get; set; }

        public Organization Organization { get; set; }


        public int TeamID { get; set; }
        public Team Team { get; set; }
        public ICollection<Issue> Issues { get; set; } = new List<Issue>();
    }
}
