using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DataModel
{
    public class DistributedAsset
    {
        [Key]
        public Guid DistributedAssetId { get; set; } = Guid.NewGuid();

       
        public Guid EmployeeId { get; set; }
        public Employee? Employee { get; set; }

       
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }

        
        public Guid AssetId { get; set; }
        public Asset? Asset { get; set; }

        [Required]
        public DateTime AssignedDate { get; set; }

        public DateTime? EndDate { get; set; }
        [Required]
        public string Status { get; set; } = "Assigned";
        public bool IsActive { get; set; } = true;

        public string? Notes { get; set; }
    }
}
