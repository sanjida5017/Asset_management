namespace AssetManagement.Models.Reports
{
    public class AssetDistributionReportVM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public int TotalAssets { get; set; }
        public int TotalEmployees { get; set; }
        public int AssignedAssets { get; set; }
        public int ReturnedAssets { get; set; }

        public List<AssetDistributionRow> Rows { get; set; } = new();
    }
    public class AssetDistributionRow
    {
        public string Asset { get; set; } = "";
        public string Category { get; set; } = "";
        public string Employee { get; set; } = "";
        public DateTime AssignedDate { get; set; }
        public string Status { get; set; } = "";
    }
}

