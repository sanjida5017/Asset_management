using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DataModel
{
    public class Notification
    {
        [Key]
        public Guid NotificationId { get; set; }

        
        public string Message { get; set; } = string.Empty;

        public string? ActionType { get; set; } // e.g., "Create", "Update", "Delete"

        public string? Module { get; set; } // e.g., "Employee", "Asset"

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
