using System.ComponentModel.DataAnnotations;

namespace AssetManagement.Models.Maintenance
{
    public class MaintenanceRequestVM
    {
        public Guid AssetId { get; set; }
        public Guid EmployeeId { get; set; }
        public string IssueDescription { get; set; } = string.Empty;
    }
}
