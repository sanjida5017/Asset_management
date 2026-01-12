using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagement.DataModel
{
    public class MaintenanceReport
    {
        [Key]
        public Guid MaintenanceReportId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid MaintenanceRequestId { get; set; }
        public MaintenanceRequest? MaintenanceRequest { get; set; }

        // 🔴 THIS WAS MISSING
        [Required]
        public Guid EngineerId { get; set; }
        public Employee? Engineer { get; set; }

        [Required]
        public string WorkDone { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.Now;
    }
}
