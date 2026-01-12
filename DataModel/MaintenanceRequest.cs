using System;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DataModel
{
    public class MaintenanceRequest
    {
        [Key]
        public Guid MaintenanceRequestId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid AssetId { get; set; }
        public Asset? Asset { get; set; }

        // 🔴 THIS IS THE IMPORTANT PART
        [Required]
        public Guid RequestedByEmployeeId { get; set; }
        public Employee? RequestedByEmployee { get; set; }

        [Required]
        public string IssueDescription { get; set; } = string.Empty;

        public string Status { get; set; } = "Requested";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
