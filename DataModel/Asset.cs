using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AssetManagement.Attributes;

namespace AssetManagement.DataModel
{
    public class Asset
    {
        [Key]
        public Guid AssetId { get; set; }

        public string? AssetCode { get; set; }
         
        public string? Category { get; set; }
         
        public string? Brand { get; set; }
         
        public string? Model { get; set; }

        [NoFutureDate]
        public DateTime? PurchaseDate { get; set; }
         
        public string? PurchaseOrderNo { get; set; }
         
        public string? Supplier { get; set; }
         
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? PurchasePrice { get; set; }

        public DateTime? WarrantyEndDate { get; set; }

        public int Quantity { get; set; }

  
        public string Status { get; set; } = "Available";


        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;
         
    }
}
