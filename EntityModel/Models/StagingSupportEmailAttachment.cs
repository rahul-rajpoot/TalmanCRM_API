using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class StagingSupportEmailAttachment
{
    public int Id { get; set; }

    public int? StagingSupportEmailId { get; set; }

    public string? AttachmentName { get; set; }

    public byte[]? AttachmentContent { get; set; }

    public string OutlookMessageId { get; set; } = null!;

    public string AttachmentPath { get; set; } = null!;
}
