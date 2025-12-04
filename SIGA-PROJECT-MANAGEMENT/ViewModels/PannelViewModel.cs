using Microsoft.AspNetCore.Mvc.Rendering;
using SIGA_PROJECT_MANAGEMENT.Models;

namespace SIGA_PROJECT_MANAGEMENT.ViewModels
{
    // working on the issue and pannel
    public class PannelViewModel
    {
        public int? SelectedProjectId { get; set; }
        public List<SelectListItem>? projectlist { get; set; }
        public List<Issue>? issues { get; set; }
    }
}
