using System;
using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DataModel
{
    public class QRCode
    {
        [Key]
        public Guid QRCodeId { get; set; }

        public Guid AssetId { get; set; }

       
        public Asset? Asset { get; set; }

        public string? QRCodeValue { get; set; }

        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        public bool IsPrinted { get; set; } = false;

        public string? Notes { get; set; }
    }
}