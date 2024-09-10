using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class ClientContractAuditLogListHelper : ListHelper
    {
        public int RecNo { get; set; }

        public string? Entity { get; set; }

        public string? Actions { get; set; }

        public int? RecordNo { get; set; }

        public int? ActionBy { get; set; }

        public DateTime? ActionDate { get; set; }

        public string? ActionIpAddres { get; set; }

        public decimal? PrevFee { get; set; }

        public decimal? NewFee { get; set; }

        public int? PrevSupportIncluded { get; set; }

        public int? NewSupportIncluded { get; set; }

        public int? PrevLicencedUsers { get; set; }

        public int? NewLicencedUsers { get; set; }

        public int? PrevCurrentLicencedDbs { get; set; }

        public int? NewCurrentLicencedDbs { get; set; }

        public int? PrevNewLicencedDbs { get; set; }

        public int? NewLicencedDbs { get; set; }

        public string? PrevInvoicePrequency { get; set; }

        public string? NewInvoicePrequency { get; set; }

        public string? PrevAnniversaryMonth { get; set; }

        public string? NewAnniversaryMonth { get; set; }
        public decimal? PreCpiIncrement { get; set; }

        public decimal? NewCpiIncrement { get; set; }

        public int? CpiIncrementRecNo { get; set; }

    }
}
