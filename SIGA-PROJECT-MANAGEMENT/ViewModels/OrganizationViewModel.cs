namespace SIGA_PROJECT_MANAGEMENT.ViewModels
{
    public class OrganizationViewModel
    {
        public int? Id { get; set; }
        public string OrganizationName { get; set; } = default!;
        public string? Description { get; set; }

        public IFormFile? File { get; set; }

        public string? FilePath { get; set; }
        public string? subscriptionPlan { get; set; }
        public DateTime? Subcriptionexpiration { get; set; }
    }
}
