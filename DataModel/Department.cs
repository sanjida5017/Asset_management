using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DataModel
{
    public class Department
    {
    [Key]
    public Guid DepartmentId { get; set; } = Guid.NewGuid();

   
    public string? DepartmentName { get; set; }
    
    public string? DepartmentCode { get; set; }

   
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime? CreationDate { get; set; } = DateTime.UtcNow.Date;
}
}
