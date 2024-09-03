using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class DocumentPrintTemplatesListHelper : ListHelper
    {
        public int RecNo { get; set; }

        public string? Name { get; set; }

        public string? Type { get; set; }

        public string? Description { get; set; }

        public int? IsDefault { get; set; }

        public int? Selected { get; set; }

        public byte[]? TemplateFileBody { get; set; }

        public string QuickSearch { get; set; }
        public string? filepath { get; set; }

    }
}
