using System.ComponentModel.DataAnnotations;

namespace AssetManagement.Models.Maintenance
{
    public class MaintenanceReportVM
    {
        [Required]
        public Guid MaintenanceRequestId { get; set; }

        [Required]
        public string WorkDone { get; set; } = null!;
    }
}
