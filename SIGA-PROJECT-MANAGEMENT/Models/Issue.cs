namespace SIGA_PROJECT_MANAGEMENT.Models
{
    public enum IssueStatus
    {

        Todo = 1,
        InProgrss = 2,
        InReview = 3, Done = 4
    }
    public enum IssuePriority
    {

        Low = 1,
        Medium = 2,
        High = 3, Creatical = 4
    }
    public enum IssueType
    {

        Bug = 1,
        Task = 2,
        Epic = 3,
        SubTask = 4,
        Feature = 5
    }
    public class Issue
    {
        public int Id { get; set; }

        public string IssueTitle { get; set; }
        public string? Description { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.Now;
        public DateTime EndingAt { get; set; } = DateTime.Now;


        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
       public IssueStatus Status { get; set; }= IssueStatus.Todo;
       public IssuePriority Priority { get; set; }= IssuePriority.Low;
       public IssueType IssueType { get; set; }= IssueType.Task;
        public string ReportedUserId { get; set; }
        public ApplicationUser ReportedUser { get; set; }

        // 👇 Foreign key to the user who is assigned/responsible
        public string? AssignedUserId { get; set; }
        public ApplicationUser? AssignedUser { get; set; }

        // Optional self-reference for subtasks
        public int? ParentIssueId { get; set; }
        public Issue? ParentIssue { get; set; }
        public ICollection<Issue> SubTasks { get; set; } = new List<Issue>();
    }
}
