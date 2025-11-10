namespace SIGA_PROJECT_MANAGEMENT.Models
{
    public class Organization
    {
        public int Id { get; set; }
        public string OrganizationName { get; set; }
        public string? Description { get; set; }
        public string? ProfilePic { get; set; }
        public DateTime? CreateAt { get; set; } = DateTime.Now;
        public string OwnerID { get; set; }
        public ApplicationUser Owner { get; set; }
        public ICollection<Team>? Teams { get; set; } = new List<Team>();
        public ICollection<Project>? Projects { get; set; } = new List<Project>();
    }
}
