using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class StagingSupportEmailListHelper : ListHelper
    {
        public int? Id { get; set; }

        public string? OutlookMessageId { get; set; }

        public string? FromEmail { get; set; }

        public string? FromName { get; set; }

        public string? ToEmail { get; set; }

        public string? CcEmail { get; set; }

        public string? Subject { get; set; }

        public string? Body { get; set; }

        public DateTime? StagingTime { get; set; }

        public int? Status { get; set; }

        public bool? IsHtmlContent { get; set; }

        public string? QuickSearch { get; set; }
        public string? StagingTimeFromDate { get; set; }

        public string? StagingTimeEndDate { get; set; }

    }
}
