using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DataModel
{
    public class MaintenanceAssignment
    {
        [Key]
        public Guid MaintenanceAssignmentId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid MaintenanceRequestId { get; set; }
        public MaintenanceRequest MaintenanceRequest { get; set; } = null!;

        [Required]
        public Guid EngineerId { get; set; }
        public Employee Engineer { get; set; } = null!;

        public DateTime AssignedDate { get; set; } = DateTime.Now;
    }
}
