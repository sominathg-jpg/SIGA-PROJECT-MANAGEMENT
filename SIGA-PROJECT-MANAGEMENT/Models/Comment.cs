namespace SIGA_PROJECT_MANAGEMENT.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string Content { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;  
        public int IssueId { get; set; }
        public Issue Issue { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
