using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EntityModel.Models;

public partial class localdbContext : DbContext
{
    public localdbContext()
    {
    }

    public localdbContext(DbContextOptions<localdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspUser> AspUsers { get; set; }

    public virtual DbSet<ClientContractAuditLog> ClientContractAuditLogs { get; set; }

    public virtual DbSet<ClientsSlareport> ClientsSlareports { get; set; }

    public virtual DbSet<CodeVersion> CodeVersions { get; set; }

    public virtual DbSet<CpiIncrement> CpiIncrements { get; set; }

    public virtual DbSet<DocumentPrintTemplate> DocumentPrintTemplates { get; set; }

    public virtual DbSet<Documentfile> Documentfiles { get; set; }

    public virtual DbSet<Emailqueue> Emailqueues { get; set; }

    public virtual DbSet<EmailqueueAttachment> EmailqueueAttachments { get; set; }

    public virtual DbSet<Emailtemplate> Emailtemplates { get; set; }

    public virtual DbSet<EmailtemplateVariable> EmailtemplateVariables { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<InvoiceItem> InvoiceItems { get; set; }

    public virtual DbSet<InvoicePayment> InvoicePayments { get; set; }

    public virtual DbSet<Item> Items { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<LoginRole> LoginRoles { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PrintingLog> PrintingLogs { get; set; }

    public virtual DbSet<Quotation> Quotations { get; set; }

    public virtual DbSet<QuoteAuditLog> QuoteAuditLogs { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<SpApplication> SpApplications { get; set; }

    public virtual DbSet<SpAttachment> SpAttachments { get; set; }

    public virtual DbSet<SpClient> SpClients { get; set; }

    public virtual DbSet<SpClientRelease> SpClientReleases { get; set; }

    public virtual DbSet<SpClientSoftware> SpClientSoftwares { get; set; }

    public virtual DbSet<SpClientSystem> SpClientSystems { get; set; }

    public virtual DbSet<SpClientVisit> SpClientVisits { get; set; }

    public virtual DbSet<SpContact> SpContacts { get; set; }

    public virtual DbSet<SpContactFlag> SpContactFlags { get; set; }

    public virtual DbSet<SpContract> SpContracts { get; set; }

    public virtual DbSet<SpControl> SpControls { get; set; }

    public virtual DbSet<SpInvoice> SpInvoices { get; set; }

    public virtual DbSet<SpMajorRelease> SpMajorReleases { get; set; }

    public virtual DbSet<SpModBudgetHour> SpModBudgetHours { get; set; }

    public virtual DbSet<SpModSrLink> SpModSrLinks { get; set; }

    public virtual DbSet<SpModStatusHistory> SpModStatusHistories { get; set; }

    public virtual DbSet<SpModification> SpModifications { get; set; }

    public virtual DbSet<SpProject> SpProjects { get; set; }

    public virtual DbSet<SpPublicHoliday> SpPublicHolidays { get; set; }

    public virtual DbSet<SpReleaseSoftware> SpReleaseSoftwares { get; set; }

    public virtual DbSet<SpReportsEmailList> SpReportsEmailLists { get; set; }

    public virtual DbSet<SpSoftwareMaster> SpSoftwareMasters { get; set; }

    public virtual DbSet<SpSrbudgetHour> SpSrbudgetHours { get; set; }

    public virtual DbSet<SpSrstatusHistory> SpSrstatusHistories { get; set; }

    public virtual DbSet<SpStaff> SpStaffs { get; set; }

    public virtual DbSet<SpStaffrole> SpStaffroles { get; set; }

    public virtual DbSet<SpSupportRequest> SpSupportRequests { get; set; }

    public virtual DbSet<SpSystemTable> SpSystemTables { get; set; }

    public virtual DbSet<SpTimesheet> SpTimesheets { get; set; }

    public virtual DbSet<SpUserTable> SpUserTables { get; set; }

    public virtual DbSet<SpZip> SpZips { get; set; }

    public virtual DbSet<Spdflog> Spdflogs { get; set; }

    public virtual DbSet<Spdpnd> Spdpnds { get; set; }

    public virtual DbSet<Spfld> Spflds { get; set; }

    public virtual DbSet<Sphol> Sphols { get; set; }

    public virtual DbSet<Spmemo> Spmemos { get; set; }

    public virtual DbSet<Spnum> Spnums { get; set; }

    public virtual DbSet<Spodet> Spodets { get; set; }

    public virtual DbSet<Spord> Spords { get; set; }

    public virtual DbSet<Spsecr> Spsecrs { get; set; }

    public virtual DbSet<Spsupp> Spsupps { get; set; }

    public virtual DbSet<Sptbl> Sptbls { get; set; }

    public virtual DbSet<Sptest> Sptests { get; set; }

    public virtual DbSet<Sptstdf> Sptstdfs { get; set; }

    public virtual DbSet<Sptsterr> Sptsterrs { get; set; }

    public virtual DbSet<Sptstfl> Sptstfls { get; set; }

    public virtual DbSet<Sptstlog> Sptstlogs { get; set; }

    public virtual DbSet<Spusrt> Spusrts { get; set; }

    public virtual DbSet<StagingSupportEmail> StagingSupportEmails { get; set; }

    public virtual DbSet<StagingSupportEmailAttachment> StagingSupportEmailAttachments { get; set; }

    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=OZDOCS12;Initial Catalog=TASP;Integrated Security=True;Trust Server Certificate=True");
    //=> optionsBuilder.UseSqlServer("Data Source=sql-ts01; Initial Catalog=TASP-CRM;Trust Server Certificate=True;uid=ozroot;password=12345678;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspUser>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("PK__AspUser__1B431FB1941B7DCF");

            entity.ToTable("AspUser");

            entity.Property(e => e.RecNo).HasColumnName("recNo");
            entity.Property(e => e.AddedBy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("addedBy");
            entity.Property(e => e.ClientRecNo).HasColumnName("clientRecNo");
            entity.Property(e => e.ContractRecNo).HasColumnName("contractRecNo");
            entity.Property(e => e.CreditNoteNumber).HasColumnName("creditNoteNumber");
            entity.Property(e => e.DateAdded)
                .HasColumnType("datetime")
                .HasColumnName("dateAdded");
            entity.Property(e => e.DateDeleted)
                .HasColumnType("datetime")
                .HasColumnName("dateDeleted");
            entity.Property(e => e.DeletedBy)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("deletedBy");
            entity.Property(e => e.Email)
                .HasColumnType("text")
                .HasColumnName("email");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("invoiceNumber");
            entity.Property(e => e.LoginId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("loginId");
            entity.Property(e => e.PersonName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("personName");
            entity.Property(e => e.Status)
                .HasColumnType("text")
                .HasColumnName("status");
        });

        modelBuilder.Entity<ClientContractAuditLog>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("rec_no");

            entity.ToTable("client_contract_audit_log");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.ActionBy).HasColumnName("action_by");
            entity.Property(e => e.ActionDate)
                .HasColumnType("datetime")
                .HasColumnName("action_date");
            entity.Property(e => e.ActionIpAddres)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("action_ip_addres");
            entity.Property(e => e.Actions)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CpiIncrementRecNo).HasColumnName("cpi_increment_rec_no");
            entity.Property(e => e.Entity)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("entity");
            entity.Property(e => e.NewAnniversaryMonth)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("new_anniversary_month");
            entity.Property(e => e.NewCpiIncrement)
                .HasColumnType("decimal(20, 2)")
                .HasColumnName("new_cpi_increment");
            entity.Property(e => e.NewFee)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("new_fee");
            entity.Property(e => e.NewInvoicePrequency)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("new_invoice_prequency");
            entity.Property(e => e.NewLicencedDbs).HasColumnName("new_licenced_DBs");
            entity.Property(e => e.NewLicencedDbsFee).HasColumnName("new_licenced_dbs_fee");
            entity.Property(e => e.NewLicencedUsers).HasColumnName("new_licenced_users");
            entity.Property(e => e.NewSupportIncluded).HasColumnName("new_support_included");
            entity.Property(e => e.PreCpiIncrement)
                .HasColumnType("decimal(20, 2)")
                .HasColumnName("pre_cpi_increment");
            entity.Property(e => e.PrevAnniversaryMonth)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("prev_anniversary_month");
            entity.Property(e => e.PrevFee)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("prev_fee");
            entity.Property(e => e.PrevInvoicePrequency)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("prev_invoice_prequency");
            entity.Property(e => e.PrevLicencedDbs).HasColumnName("prev_licenced_DBs");
            entity.Property(e => e.PrevLicencedDbsFee).HasColumnName("prev_Licenced_dbs_fee");
            entity.Property(e => e.PrevLicencedUsers).HasColumnName("prev_licenced_users");
            entity.Property(e => e.PrevSupportIncluded).HasColumnName("prev_support_included");
            entity.Property(e => e.RecordNo).HasColumnName("record_no");
        });

        modelBuilder.Entity<ClientsSlareport>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ClientsSLAReport");
        });

        modelBuilder.Entity<CodeVersion>(entity =>
        {
            entity.HasKey(e => e.CvRecno).HasName("pk_cv_recno");

            entity.Property(e => e.CvRecno).HasColumnName("cv_recno");
            entity.Property(e => e.CvCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cv_crdate");
            entity.Property(e => e.CvCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cv_crlogin");
            entity.Property(e => e.CvName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("cv_name");
            entity.Property(e => e.CvType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cv_type");
            entity.Property(e => e.CvUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cv_update");
            entity.Property(e => e.CvUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cv_uplogin");
            entity.Property(e => e.CvVersion)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("cv_version");
        });

        modelBuilder.Entity<CpiIncrement>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("pk_rec_no");

            entity.ToTable("cpi_Increments");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.ClientRecNo).HasColumnName("client_recNo");
            entity.Property(e => e.CpiIncrement1)
                .HasColumnType("decimal(20, 2)")
                .HasColumnName("cpi_increment");
            entity.Property(e => e.CreateDate)
                .HasColumnType("datetime")
                .HasColumnName("create_date");
            entity.Property(e => e.CreatedByRecno).HasColumnName("created_by_recno");
            entity.Property(e => e.LastUpdateBy).HasColumnName("last_update_by");
            entity.Property(e => e.LastUpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("last_update_date");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("status");
            entity.Property(e => e.Years).HasColumnName("years");
        });

        modelBuilder.Entity<DocumentPrintTemplate>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("document_print_template_pkey");

            entity.ToTable("document_print_template");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.IsDefault)
                .HasDefaultValue(0)
                .HasColumnName("is_default");
            entity.Property(e => e.Name)
                .HasColumnType("text")
                .HasColumnName("name");
            entity.Property(e => e.Selected)
                .HasDefaultValue(0)
                .HasColumnName("selected");
            entity.Property(e => e.TemplateFileBody).HasColumnName("template_file_body");
            entity.Property(e => e.Type)
                .HasColumnType("text")
                .HasColumnName("type");
        });

        modelBuilder.Entity<Documentfile>(entity =>
        {
            entity.HasKey(e => e.Recno).HasName("pk_recno");

            entity.ToTable("documentfile");

            entity.Property(e => e.Recno).HasColumnName("recno");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("category_name");
            entity.Property(e => e.ClientRecno).HasColumnName("client_recno");
            entity.Property(e => e.CreatedbyName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("createdby_name");
            entity.Property(e => e.CreatedbyRecno).HasColumnName("createdby_recno");
            entity.Property(e => e.CreationDate)
                .HasColumnType("datetime")
                .HasColumnName("creation_date");
            entity.Property(e => e.EntityType)
                .HasDefaultValue(0)
                .HasColumnName("entity_type");
            entity.Property(e => e.FileExtension)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("file_extension");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("file_name");
            entity.Property(e => e.FileSize).HasColumnName("file_size");
            entity.Property(e => e.FileUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("file_url");
            entity.Property(e => e.Islink).HasColumnName("islink");
            entity.Property(e => e.Ispublic).HasColumnName("ispublic");
            entity.Property(e => e.LastModifiedDate)
                .HasColumnType("datetime")
                .HasColumnName("last_modified_date");
            entity.Property(e => e.Tags)
                .HasColumnType("text")
                .HasColumnName("tags");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("title");
        });

        modelBuilder.Entity<Emailqueue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Emailque__3213E83F50192EFF");

            entity.ToTable("Emailqueue");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BccEmail)
                .HasColumnType("text")
                .HasColumnName("bcc_email");
            entity.Property(e => e.Body)
                .HasColumnType("text")
                .HasColumnName("body");
            entity.Property(e => e.CcEmail)
                .HasColumnType("text")
                .HasColumnName("cc_email");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("created_by");
            entity.Property(e => e.FromEmail)
                .HasColumnType("text")
                .HasColumnName("from_email");
            entity.Property(e => e.FromName)
                .HasColumnType("text")
                .HasColumnName("from_name");
            entity.Property(e => e.IsHtmlContent)
                .HasDefaultValue(false)
                .HasColumnName("is_html_content");
            entity.Property(e => e.LastFailTime)
                .HasColumnType("datetime")
                .HasColumnName("last_fail_time");
            entity.Property(e => e.LastUpdated)
                .HasColumnType("datetime")
                .HasColumnName("last_updated");
            entity.Property(e => e.QueueTime)
                .HasColumnType("datetime")
                .HasColumnName("queue_time");
            entity.Property(e => e.ReplyTo)
                .HasColumnType("text")
                .HasColumnName("reply_to");
            entity.Property(e => e.SentFailCount)
                .HasDefaultValue(0)
                .HasColumnName("sent_fail_count");
            entity.Property(e => e.SentFailedError)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("sent_failed_error");
            entity.Property(e => e.SentTime)
                .HasColumnType("datetime")
                .HasColumnName("sent_time");
            entity.Property(e => e.Status)
                .HasDefaultValue(0)
                .HasColumnName("status");
            entity.Property(e => e.Subject)
                .HasColumnType("text")
                .HasColumnName("subject");
            entity.Property(e => e.TemplateId).HasColumnName("template_id");
            entity.Property(e => e.TemplateType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("template_type");
            entity.Property(e => e.ToEmail)
                .HasColumnType("text")
                .HasColumnName("to_email");
        });

        modelBuilder.Entity<EmailqueueAttachment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Emailque__3213E83F04804C09");

            entity.ToTable("Emailqueue_Attachment");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AttachmentContent)
                .HasMaxLength(1)
                .HasColumnName("attachment_content");
            entity.Property(e => e.AttachmentName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("attachment_name");
            entity.Property(e => e.EmailqueueId).HasColumnName("emailqueue_id");
        });

        modelBuilder.Entity<Emailtemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__emailtem__3213E83F52BFC8C9");

            entity.ToTable("emailtemplate");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BccEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("bcc_email");
            entity.Property(e => e.CcEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("cc_email");
            entity.Property(e => e.Content)
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.Events)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("events");
            entity.Property(e => e.IsDefault).HasColumnName("is_default");
            entity.Property(e => e.IsEnable).HasColumnName("is_enable");
            entity.Property(e => e.LastUpdated)
                .HasColumnType("datetime")
                .HasColumnName("last_updated");
            entity.Property(e => e.LastUpdatedBy).HasColumnName("last_updated_by");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Subject)
                .HasColumnType("text")
                .HasColumnName("subject");
            entity.Property(e => e.TemplateType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("template_type");
            entity.Property(e => e.ToEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("to_email");
        });

        modelBuilder.Entity<EmailtemplateVariable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__emailtem__3213E83FA7463614");

            entity.ToTable("emailtemplate_variable");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DefaultValue)
                .HasColumnType("text")
                .HasColumnName("default_value");
            entity.Property(e => e.IsEnable).HasColumnName("is_enable");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.TemplateType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("template_type");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceNumber).HasName("PK__invoice__8081A63BE922188F");

            entity.ToTable("invoice");

            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("invoice_number");
            entity.Property(e => e.BillBuildingName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("bill_building_name");
            entity.Property(e => e.BillCountry)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("bill_country");
            entity.Property(e => e.BillEmail)
                .HasMaxLength(70)
                .IsUnicode(false)
                .HasColumnName("bill_email");
            entity.Property(e => e.BillFax)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("bill_fax");
            entity.Property(e => e.BillPhone)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("bill_phone");
            entity.Property(e => e.BillPostcode)
                .HasMaxLength(9)
                .IsUnicode(false)
                .HasColumnName("bill_postcode");
            entity.Property(e => e.BillState)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("bill_state");
            entity.Property(e => e.BillStreetName)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("bill_street_name");
            entity.Property(e => e.CuRecNo).HasColumnName("cu_rec_no");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("currency");
            entity.Property(e => e.DueDate)
                .HasColumnType("datetime")
                .HasColumnName("due_date");
            entity.Property(e => e.InvoiceDate)
                .HasColumnType("datetime")
                .HasColumnName("invoice_date");
            entity.Property(e => e.InvoiceGst)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("invoice_gst");
            entity.Property(e => e.InvoiceTotalExGst)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("invoice_total_ex_gst");
            entity.Property(e => e.InvoiceTotalInclGst)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("invoice_total_incl_gst");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("invoice_type");
            entity.Property(e => e.IssueDate)
                .HasColumnType("datetime")
                .HasColumnName("issue_date");
            entity.Property(e => e.OutstandingAmount)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("outstanding_amount");
            entity.Property(e => e.PaidAmount)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("paid_amount");
            entity.Property(e => e.QuoteRecNo).HasColumnName("quote_rec_no");
            entity.Property(e => e.SrRecNo).HasColumnName("sr_rec_no");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TotalCreditAmount)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("total_credit_amount");
        });

        modelBuilder.Entity<InvoiceItem>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("PK__invoice___97D3B39F57F79AE7");

            entity.ToTable("invoice_item");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("invoice_number");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("item_code");
            entity.Property(e => e.ItemDescription)
                .HasColumnType("text")
                .HasColumnName("item_description");
            entity.Property(e => e.LineTotalExTax)
                .HasColumnType("money")
                .HasColumnName("line_total_ex_tax");
            entity.Property(e => e.LineTotalIncTax)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("line_total_inc_tax");
            entity.Property(e => e.LineType).HasColumnName("line_type");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.UnitPriceExTax)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("unit_price_ex_tax");
            entity.Property(e => e.UnitPriceIncTax)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("unit_price_inc_tax");
        });

        modelBuilder.Entity<InvoicePayment>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("invoice_payment_pkey");

            entity.ToTable("invoice_payment");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.Appliedby).HasColumnName("appliedby");
            entity.Property(e => e.DateApplied)
                .HasColumnType("datetime")
                .HasColumnName("date_applied");
            entity.Property(e => e.InvoiceDate)
                .HasColumnType("datetime")
                .HasColumnName("invoice_date");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("invoice_number");
            entity.Property(e => e.InvoiceTotal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("invoice_total");
            entity.Property(e => e.OutstandingAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("outstanding_amount");
            entity.Property(e => e.PaymentAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("payment_amount");
            entity.Property(e => e.PaymentRecno).HasColumnName("payment_recno");
            entity.Property(e => e.Paymentdate)
                .HasColumnType("datetime")
                .HasColumnName("paymentdate");
        });

        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("PK__item__97D3B39F101FB646");

            entity.ToTable("item");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("code");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UnitPriceExTax)
                .HasColumnType("numeric(13, 2)")
                .HasColumnName("unit_price_ex_tax");
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.RecNo);

            entity.ToTable("Login");

            entity.Property(e => e.RecNo).HasColumnName("recNo");
            entity.Property(e => e.AuthToken)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("auth_token");
            entity.Property(e => e.LoginId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("loginId");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UserImage).HasColumnName("user_image");
            entity.Property(e => e.UserType)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("user_type");
        });

        modelBuilder.Entity<LoginRole>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("Login_owner_pkey");

            entity.ToTable("Login_role");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.EntityRecNo).HasColumnName("entity_rec_no");
            entity.Property(e => e.LoginId).HasColumnName("login_id");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.RecNo);

            entity.ToTable("payment");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.ClientRecNo).HasColumnName("client_rec_no");
            entity.Property(e => e.Comments)
                .HasColumnType("text")
                .HasColumnName("comments");
            entity.Property(e => e.Credit)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("credit");
            entity.Property(e => e.LastAllocatedDate)
                .HasColumnType("datetime")
                .HasColumnName("last_allocated_date");
            entity.Property(e => e.PaidStatusRecordedBy).HasColumnName("paid_status_recorded_by");
            entity.Property(e => e.PaidStatusRecordedOn)
                .HasColumnType("datetime")
                .HasColumnName("paid_status_recorded_on");
            entity.Property(e => e.PaymentDate)
                .HasColumnType("datetime")
                .HasColumnName("payment_date");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("payment_method");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Total)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total");
            entity.Property(e => e.TotalAmtAllocated)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_amt_allocated");
        });

        modelBuilder.Entity<PrintingLog>(entity =>
        {
            entity.HasKey(e => e.LineNo).HasName("printing_log_pkey");

            entity.ToTable("Printing_Log");

            entity.Property(e => e.LineNo).HasColumnName("line_no");
            entity.Property(e => e.Message)
                .HasColumnType("text")
                .HasColumnName("message");
            entity.Property(e => e.Path)
                .HasColumnType("text")
                .HasColumnName("path");
            entity.Property(e => e.StackTrace)
                .HasColumnType("text")
                .HasColumnName("stack_trace");
            entity.Property(e => e.Time)
                .HasColumnType("datetime")
                .HasColumnName("time");
        });

        modelBuilder.Entity<Quotation>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("PK__Quotatio__97D3B39F6D5363E5");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.AcceptedBy).HasColumnName("accepted_by");
            entity.Property(e => e.AcceptedOn)
                .HasColumnType("datetime")
                .HasColumnName("accepted_on");
            entity.Property(e => e.Charges)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("charges");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.CuCtRecno).HasColumnName("cu_ct_recno");
            entity.Property(e => e.CuRecNo).HasColumnName("cu_rec_no");
            entity.Property(e => e.DeliveryDays).HasColumnName("delivery_days");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.MoRecno).HasColumnName("mo_recno");
            entity.Property(e => e.Notes)
                .HasColumnType("text")
                .HasColumnName("notes");
            entity.Property(e => e.QuotationDate)
                .HasColumnType("datetime")
                .HasColumnName("quotation_date");
            entity.Property(e => e.QuoteNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("quote_no");
            entity.Property(e => e.ResponceRecordedBy).HasColumnName("responce_recorded_by");
            entity.Property(e => e.ResponceRecordedOn)
                .HasColumnType("datetime")
                .HasColumnName("responce_recorded_on");
            entity.Property(e => e.ReviewBy).HasColumnName("review_by");
            entity.Property(e => e.ReviewDate)
                .HasColumnType("datetime")
                .HasColumnName("review_date");
            entity.Property(e => e.SendDate)
                .HasColumnType("datetime")
                .HasColumnName("send_date");
            entity.Property(e => e.SrRecno).HasColumnName("sr_recno");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("title");
        });

        modelBuilder.Entity<QuoteAuditLog>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("PK__quote_au__97D3B39F1164C1FD");

            entity.ToTable("quote_audit_log");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.Action).HasColumnName("action");
            entity.Property(e => e.ActionBy).HasColumnName("action_by");
            entity.Property(e => e.ActionDateTime)
                .HasColumnType("datetime")
                .HasColumnName("action_date_time");
            entity.Property(e => e.Message)
                .HasColumnType("text")
                .HasColumnName("message");
            entity.Property(e => e.QuoteRecNo).HasColumnName("quote_rec_no");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("PK__setting__97D3B39F02D1387F");

            entity.ToTable("setting");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.NextInvoiceNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("next_invoice_number");
        });

        modelBuilder.Entity<SpApplication>(entity =>
        {
            entity.HasKey(e => e.AmRecno).HasName("pk_am_recno");

            entity.ToTable("spApplications");

            entity.HasIndex(e => e.AmChgdate, "AM_CHGDATE");

            entity.HasIndex(e => e.AmCode, "uix_am_code").IsUnique();

            entity.Property(e => e.AmRecno).HasColumnName("am_recno");
            entity.Property(e => e.AmChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("am_chgdate");
            entity.Property(e => e.AmCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_code");
            entity.Property(e => e.AmCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("am_crdate");
            entity.Property(e => e.AmCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("am_crlogin");
            entity.Property(e => e.AmCrsfrn).HasColumnName("am_crsfrn");
            entity.Property(e => e.AmCusmloc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_cusmloc");
            entity.Property(e => e.AmCusrloc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_cusrloc");
            entity.Property(e => e.AmDetdesc)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("am_detdesc");
            entity.Property(e => e.AmGendesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_gendesc");
            entity.Property(e => e.AmHoldF).HasColumnName("am_hold_f");
            entity.Property(e => e.AmInext)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_inext");
            entity.Property(e => e.AmInloc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_inloc");
            entity.Property(e => e.AmLangtyp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_langtyp");
            entity.Property(e => e.AmOutmext)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_outmext");
            entity.Property(e => e.AmOutmloc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_outmloc");
            entity.Property(e => e.AmOutrext)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_outrext");
            entity.Property(e => e.AmOutrloc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("am_outrloc");
            entity.Property(e => e.AmPjrecno).HasColumnName("am_pjrecno");
            entity.Property(e => e.AmUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("am_update");
            entity.Property(e => e.AmUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("am_uplogin");
            entity.Property(e => e.AmUpsfrn).HasColumnName("am_upsfrn");
            entity.Property(e => e.ChangeStatusBy).HasColumnName("change_status_by");
            entity.Property(e => e.ChangeStatusDate)
                .HasColumnType("datetime")
                .HasColumnName("change_status_Date");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<SpAttachment>(entity =>
        {
            entity.HasKey(e => e.AtRecno).HasName("pk_at_recno");

            entity.ToTable("spAttachments");

            entity.HasIndex(e => e.AtChgdate, "AT_CHGDATE");

            entity.HasIndex(e => e.AtMorecno, "AT_MORECNO");

            entity.Property(e => e.AtRecno).HasColumnName("at_recno");
            entity.Property(e => e.AtChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("at_chgdate");
            entity.Property(e => e.AtCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("at_crdate");
            entity.Property(e => e.AtCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("at_crlogin");
            entity.Property(e => e.AtCrsfrn).HasColumnName("at_crsfrn");
            entity.Property(e => e.AtDate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("at_date");
            entity.Property(e => e.AtDesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("at_desc");
            entity.Property(e => e.AtFname)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("at_fname");
            entity.Property(e => e.AtItemid)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("at_itemid");
            entity.Property(e => e.AtMorecno).HasColumnName("at_morecno");
            entity.Property(e => e.AtSrrecno).HasColumnName("at_srrecno");
            entity.Property(e => e.AtUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("at_update");
            entity.Property(e => e.AtUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("at_uplogin");
            entity.Property(e => e.AtUpsfrn).HasColumnName("at_upsfrn");
            entity.Property(e => e.TsRecno).HasColumnName("ts_recno");
        });

        modelBuilder.Entity<SpClient>(entity =>
        {
            entity.HasKey(e => e.CuRecno).HasName("pk_cu_recno");

            entity.ToTable("spClients");

            entity.HasIndex(e => e.CuChgdate, "CU_CHGDATE");

            entity.HasIndex(e => e.CuCurecno, "CU_CURECNO");

            entity.HasIndex(e => e.CuName, "CU_NAME");

            entity.HasIndex(e => e.CuNo, "CU_OBSOL_F");

            entity.HasIndex(e => e.CuNo, "uix_CU_NO").IsUnique();

            entity.Property(e => e.CuRecno).HasColumnName("cu_recno");
            entity.Property(e => e.CpiIncrement)
                .HasColumnType("decimal(20, 2)")
                .HasColumnName("cpiIncrement");
            entity.Property(e => e.CreditAmount)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("credit_amount");
            entity.Property(e => e.CuAbvdial)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_abvdial");
            entity.Property(e => e.CuAccsfrn).HasColumnName("cu_accsfrn");
            entity.Property(e => e.CuAdd1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_add1");
            entity.Property(e => e.CuAdd2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_add2");
            entity.Property(e => e.CuBckupdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cu_bckupdt");
            entity.Property(e => e.CuBckupro)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_bckupro");
            entity.Property(e => e.CuChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cu_chgdate");
            entity.Property(e => e.CuCnfrmdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cu_cnfrmdt");
            entity.Property(e => e.CuCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cu_crdate");
            entity.Property(e => e.CuCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cu_crlogin");
            entity.Property(e => e.CuCrm)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_crm");
            entity.Property(e => e.CuCrmflg).HasColumnName("cu_crmflg");
            entity.Property(e => e.CuCrsfrn).HasColumnName("cu_crsfrn");
            entity.Property(e => e.CuCtrxip)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_ctrxip");
            entity.Property(e => e.CuCtrxpw)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_ctrxpw");
            entity.Property(e => e.CuCtrxusr)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_ctrxusr");
            entity.Property(e => e.CuCtry)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_ctry");
            entity.Property(e => e.CuCurecno).HasColumnName("cu_curecno");
            entity.Property(e => e.CuDisk)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_disk");
            entity.Property(e => e.CuDistrib)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_distrib");
            entity.Property(e => e.CuFaxno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_faxno");
            entity.Property(e => e.CuFmsdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cu_fmsdate");
            entity.Property(e => e.CuFmsfee)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("cu_fmsfee");
            entity.Property(e => e.CuHoldF).HasColumnName("cu_hold_f");
            entity.Property(e => e.CuHtmmail).HasColumnName("cu_htmmail");
            entity.Property(e => e.CuIndstry)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_indstry");
            entity.Property(e => e.CuIntcomm)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("cu_intcomm");
            entity.Property(e => e.CuIntpwd)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_intpwd");
            entity.Property(e => e.CuIntsec)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_intsec");
            entity.Property(e => e.CuLgofl)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_lgofl");
            entity.Property(e => e.CuLogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_login");
            entity.Property(e => e.CuLupdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cu_lupdate");
            entity.Property(e => e.CuManflg).HasColumnName("cu_manflg");
            entity.Property(e => e.CuModemno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_modemno");
            entity.Property(e => e.CuModemty)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_modemty");
            entity.Property(e => e.CuName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_name");
            entity.Property(e => e.CuNetwork)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_network");
            entity.Property(e => e.CuNo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_no");
            entity.Property(e => e.CuObsolF).HasColumnName("cu_obsol_f");
            entity.Property(e => e.CuOnweb).HasColumnName("cu_onweb");
            entity.Property(e => e.CuOpsys)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_opsys");
            entity.Property(e => e.CuOsverno)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_osverno");
            entity.Property(e => e.CuPayterm)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_payterm");
            entity.Property(e => e.CuPgxm)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_pgxm");
            entity.Property(e => e.CuPostcde)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_postcde");
            entity.Property(e => e.CuPsadd1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_psadd1");
            entity.Property(e => e.CuPsadd2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_psadd2");
            entity.Property(e => e.CuPsctry)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_psctry");
            entity.Property(e => e.CuPspcode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_pspcode");
            entity.Property(e => e.CuPsstate)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_psstate");
            entity.Property(e => e.CuPstown)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_pstown");
            entity.Property(e => e.CuPxverno)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_pxverno");
            entity.Property(e => e.CuRdpip)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_rdpip");
            entity.Property(e => e.CuRdppwrd)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_rdppwrd");
            entity.Property(e => e.CuRdpuser)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_rdpuser");
            entity.Property(e => e.CuRegncde)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_regncde");
            entity.Property(e => e.CuRelmthd)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_relmthd");
            entity.Property(e => e.CuRelnote)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("cu_relnote");
            entity.Property(e => e.CuRptdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cu_rptdate");
            entity.Property(e => e.CuSftdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cu_sftdate");
            entity.Property(e => e.CuState)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_state");
            entity.Property(e => e.CuSuphold).HasColumnName("cu_suphold");
            entity.Property(e => e.CuSupsw)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_supsw");
            entity.Property(e => e.CuSwemail)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("cu_swemail");
            entity.Property(e => e.CuTape)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_tape");
            entity.Property(e => e.CuTelno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_telno");
            entity.Property(e => e.CuTestsys).HasColumnName("cu_testsys");
            entity.Property(e => e.CuTmF).HasColumnName("cu_tm_f");
            entity.Property(e => e.CuTmday)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("cu_tmday");
            entity.Property(e => e.CuTmhour)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("cu_tmhour");
            entity.Property(e => e.CuTmonweb).HasColumnName("cu_tmonweb");
            entity.Property(e => e.CuTown)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_town");
            entity.Property(e => e.CuTowncde)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_towncde");
            entity.Property(e => e.CuType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_type");
            entity.Property(e => e.CuUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cu_update");
            entity.Property(e => e.CuUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cu_uplogin");
            entity.Property(e => e.CuUpsfrn).HasColumnName("cu_upsfrn");
            entity.Property(e => e.CuUser1)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_user1");
            entity.Property(e => e.CuUser2)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_user2");
            entity.Property(e => e.CuUsrsfrn).HasColumnName("cu_usrsfrn");
            entity.Property(e => e.CuVpnip)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_vpnip");
            entity.Property(e => e.CuVpnpwrd)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_vpnpwrd");
            entity.Property(e => e.CuVpnuser)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_vpnuser");
            entity.Property(e => e.CuWebaddr)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cu_webaddr");
            entity.Property(e => e.OverrideCpiIncr).HasColumnName("override_Cpi_Incr");
            entity.Property(e => e.ReleaseInstallBy)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("release_install_by");
            entity.Property(e => e.SlaFromDate)
                .HasColumnType("datetime")
                .HasColumnName("sla_from_date");
            entity.Property(e => e.SlaHrUsed)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("sla_hr_used");
            entity.Property(e => e.SlaToDate)
                .HasColumnType("datetime")
                .HasColumnName("sla_to_date");
            entity.Property(e => e.TotalDueAmount)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("total_due_amount");
            entity.Property(e => e.TotalSlaHr)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total_sla_hr");
        });

        modelBuilder.Entity<SpClientRelease>(entity =>
        {
            entity.HasKey(e => e.CrRecno).HasName("pk_cr_recno");

            entity.ToTable("spClientReleases");

            entity.HasIndex(e => e.CrChgdate, "CR_CHGDATE");

            entity.HasIndex(e => e.CrSfrecno, "CR_SFRECNO");

            entity.Property(e => e.CrRecno).HasColumnName("cr_recno");
            entity.Property(e => e.CrAldate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cr_aldate");
            entity.Property(e => e.CrAtdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cr_atdate");
            entity.Property(e => e.CrChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cr_chgdate");
            entity.Property(e => e.CrCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cr_crdate");
            entity.Property(e => e.CrCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cr_crlogin");
            entity.Property(e => e.CrCrsfrn).HasColumnName("cr_crsfrn");
            entity.Property(e => e.CrCurecno).HasColumnName("cr_curecno");
            entity.Property(e => e.CrEldate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cr_eldate");
            entity.Property(e => e.CrEtdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cr_etdate");
            entity.Property(e => e.CrGendesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cr_gendesc");
            entity.Property(e => e.CrLogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cr_login");
            entity.Property(e => e.CrMrrecno).HasColumnName("cr_mrrecno");
            entity.Property(e => e.CrNotes)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("cr_notes");
            entity.Property(e => e.CrSfrecno).HasColumnName("cr_sfrecno");
            entity.Property(e => e.CrUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cr_update");
            entity.Property(e => e.CrUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cr_uplogin");
            entity.Property(e => e.CrUpsfrn).HasColumnName("cr_upsfrn");
            entity.Property(e => e.CrUsrsfrn).HasColumnName("cr_usrsfrn");
            entity.Property(e => e.IsApplied).HasColumnName("is_applied");
            entity.Property(e => e.IsSend).HasColumnName("is_send");
            entity.Property(e => e.LiveBy).HasColumnName("live_by");
            entity.Property(e => e.SendBy).HasColumnName("send_by");
            entity.Property(e => e.SendDate)
                .HasColumnType("datetime")
                .HasColumnName("send_date");
        });

        modelBuilder.Entity<SpClientSoftware>(entity =>
        {
            entity.HasKey(e => e.CwRecno).HasName("pk_cw_recno");

            entity.ToTable("spClientSoftware");

            entity.HasIndex(e => e.CwChgdate, "CW_CHGDATE");

            entity.Property(e => e.CwRecno).HasColumnName("cw_recno");
            entity.Property(e => e.CwChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cw_chgdate");
            entity.Property(e => e.CwCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cw_crdate");
            entity.Property(e => e.CwCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cw_crlogin");
            entity.Property(e => e.CwCrsfrn).HasColumnName("cw_crsfrn");
            entity.Property(e => e.CwCurecno).HasColumnName("cw_curecno");
            entity.Property(e => e.CwCusfext)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cw_cusfext");
            entity.Property(e => e.CwCusfloc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cw_cusfloc");
            entity.Property(e => e.CwCusfnam)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cw_cusfnam");
            entity.Property(e => e.CwDateins)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cw_dateins");
            entity.Property(e => e.CwDateprv)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cw_dateprv");
            entity.Property(e => e.CwDatesnd)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cw_datesnd");
            entity.Property(e => e.CwExits)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("cw_exits");
            entity.Property(e => e.CwFrstrun)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cw_frstrun");
            entity.Property(e => e.CwHoldF).HasColumnName("cw_hold_f");
            entity.Property(e => e.CwInscmd)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("cw_inscmd");
            entity.Property(e => e.CwInstrun)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cw_instrun");
            entity.Property(e => e.CwLastrun)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("cw_lastrun");
            entity.Property(e => e.CwLoads)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("cw_loads");
            entity.Property(e => e.CwSmrecno).HasColumnName("cw_smrecno");
            entity.Property(e => e.CwUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cw_update");
            entity.Property(e => e.CwUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cw_uplogin");
            entity.Property(e => e.CwUpsfrn).HasColumnName("cw_upsfrn");
            entity.Property(e => e.CwVersins)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cw_versins");
            entity.Property(e => e.CwVersprv)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cw_versprv");
            entity.Property(e => e.CwVerssnd)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cw_verssnd");

            entity.HasOne(d => d.CwCurecnoNavigation).WithMany(p => p.SpClientSoftwares)
                .HasForeignKey(d => d.CwCurecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cw_curecno_cu_recno");

            entity.HasOne(d => d.CwSmrecnoNavigation).WithMany(p => p.SpClientSoftwares)
                .HasForeignKey(d => d.CwSmrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cw_smrecno_sm_recno");
        });

        modelBuilder.Entity<SpClientSystem>(entity =>
        {
            entity.HasKey(e => e.CsRecno).HasName("pk_cs_recno");

            entity.ToTable("spClientSystems");

            entity.HasIndex(e => e.CsChgdate, "CS_CHGDATE");

            entity.HasIndex(e => e.CsSystype, "CS_SYSTYPE");

            entity.Property(e => e.CsRecno).HasColumnName("cs_recno");
            entity.Property(e => e.CsAmrecno).HasColumnName("cs_amrecno");
            entity.Property(e => e.CsChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cs_chgdate");
            entity.Property(e => e.CsCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cs_crdate");
            entity.Property(e => e.CsCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cs_crlogin");
            entity.Property(e => e.CsCrsfrn).HasColumnName("cs_crsfrn");
            entity.Property(e => e.CsCurecno).HasColumnName("cs_curecno");
            entity.Property(e => e.CsDesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cs_desc");
            entity.Property(e => e.CsSystem)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cs_system");
            entity.Property(e => e.CsSystype)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cs_systype");
            entity.Property(e => e.CsUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cs_update");
            entity.Property(e => e.CsUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cs_uplogin");
            entity.Property(e => e.CsUpsfrn).HasColumnName("cs_upsfrn");
        });

        modelBuilder.Entity<SpClientVisit>(entity =>
        {
            entity.HasKey(e => e.VsRecno).HasName("pk_vs_recno");

            entity.ToTable("spClientVisits");

            entity.HasIndex(e => e.VsChgdate, "VS_CHGDATE");

            entity.Property(e => e.VsRecno).HasColumnName("vs_recno");
            entity.Property(e => e.VsChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("vs_chgdate");
            entity.Property(e => e.VsCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("vs_crdate");
            entity.Property(e => e.VsCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("vs_crlogin");
            entity.Property(e => e.VsCrsfrn).HasColumnName("vs_crsfrn");
            entity.Property(e => e.VsCurecno).HasColumnName("vs_curecno");
            entity.Property(e => e.VsDate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("vs_date");
            entity.Property(e => e.VsNotes)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("vs_notes");
            entity.Property(e => e.VsSfrecno).HasColumnName("vs_sfrecno");
            entity.Property(e => e.VsUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("vs_update");
            entity.Property(e => e.VsUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("vs_uplogin");
            entity.Property(e => e.VsUpsfrn).HasColumnName("vs_upsfrn");
        });

        modelBuilder.Entity<SpContact>(entity =>
        {
            entity.HasKey(e => e.CtRecno).HasName("pk_ct_recno");

            entity.ToTable("spContacts");

            entity.HasIndex(e => e.CtChgdate, "CT_CHGDATE");

            entity.HasIndex(e => e.CtName, "CT_NAME");

            entity.Property(e => e.CtRecno).HasColumnName("ct_recno");
            entity.Property(e => e.CtAccflg).HasColumnName("ct_accflg");
            entity.Property(e => e.CtAdd1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_add1");
            entity.Property(e => e.CtAdd2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_add2");
            entity.Property(e => e.CtBirthdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("ct_birthdt");
            entity.Property(e => e.CtChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ct_chgdate");
            entity.Property(e => e.CtCnfrmdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("ct_cnfrmdt");
            entity.Property(e => e.CtComment)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("ct_comment");
            entity.Property(e => e.CtCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ct_crdate");
            entity.Property(e => e.CtCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ct_crlogin");
            entity.Property(e => e.CtCrm)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_crm");
            entity.Property(e => e.CtCrmlogid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ct_crmlogid");
            entity.Property(e => e.CtCrmpaswrd)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ct_crmpaswrd");
            entity.Property(e => e.CtCrmstatus).HasColumnName("ct_crmstatus");
            entity.Property(e => e.CtCrmstatusf).HasColumnName("ct_crmstatusf");
            entity.Property(e => e.CtCrsfrn).HasColumnName("ct_crsfrn");
            entity.Property(e => e.CtCtry)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_ctry");
            entity.Property(e => e.CtCurecno).HasColumnName("ct_curecno");
            entity.Property(e => e.CtDiscby)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ct_discby");
            entity.Property(e => e.CtDiscdate).HasColumnName("ct_discdate");
            entity.Property(e => e.CtEditcby)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ct_editcby");
            entity.Property(e => e.CtEditcdate).HasColumnName("ct_editcdate");
            entity.Property(e => e.CtEmail)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_email");
            entity.Property(e => e.CtEmail2)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_email2");
            entity.Property(e => e.CtFax)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_fax");
            entity.Property(e => e.CtGrantby)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ct_grantby");
            entity.Property(e => e.CtGrantcdate).HasColumnName("ct_grantcdate");
            entity.Property(e => e.CtItemid)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("ct_itemid");
            entity.Property(e => e.CtMainF).HasColumnName("ct_main_f");
            entity.Property(e => e.CtManflg).HasColumnName("ct_manflg");
            entity.Property(e => e.CtMangmt).HasColumnName("ct_mangmt");
            entity.Property(e => e.CtMobile)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_mobile");
            entity.Property(e => e.CtName)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_name");
            entity.Property(e => e.CtNewsltr).HasColumnName("ct_newsltr");
            entity.Property(e => e.CtObsolF).HasColumnName("ct_obsol_f");
            entity.Property(e => e.CtPaddflg).HasColumnName("ct_paddflg");
            entity.Property(e => e.CtPostcde)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_postcde");
            entity.Property(e => e.CtPostn)
                .HasMaxLength(35)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_postn");
            entity.Property(e => e.CtSalut)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_salut");
            entity.Property(e => e.CtState)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_state");
            entity.Property(e => e.CtTalmanlogid)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ct_talmanlogid");
            entity.Property(e => e.CtTalmanpaswrd)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ct_talmanpaswrd");
            entity.Property(e => e.CtTalmanstatus).HasColumnName("ct_talmanstatus");
            entity.Property(e => e.CtTalmanstatusf).HasColumnName("ct_talmanstatusf");
            entity.Property(e => e.CtTelno)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_telno");
            entity.Property(e => e.CtTown)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_town");
            entity.Property(e => e.CtUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ct_update");
            entity.Property(e => e.CtUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ct_uplogin");
            entity.Property(e => e.CtUpsfrn).HasColumnName("ct_upsfrn");
            entity.Property(e => e.CtWebdnn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ct_webdnn");
            entity.Property(e => e.CtXmasflg).HasColumnName("ct_xmasflg");
        });

        modelBuilder.Entity<SpContactFlag>(entity =>
        {
            entity.HasKey(e => e.CfRecno).HasName("pk_cf_recno");

            entity.ToTable("SpContactFlag");

            entity.Property(e => e.CfRecno)
                .ValueGeneratedNever()
                .HasColumnName("cf_recno");
            entity.Property(e => e.CfCrdate)
                .HasColumnType("datetime")
                .HasColumnName("cf_crdate");
            entity.Property(e => e.CfCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cf_crlogin");
            entity.Property(e => e.CfCtrecno).HasColumnName("cf_ctrecno");
            entity.Property(e => e.CfFlag)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cf_flag");
            entity.Property(e => e.CfUpdate)
                .HasColumnType("datetime")
                .HasColumnName("cf_update");
            entity.Property(e => e.CfUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("cf_uplogin");
        });

        modelBuilder.Entity<SpContract>(entity =>
        {
            entity.HasKey(e => e.CoRecno).HasName("pk_co_recno");

            entity.ToTable("spContracts");

            entity.Property(e => e.CoRecno).HasColumnName("co_recno");
            entity.Property(e => e.CoActflg).HasColumnName("co_actflg");
            entity.Property(e => e.CoCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("co_crdate");
            entity.Property(e => e.CoCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("co_crlogin");
            entity.Property(e => e.CoCrsfrn).HasColumnName("co_crsfrn");
            entity.Property(e => e.CoCurecno).HasColumnName("co_curecno");
            entity.Property(e => e.CoCurr)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("co_curr");
            entity.Property(e => e.CoDbfee)
                .HasDefaultValueSql("('0')")
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("co_dbfee");
            entity.Property(e => e.CoDbs)
                .HasDefaultValueSql("('0')")
                .HasColumnName("co_dbs");
            entity.Property(e => e.CoDbyr)
                .HasDefaultValueSql("('0')")
                .HasColumnType("decimal(4, 0)")
                .HasColumnName("co_dbyr");
            entity.Property(e => e.CoEndate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("co_endate");
            entity.Property(e => e.CoGstflag).HasColumnName("co_gstflag");
            entity.Property(e => e.CoInvamt)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("co_invamt");
            entity.Property(e => e.CoInvfreq)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("co_invfreq");
            entity.Property(e => e.CoInvmnth)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("co_invmnth");
            entity.Property(e => e.CoInvtext)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("co_invtext");
            entity.Property(e => e.CoLrvwdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("co_lrvwdate");
            entity.Property(e => e.CoName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("co_name");
            entity.Property(e => e.CoRvwmnth)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("co_rvwmnth");
            entity.Property(e => e.CoRvwrate)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("co_rvwrate");
            entity.Property(e => e.CoRvwsfrn).HasColumnName("co_rvwsfrn");
            entity.Property(e => e.CoSentd)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("co_sentd");
            entity.Property(e => e.CoSntsfrn).HasColumnName("co_sntsfrn");
            entity.Property(e => e.CoStdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("co_stdate");
            entity.Property(e => e.CoSupphrs).HasColumnName("co_supphrs");
            entity.Property(e => e.CoType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("co_type");
            entity.Property(e => e.CoUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("co_update");
            entity.Property(e => e.CoUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("co_uplogin");
            entity.Property(e => e.CoUpsfrn).HasColumnName("co_upsfrn");
            entity.Property(e => e.CoUserfee)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("co_userfee");
            entity.Property(e => e.CoUsers).HasColumnName("co_users");
            entity.Property(e => e.CoUseryr)
                .HasDefaultValueSql("('0')")
                .HasColumnType("decimal(4, 0)")
                .HasColumnName("co_useryr");
            entity.Property(e => e.CoValue)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("co_value");
            entity.Property(e => e.InvoiceNo)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("invoice_no");
            entity.Property(e => e.NewAdditionalDbFee)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("new_additional_db_fee");
            entity.Property(e => e.NewLicnDbCount).HasColumnName("new_licn_db_count");
            entity.Property(e => e.NextInvoiceIssueDate)
                .HasColumnType("datetime")
                .HasColumnName("next_invoice_issue_date");
            entity.Property(e => e.NextInvoiceNo)
                .HasMaxLength(31)
                .IsUnicode(false)
                .HasColumnName("next_invoice_no");
            entity.Property(e => e.PaidUpTo)
                .HasColumnType("datetime")
                .HasColumnName("paid_up_to");
        });

        modelBuilder.Entity<SpControl>(entity =>
        {
            entity.HasKey(e => e.CnRecno).HasName("pk_cn_recno");

            entity.ToTable("spControl");

            entity.Property(e => e.CnRecno).HasColumnName("cn_recno");
            entity.Property(e => e.CmUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cm_update");
            entity.Property(e => e.CnAdd1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cn_add1");
            entity.Property(e => e.CnAdd2)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cn_add2");
            entity.Property(e => e.CnAdd3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cn_add3");
            entity.Property(e => e.CnAdd4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cn_add4");
            entity.Property(e => e.CnAdd5)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cn_add5");
            entity.Property(e => e.CnAdmrate)
                .HasColumnType("decimal(7, 2)")
                .HasColumnName("cn_admrate");
            entity.Property(e => e.CnAmrecno)
                .HasColumnType("decimal(8, 0)")
                .HasColumnName("cn_amrecno");
            entity.Property(e => e.CnAnlrate)
                .HasColumnType("decimal(7, 2)")
                .HasColumnName("cn_anlrate");
            entity.Property(e => e.CnCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("cn_crdate");
            entity.Property(e => e.CnCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cn_crlogin");
            entity.Property(e => e.CnCrsfrn).HasColumnName("cn_crsfrn");
            entity.Property(e => e.CnCsrecno)
                .HasColumnType("decimal(8, 0)")
                .HasColumnName("cn_csrecno");
            entity.Property(e => e.CnCtrecno)
                .HasColumnType("decimal(8, 0)")
                .HasColumnName("cn_ctrecno");
            entity.Property(e => e.CnCurecno).HasColumnName("cn_curecno");
            entity.Property(e => e.CnCwrecno)
                .HasColumnType("decimal(8, 0)")
                .HasColumnName("cn_cwrecno");
            entity.Property(e => e.CnGstrate)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("cn_gstrate");
            entity.Property(e => e.CnLastinv)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("cn_lastinv");
            entity.Property(e => e.CnLastmod)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("cn_lastmod");
            entity.Property(e => e.CnLastsrq)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("cn_lastsrq");
            entity.Property(e => e.CnMorecno)
                .HasColumnType("decimal(8, 0)")
                .HasColumnName("cn_morecno");
            entity.Property(e => e.CnMrrecno).HasColumnName("cn_mrrecno");
            entity.Property(e => e.CnName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cn_name");
            entity.Property(e => e.CnPdmloc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("cn_pdmloc");
            entity.Property(e => e.CnPrgrate)
                .HasColumnType("decimal(7, 2)")
                .HasColumnName("cn_prgrate");
            entity.Property(e => e.CnRsrecno).HasColumnName("cn_rsrecno");
            entity.Property(e => e.CnSfrecno).HasColumnName("cn_sfrecno");
            entity.Property(e => e.CnSlarate).HasColumnName("cn_slarate");
            entity.Property(e => e.CnSmrecno)
                .HasColumnType("decimal(8, 0)")
                .HasColumnName("cn_smrecno");
            entity.Property(e => e.CnSrrecno)
                .HasColumnType("decimal(8, 0)")
                .HasColumnName("cn_srrecno");
            entity.Property(e => e.CnTmrate).HasColumnName("cn_tmrate");
            entity.Property(e => e.CnUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("cn_uplogin");
            entity.Property(e => e.CnUpsfrn).HasColumnName("cn_upsfrn");
            entity.Property(e => e.CnUtrecno).HasColumnName("cn_utrecno");

            entity.HasOne(d => d.CnMrrecnoNavigation).WithMany(p => p.SpControls)
                .HasForeignKey(d => d.CnMrrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cn_mrrecno_mr_recno");

            entity.HasOne(d => d.CnSfrecnoNavigation).WithMany(p => p.SpControls)
                .HasForeignKey(d => d.CnSfrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cn_sfrecno_sf_recno");
        });

        modelBuilder.Entity<SpInvoice>(entity =>
        {
            entity.HasKey(e => e.InRecno).HasName("pk_in_recno");

            entity.ToTable("spInvoices");

            entity.HasIndex(e => e.InChgdate, "IN_CHGDATE");

            entity.HasIndex(e => e.InNo, "IN_NO");

            entity.HasIndex(e => e.InSfrecno, "IN_SFRECNO");

            entity.Property(e => e.InRecno).HasColumnName("in_recno");
            entity.Property(e => e.InAmount)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("in_amount");
            entity.Property(e => e.InChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("in_chgdate");
            entity.Property(e => e.InCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("in_crdate");
            entity.Property(e => e.InCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("in_crlogin");
            entity.Property(e => e.InCrsfrn).HasColumnName("in_crsfrn");
            entity.Property(e => e.InDate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("in_date");
            entity.Property(e => e.InDetdesc)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("in_detdesc");
            entity.Property(e => e.InGendesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("in_gendesc");
            entity.Property(e => e.InInvfile)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("in_invfile");
            entity.Property(e => e.InNo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("in_no");
            entity.Property(e => e.InSfrecno).HasColumnName("in_sfrecno");
            entity.Property(e => e.InSrrecno).HasColumnName("in_srrecno");
            entity.Property(e => e.InStatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("in_status");
            entity.Property(e => e.InUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("in_update");
            entity.Property(e => e.InUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("in_uplogin");
            entity.Property(e => e.InUpsfrn).HasColumnName("in_upsfrn");
        });

        modelBuilder.Entity<SpMajorRelease>(entity =>
        {
            entity.HasKey(e => e.MrRecno).HasName("pk_mr_recno");

            entity.ToTable("spMajorReleases");

            entity.HasIndex(e => e.MrChgdate, "MR_CHGDATE");

            entity.HasIndex(e => e.MrRelno, "uix_MR_RELNO").IsUnique();

            entity.Property(e => e.MrRecno).HasColumnName("mr_recno");
            entity.Property(e => e.FinalizeTinFile).HasColumnName("finalize_tin_file");
            entity.Property(e => e.MrActdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mr_actdate");
            entity.Property(e => e.MrChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("mr_chgdate");
            entity.Property(e => e.MrCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("mr_crdate");
            entity.Property(e => e.MrCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("mr_crlogin");
            entity.Property(e => e.MrCrsfrn).HasColumnName("mr_crsfrn");
            entity.Property(e => e.MrFile)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("mr_file");
            entity.Property(e => e.MrGendesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mr_gendesc");
            entity.Property(e => e.MrNotes)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("mr_notes");
            entity.Property(e => e.MrReldate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mr_reldate");
            entity.Property(e => e.MrRelno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mr_relno");
            entity.Property(e => e.MrRelnote)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("mr_relnote");
            entity.Property(e => e.MrType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mr_type");
            entity.Property(e => e.MrUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("mr_update");
            entity.Property(e => e.MrUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("mr_uplogin");
            entity.Property(e => e.MrUpsfrn).HasColumnName("mr_upsfrn");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<SpModBudgetHour>(entity =>
        {
            entity.HasKey(e => e.MbRecno).HasName("pk_mb_recno");

            entity.ToTable("spModBudgetHours");

            entity.Property(e => e.MbRecno).HasColumnName("mb_recno");
            entity.Property(e => e.MbCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("mb_crdate");
            entity.Property(e => e.MbCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("mb_crlogin");
            entity.Property(e => e.MbCrsfrn).HasColumnName("mb_crsfrn");
            entity.Property(e => e.MbHours)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("mb_hours");
            entity.Property(e => e.MbMorecno).HasColumnName("mb_morecno");
            entity.Property(e => e.MbType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mb_type");
            entity.Property(e => e.MbUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("mb_update");
            entity.Property(e => e.MbUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("mb_uplogin");
            entity.Property(e => e.MbUpsfrn).HasColumnName("mb_upsfrn");
        });

        modelBuilder.Entity<SpModSrLink>(entity =>
        {
            entity.HasKey(e => e.MsRecno).HasName("pk_ms_recno");

            entity.ToTable("spModSrLink");

            entity.HasIndex(e => e.MsChgdate, "MS_CHGDATE");

            entity.HasIndex(e => e.MsMono, "MS_MONO");

            entity.HasIndex(e => e.MsSrno, "MS_SRNO");

            entity.Property(e => e.MsRecno).HasColumnName("ms_recno");
            entity.Property(e => e.MsChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ms_chgdate");
            entity.Property(e => e.MsCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ms_crdate");
            entity.Property(e => e.MsCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ms_crlogin");
            entity.Property(e => e.MsCrsfrn).HasColumnName("ms_crsfrn");
            entity.Property(e => e.MsMono)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ms_mono");
            entity.Property(e => e.MsSrno)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ms_srno");
            entity.Property(e => e.MsUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ms_update");
            entity.Property(e => e.MsUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ms_uplogin");
            entity.Property(e => e.MsUpsfrn).HasColumnName("ms_upsfrn");
        });

        modelBuilder.Entity<SpModStatusHistory>(entity =>
        {
            entity.HasKey(e => e.ShRecno).HasName("pk_sh_recno");

            entity.ToTable("spModStatusHistory");

            entity.HasIndex(e => e.ShChgdate, "SH_CHGDATE");

            entity.Property(e => e.ShRecno).HasColumnName("sh_recno");
            entity.Property(e => e.ShAsgsfrn).HasColumnName("sh_asgsfrn");
            entity.Property(e => e.ShCat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sh_cat");
            entity.Property(e => e.ShChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sh_chgdate");
            entity.Property(e => e.ShCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sh_crdate");
            entity.Property(e => e.ShCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sh_crlogin");
            entity.Property(e => e.ShCrsfrn).HasColumnName("sh_crsfrn");
            entity.Property(e => e.ShDate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sh_date");
            entity.Property(e => e.ShMorecno).HasColumnName("sh_morecno");
            entity.Property(e => e.ShNewstat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sh_newstat");
            entity.Property(e => e.ShNotes)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("sh_notes");
            entity.Property(e => e.ShOldstat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sh_oldstat");
            entity.Property(e => e.ShUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sh_update");
            entity.Property(e => e.ShUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sh_uplogin");
            entity.Property(e => e.ShUpsfrn).HasColumnName("sh_upsfrn");
        });

        modelBuilder.Entity<SpModification>(entity =>
        {
            entity.HasKey(e => e.MoRecno).HasName("pk_mo_recno");

            entity.ToTable("spModifications");

            entity.HasIndex(e => e.MoAsgsfrn, "MO_ASGSFRN");

            entity.HasIndex(e => e.MoChgdate, "MO_CHGDATE");

            entity.HasIndex(e => e.MoDatecom, "MO_DATECOM");

            entity.HasIndex(e => e.MoLogsfrn, "MO_LOGSFRN");

            entity.HasIndex(e => e.MoMrrecno, "MO_MRRECNO");

            entity.HasIndex(e => e.MoNo, "MO_NO");

            entity.HasIndex(e => e.MoPriorty, "MO_PRIORTY");

            entity.Property(e => e.MoRecno).HasColumnName("mo_recno");
            entity.Property(e => e.AssignForQaBy).HasColumnName("assign_for_qa_by");
            entity.Property(e => e.AssignForQaDate)
                .HasColumnType("datetime")
                .HasColumnName("assign_for_qa_date");
            entity.Property(e => e.InQaBy).HasColumnName("in_qa_by");
            entity.Property(e => e.InQaDate)
                .HasColumnType("datetime")
                .HasColumnName("in_qa_date");
            entity.Property(e => e.IsQaRequired)
                .HasDefaultValue(false)
                .HasColumnName("is_qa_required");
            entity.Property(e => e.MoAppdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_appdt");
            entity.Property(e => e.MoAppsfrn).HasColumnName("mo_appsfrn");
            entity.Property(e => e.MoAsgsfrn).HasColumnName("mo_asgsfrn");
            entity.Property(e => e.MoAssdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_assdt");
            entity.Property(e => e.MoAvadate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_avadate");
            entity.Property(e => e.MoBanalhr)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("mo_banalhr");
            entity.Property(e => e.MoBdochr)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("mo_bdochr");
            entity.Property(e => e.MoBprgmhr)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("mo_bprgmhr");
            entity.Property(e => e.MoBsuphr)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("mo_bsuphr");
            entity.Property(e => e.MoBugfix)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mo_bugfix");
            entity.Property(e => e.MoCategry)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mo_categry");
            entity.Property(e => e.MoChgbussrules)
                .HasColumnType("text")
                .HasColumnName("mo_chgbussrules");
            entity.Property(e => e.MoChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("mo_chgdate");
            entity.Property(e => e.MoComsfrn).HasColumnName("mo_comsfrn");
            entity.Property(e => e.MoCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("mo_crdate");
            entity.Property(e => e.MoCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("mo_crlogin");
            entity.Property(e => e.MoCrsfrn).HasColumnName("mo_crsfrn");
            entity.Property(e => e.MoCutokdt)
                .HasColumnType("datetime")
                .HasColumnName("mo_cutokdt");
            entity.Property(e => e.MoCutoksf).HasColumnName("mo_cutoksf");
            entity.Property(e => e.MoCutst).HasColumnName("mo_cutst");
            entity.Property(e => e.MoCutstdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_cutstdt");
            entity.Property(e => e.MoCutstsf).HasColumnName("mo_cutstsf");
            entity.Property(e => e.MoDatabasechg)
                .HasColumnType("text")
                .HasColumnName("mo_databasechg");
            entity.Property(e => e.MoDatecom)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_datecom");
            entity.Property(e => e.MoDatein)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_datein");
            entity.Property(e => e.MoDatereq)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_datereq");
            entity.Property(e => e.MoDegdiff)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mo_degdiff");
            entity.Property(e => e.MoDetdesc)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("mo_detdesc");
            entity.Property(e => e.MoExpbehv)
                .HasColumnType("text")
                .HasColumnName("mo_expbehv");
            entity.Property(e => e.MoGendesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mo_gendesc");
            entity.Property(e => e.MoGlobalchg)
                .HasColumnType("text")
                .HasColumnName("mo_globalchg");
            entity.Property(e => e.MoHlpdoco)
                .HasColumnType("text")
                .HasColumnName("mo_hlpdoco");
            entity.Property(e => e.MoHlpstat)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("mo_hlpstat");
            entity.Property(e => e.MoLogsfrn).HasColumnName("mo_logsfrn");
            entity.Property(e => e.MoMrrecno).HasColumnName("mo_mrrecno");
            entity.Property(e => e.MoNetstat).HasColumnName("mo_netstat");
            entity.Property(e => e.MoNewreq)
                .HasColumnType("text")
                .HasColumnName("mo_newreq");
            entity.Property(e => e.MoNo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mo_no");
            entity.Property(e => e.MoOanalhr)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("mo_oanalhr");
            entity.Property(e => e.MoOdochr)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("mo_odochr");
            entity.Property(e => e.MoOprgmhr)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("mo_oprgmhr");
            entity.Property(e => e.MoOsuphr)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("mo_osuphr");
            entity.Property(e => e.MoOtherinfo)
                .HasColumnType("text")
                .HasColumnName("mo_otherinfo");
            entity.Property(e => e.MoPrgname)
                .HasColumnType("text")
                .HasColumnName("mo_prgname");
            entity.Property(e => e.MoPrgnote)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("mo_prgnote");
            entity.Property(e => e.MoPriorty)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mo_priorty");
            entity.Property(e => e.MoQadt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_qadt");
            entity.Property(e => e.MoQasfrn).HasColumnName("mo_qasfrn");
            entity.Property(e => e.MoRelinfo)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("mo_relinfo");
            entity.Property(e => e.MoRepchg)
                .HasColumnType("text")
                .HasColumnName("mo_repchg");
            entity.Property(e => e.MoRepissue)
                .HasColumnType("text")
                .HasColumnName("mo_repissue");
            entity.Property(e => e.MoSchdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_schdt");
            entity.Property(e => e.MoSchsfrn).HasColumnName("mo_schsfrn");
            entity.Property(e => e.MoScopewrk)
                .HasColumnType("text")
                .HasColumnName("mo_scopewrk");
            entity.Property(e => e.MoSeq).HasColumnName("mo_seq");
            entity.Property(e => e.MoSmrecno).HasColumnName("mo_smrecno");
            entity.Property(e => e.MoStatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mo_status");
            entity.Property(e => e.MoTestreq)
                .HasColumnType("text")
                .HasColumnName("mo_testreq");
            entity.Property(e => e.MoTmrrec).HasColumnName("mo_tmrrec");
            entity.Property(e => e.MoTstdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_tstdt");
            entity.Property(e => e.MoTstnot)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("mo_tstnot");
            entity.Property(e => e.MoTstokdt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("mo_tstokdt");
            entity.Property(e => e.MoTstsfrn).HasColumnName("mo_tstsfrn");
            entity.Property(e => e.MoUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("mo_update");
            entity.Property(e => e.MoUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("mo_uplogin");
            entity.Property(e => e.MoUpsfrn).HasColumnName("mo_upsfrn");
            entity.Property(e => e.MoUsertblset)
                .HasColumnType("text")
                .HasColumnName("mo_usertblset");
            entity.Property(e => e.MoVdfstat).HasColumnName("MO_VDFSTAT");
            entity.Property(e => e.MoVerscom)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mo_verscom");
            entity.Property(e => e.MoVerstst)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("mo_verstst");
            entity.Property(e => e.ValidationReadyBy).HasColumnName("validation_ready_by");
            entity.Property(e => e.ValidationReadyDate)
                .HasColumnType("datetime")
                .HasColumnName("validation_ready_date");
        });

        modelBuilder.Entity<SpProject>(entity =>
        {
            entity.HasKey(e => e.PjRecno).HasName("pk_pj_recno");

            entity.ToTable("spProjects");

            entity.HasIndex(e => e.PjChgdate, "PJ_CHGDATE");

            entity.HasIndex(e => e.PjNo, "uix_PJ_NO").IsUnique();

            entity.Property(e => e.PjRecno).HasColumnName("pj_recno");
            entity.Property(e => e.PjChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("pj_chgdate");
            entity.Property(e => e.PjCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("pj_crdate");
            entity.Property(e => e.PjCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("pj_crlogin");
            entity.Property(e => e.PjCrsfrn).HasColumnName("pj_crsfrn");
            entity.Property(e => e.PjDefault).HasColumnName("pj_default");
            entity.Property(e => e.PjDesc)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("pj_desc");
            entity.Property(e => e.PjFrdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("pj_frdate");
            entity.Property(e => e.PjName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("pj_name");
            entity.Property(e => e.PjNo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("pj_no");
            entity.Property(e => e.PjRdF).HasColumnName("pj_rd_f");
            entity.Property(e => e.PjStatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("pj_status");
            entity.Property(e => e.PjTodate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("pj_todate");
            entity.Property(e => e.PjUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("pj_update");
            entity.Property(e => e.PjUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("pj_uplogin");
            entity.Property(e => e.PjUpsfrn).HasColumnName("pj_upsfrn");
        });

        modelBuilder.Entity<SpPublicHoliday>(entity =>
        {
            entity.HasKey(e => e.PhRecno).HasName("pk_ph_recno");

            entity.ToTable("spPublicHoliday");

            entity.Property(e => e.PhRecno).HasColumnName("ph_recno");
            entity.Property(e => e.PhCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ph_crdate");
            entity.Property(e => e.PhCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ph_crlogin");
            entity.Property(e => e.PhCrsfrn).HasColumnName("ph_crsfrn");
            entity.Property(e => e.PhDate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("ph_date");
            entity.Property(e => e.PhDesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ph_desc");
            entity.Property(e => e.PhUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ph_update");
            entity.Property(e => e.PhUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ph_uplogin");
            entity.Property(e => e.PhUpsfrn).HasColumnName("ph_upsfrn");
        });

        modelBuilder.Entity<SpReleaseSoftware>(entity =>
        {
            entity.HasKey(e => e.RsRecno).HasName("pk_rs_recno");

            entity.ToTable("spReleaseSoftware");

            entity.HasIndex(e => e.RsChgdate, "RS_CHGDATE");

            entity.Property(e => e.RsRecno).HasColumnName("rs_recno");
            entity.Property(e => e.RsChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("rs_chgdate");
            entity.Property(e => e.RsCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("rs_crdate");
            entity.Property(e => e.RsCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("rs_crlogin");
            entity.Property(e => e.RsCrsfrn).HasColumnName("rs_crsfrn");
            entity.Property(e => e.RsFile)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("rs_file");
            entity.Property(e => e.RsMrrecno).HasColumnName("rs_mrrecno");
            entity.Property(e => e.RsNotes)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("rs_notes");
            entity.Property(e => e.RsSmrecno).HasColumnName("rs_smrecno");
            entity.Property(e => e.RsUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("rs_update");
            entity.Property(e => e.RsUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("rs_uplogin");
            entity.Property(e => e.RsUpsfrn).HasColumnName("rs_upsfrn");
            entity.Property(e => e.RsVersno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("rs_versno");
        });

        modelBuilder.Entity<SpReportsEmailList>(entity =>
        {
            entity.HasKey(e => e.ReRecno).HasName("pk_re_recno");

            entity.ToTable("spReportsEmailList");

            entity.Property(e => e.ReRecno).HasColumnName("re_recno");
            entity.Property(e => e.ReCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("re_crdate");
            entity.Property(e => e.ReCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(suser_sname())")
                .HasColumnName("re_crlogin");
            entity.Property(e => e.ReCtrecno).HasColumnName("re_ctrecno");
            entity.Property(e => e.ReReport)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("re_report");
            entity.Property(e => e.ReUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("re_update");
            entity.Property(e => e.ReUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(suser_sname())")
                .HasColumnName("re_uplogin");

            entity.HasOne(d => d.ReCtrecnoNavigation).WithMany(p => p.SpReportsEmailLists)
                .HasForeignKey(d => d.ReCtrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_re_ctrecno_ct_recno");
        });

        modelBuilder.Entity<SpSoftwareMaster>(entity =>
        {
            entity.HasKey(e => e.SmRecno).HasName("pk_sm_recno");

            entity.ToTable("spSoftwareMaster");

            entity.HasIndex(e => e.SmChgdate, "SM_CHGDATE");

            entity.HasIndex(e => new { e.SmInname, e.SmInext }, "SM_NAMEXT");

            entity.Property(e => e.SmRecno).HasColumnName("sm_recno");
            entity.Property(e => e.SmAmrecno).HasColumnName("sm_amrecno");
            entity.Property(e => e.SmChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sm_chgdate");
            entity.Property(e => e.SmCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sm_crdate");
            entity.Property(e => e.SmCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sm_crlogin");
            entity.Property(e => e.SmCrsfrn).HasColumnName("sm_crsfrn");
            entity.Property(e => e.SmCusmext)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_cusmext");
            entity.Property(e => e.SmCusmloc)
                .HasMaxLength(254)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("sm_cusmloc");
            entity.Property(e => e.SmCusmnam)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_cusmnam");
            entity.Property(e => e.SmCusrext)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_cusrext");
            entity.Property(e => e.SmCusrloc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_cusrloc");
            entity.Property(e => e.SmCusrnam)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_cusrnam");
            entity.Property(e => e.SmDateadd)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sm_dateadd");
            entity.Property(e => e.SmDatefil)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sm_datefil");
            entity.Property(e => e.SmDatelck)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sm_datelck");
            entity.Property(e => e.SmDateul)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sm_dateul");
            entity.Property(e => e.SmDatevup)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sm_datevup");
            entity.Property(e => e.SmDefunct).HasColumnName("sm_defunct");
            entity.Property(e => e.SmDetdesc)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("sm_detdesc");
            entity.Property(e => e.SmFilechk)
                .HasColumnType("decimal(10, 0)")
                .HasColumnName("sm_filechk");
            entity.Property(e => e.SmFiledt)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sm_filedt");
            entity.Property(e => e.SmFilesz)
                .HasColumnType("decimal(10, 0)")
                .HasColumnName("sm_filesz");
            entity.Property(e => e.SmGendesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_gendesc");
            entity.Property(e => e.SmHoldF).HasColumnName("sm_hold_f");
            entity.Property(e => e.SmInext)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_inext");
            entity.Property(e => e.SmInloc)
                .HasMaxLength(254)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("sm_inloc");
            entity.Property(e => e.SmInname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_inname");
            entity.Property(e => e.SmLangtyp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_langtyp");
            entity.Property(e => e.SmLcksfrn).HasColumnName("sm_lcksfrn");
            entity.Property(e => e.SmLinkex1)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkex1");
            entity.Property(e => e.SmLinkex2)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkex2");
            entity.Property(e => e.SmLinkex3)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkex3");
            entity.Property(e => e.SmLinkex4)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkex4");
            entity.Property(e => e.SmLinkex5)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkex5");
            entity.Property(e => e.SmLinkna1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkna1");
            entity.Property(e => e.SmLinkna2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkna2");
            entity.Property(e => e.SmLinkna3)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkna3");
            entity.Property(e => e.SmLinkna4)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkna4");
            entity.Property(e => e.SmLinkna5)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_linkna5");
            entity.Property(e => e.SmModsfrn).HasColumnName("sm_modsfrn");
            entity.Property(e => e.SmMrrecno).HasColumnName("sm_mrrecno");
            entity.Property(e => e.SmOutmext)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_outmext");
            entity.Property(e => e.SmOutmloc)
                .HasMaxLength(254)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("sm_outmloc");
            entity.Property(e => e.SmOutmnam)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_outmnam");
            entity.Property(e => e.SmOutrext)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_outrext");
            entity.Property(e => e.SmOutrloc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_outrloc");
            entity.Property(e => e.SmOutrnam)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_outrnam");
            entity.Property(e => e.SmOwnsfrn).HasColumnName("sm_ownsfrn");
            entity.Property(e => e.SmRelcmd)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("sm_relcmd");
            entity.Property(e => e.SmRelease)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_release");
            entity.Property(e => e.SmSendF).HasColumnName("sm_send_f");
            entity.Property(e => e.SmType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_type");
            entity.Property(e => e.SmUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sm_update");
            entity.Property(e => e.SmUpddate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sm_upddate");
            entity.Property(e => e.SmUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sm_uplogin");
            entity.Property(e => e.SmUpsfrn).HasColumnName("sm_upsfrn");
            entity.Property(e => e.SmVdfstat).HasColumnName("SM_VDFSTAT");
            entity.Property(e => e.SmVersno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sm_versno");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<SpSrbudgetHour>(entity =>
        {
            entity.HasKey(e => e.SbRecno).HasName("pk_sb_recno");

            entity.ToTable("spSRBudgetHours");

            entity.Property(e => e.SbRecno).HasColumnName("sb_recno");
            entity.Property(e => e.SbCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sb_crdate");
            entity.Property(e => e.SbCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sb_crlogin");
            entity.Property(e => e.SbCrsfrn).HasColumnName("sb_crsfrn");
            entity.Property(e => e.SbHours)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("sb_hours");
            entity.Property(e => e.SbSrrecno).HasColumnName("sb_srrecno");
            entity.Property(e => e.SbType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sb_type");
            entity.Property(e => e.SbUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sb_update");
            entity.Property(e => e.SbUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sb_uplogin");
            entity.Property(e => e.SbUpsfrn).HasColumnName("sb_upsfrn");

            entity.HasOne(d => d.SbSrrecnoNavigation).WithMany(p => p.SpSrbudgetHours)
                .HasForeignKey(d => d.SbSrrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sb_srrecno_sr_recno");
        });

        modelBuilder.Entity<SpSrstatusHistory>(entity =>
        {
            entity.HasKey(e => e.SsRecno).HasName("pk_ss_recno");

            entity.ToTable("spSRStatusHistory");

            entity.HasIndex(e => e.SsUpdate, "SS_upDATE");

            entity.Property(e => e.SsRecno).HasColumnName("ss_recno");
            entity.Property(e => e.SsCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ss_crdate");
            entity.Property(e => e.SsCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ss_crlogin");
            entity.Property(e => e.SsNewstat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ss_newstat");
            entity.Property(e => e.SsOldstat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ss_oldstat");
            entity.Property(e => e.SsSrrecno).HasColumnName("ss_srrecno");
            entity.Property(e => e.SsUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ss_update");
            entity.Property(e => e.SsUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ss_uplogin");

            entity.HasOne(d => d.SsSrrecnoNavigation).WithMany(p => p.SpSrstatusHistories)
                .HasForeignKey(d => d.SsSrrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ss_srrecno_sr_recno");
        });

        modelBuilder.Entity<SpStaff>(entity =>
        {
            entity.HasKey(e => e.SfRecno).HasName("pk_sf_recno");

            entity.ToTable("spStaff");

            entity.HasIndex(e => e.SfChgdate, "SF_CHGDATE");

            entity.HasIndex(e => e.SfSfrecno, "SF_SFRECNO");

            entity.HasIndex(e => e.SfNo, "uix_SF_NO").IsUnique();

            entity.Property(e => e.SfRecno).HasColumnName("sf_recno");
            entity.Property(e => e.AuthToken)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("auth_token");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.SfBrthday)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sf_brthday");
            entity.Property(e => e.SfChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sf_chgdate");
            entity.Property(e => e.SfCost)
                .HasColumnType("decimal(7, 2)")
                .HasColumnName("sf_cost");
            entity.Property(e => e.SfCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sf_crdate");
            entity.Property(e => e.SfCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sf_crlogin");
            entity.Property(e => e.SfCrsfrn).HasColumnName("sf_crsfrn");
            entity.Property(e => e.SfDefdir)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_defdir");
            entity.Property(e => e.SfDept)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_dept");
            entity.Property(e => e.SfEmail)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_email");
            entity.Property(e => e.SfEndate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sf_endate");
            entity.Property(e => e.SfIp)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_ip");
            entity.Property(e => e.SfLogts).HasColumnName("sf_logts");
            entity.Property(e => e.SfMobile)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_mobile");
            entity.Property(e => e.SfName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_name");
            entity.Property(e => e.SfNo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_no");
            entity.Property(e => e.SfPhone)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_phone");
            entity.Property(e => e.SfRcvalrt).HasColumnName("sf_rcvalrt");
            entity.Property(e => e.SfRdcost)
                .HasColumnType("decimal(7, 2)")
                .HasColumnName("sf_rdcost");
            entity.Property(e => e.SfSfrecno).HasColumnName("sf_sfrecno");
            entity.Property(e => e.SfSndalrt).HasColumnName("sf_sndalrt");
            entity.Property(e => e.SfStdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sf_stdate");
            entity.Property(e => e.SfSwdir)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_swdir");
            entity.Property(e => e.SfTccrole)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_tccrole");
            entity.Property(e => e.SfTelext)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sf_telext");
            entity.Property(e => e.SfUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sf_update");
            entity.Property(e => e.SfUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sf_uplogin");
            entity.Property(e => e.SfUpsfrn).HasColumnName("sf_upsfrn");
            entity.Property(e => e.Status)
                .HasDefaultValue(1)
                .HasColumnName("status");
        });

        modelBuilder.Entity<SpStaffrole>(entity =>
        {
            entity.HasKey(e => e.FrRecno).HasName("PK__spStaffr__57359D78048F3001");

            entity.ToTable("spStaffroles");

            entity.Property(e => e.FrRecno).HasColumnName("fr_recno");
            entity.Property(e => e.FrCrdate)
                .HasColumnType("datetime")
                .HasColumnName("fr_crdate");
            entity.Property(e => e.FrCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("fr_crlogin");
            entity.Property(e => e.FrRole)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("fr_role");
            entity.Property(e => e.FrSfrecno).HasColumnName("fr_sfrecno");
            entity.Property(e => e.FrUpdate)
                .HasColumnType("datetime")
                .HasColumnName("fr_update");
            entity.Property(e => e.FrUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("fr_uplogin");
        });

        modelBuilder.Entity<SpSupportRequest>(entity =>
        {
            entity.HasKey(e => e.SrRecno).HasName("pk_sr_recno");

            entity.ToTable("spSupportRequests");

            entity.HasIndex(e => e.SrAsgsfrn, "SR_ASGSFRN");

            entity.HasIndex(e => e.SrChgdate, "SR_CHGDATE");

            entity.HasIndex(e => e.SrIndate, "SR_INDATE");

            entity.HasIndex(e => e.SrLogsfrn, "SR_LOGSFRN");

            entity.HasIndex(e => e.SrNo, "SR_NO");

            entity.HasIndex(e => e.SrOutdate, "SR_OUTDATE");

            entity.HasIndex(e => e.SrPjrecno, "SR_PJRECNO");

            entity.Property(e => e.SrRecno).HasColumnName("sr_recno");
            entity.Property(e => e.ModAwaitingStatusFlag).HasColumnName("mod_Awaiting_status_flag");
            entity.Property(e => e.SrAsgsfrn).HasColumnName("sr_asgsfrn");
            entity.Property(e => e.SrAsgupd).HasColumnName("sr_asgupd");
            entity.Property(e => e.SrBudhour)
                .HasColumnType("decimal(6, 0)")
                .HasColumnName("sr_budhour");
            entity.Property(e => e.SrBugfix)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_bugfix");
            entity.Property(e => e.SrCatg)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_catg");
            entity.Property(e => e.SrChance)
                .HasColumnType("decimal(5, 0)")
                .HasColumnName("sr_chance");
            entity.Property(e => e.SrChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sr_chgdate");
            entity.Property(e => e.SrContact)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_contact");
            entity.Property(e => e.SrCostamt)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("sr_costamt");
            entity.Property(e => e.SrCosttyp)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_costtyp");
            entity.Property(e => e.SrCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sr_crdate");
            entity.Property(e => e.SrCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sr_crlogin");
            entity.Property(e => e.SrCrsfrn).HasColumnName("sr_crsfrn");
            entity.Property(e => e.SrCurecno).HasColumnName("sr_curecno");
            entity.Property(e => e.SrDateupd)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sr_dateupd");
            entity.Property(e => e.SrDepamt)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("sr_depamt");
            entity.Property(e => e.SrDepdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sr_depdate");
            entity.Property(e => e.SrDepinv)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_depinv");
            entity.Property(e => e.SrDescription)
                .HasColumnType("text")
                .HasColumnName("sr_description");
            entity.Property(e => e.SrDetdesc)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("sr_detdesc");
            entity.Property(e => e.SrEdelvd)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sr_edelvd");
            entity.Property(e => e.SrExcrate).HasColumnName("sr_excrate");
            entity.Property(e => e.SrGendesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_gendesc");
            entity.Property(e => e.SrIndate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sr_indate");
            entity.Property(e => e.SrInstat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_instat");
            entity.Property(e => e.SrIntcomm)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("sr_intcomm");
            entity.Property(e => e.SrInvdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sr_invdate");
            entity.Property(e => e.SrInvno)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_invno");
            entity.Property(e => e.SrLogsfrn).HasColumnName("sr_logsfrn");
            entity.Property(e => e.SrLogupd).HasColumnName("sr_logupd");
            entity.Property(e => e.SrMangflg).HasColumnName("sr_mangflg");
            entity.Property(e => e.SrNactd)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sr_nactd");
            entity.Property(e => e.SrNo)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_no");
            entity.Property(e => e.SrOutdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sr_outdate");
            entity.Property(e => e.SrPayterm)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_payterm");
            entity.Property(e => e.SrPjrecno).HasColumnName("sr_pjrecno");
            entity.Property(e => e.SrPrty)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_prty");
            entity.Property(e => e.SrQuostat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_quostat");
            entity.Property(e => e.SrQuotno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_quotno");
            entity.Property(e => e.SrReqdate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("sr_reqdate");
            entity.Property(e => e.SrSeq).HasColumnName("sr_seq");
            entity.Property(e => e.SrSgrecno).HasColumnName("sr_sgrecno");
            entity.Property(e => e.SrSource)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("sr_source");
            entity.Property(e => e.SrStat)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_stat");
            entity.Property(e => e.SrTimeupd)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sr_timeupd");
            entity.Property(e => e.SrTmF).HasColumnName("sr_tm_f");
            entity.Property(e => e.SrType).HasColumnName("sr_type");
            entity.Property(e => e.SrUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sr_update");
            entity.Property(e => e.SrUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sr_uplogin");
            entity.Property(e => e.SrUpsfrn).HasColumnName("sr_upsfrn");
        });

        modelBuilder.Entity<SpSystemTable>(entity =>
        {
            entity.HasKey(e => e.SyRecno).HasName("pk_sy_recno");

            entity.ToTable("spSystemTable");

            entity.HasIndex(e => e.SyChgdate, "SY_CHGDATE");

            entity.HasIndex(e => e.SyCode, "SY_CODE");

            entity.HasIndex(e => new { e.SyName, e.SySeq, e.SyCode }, "SY_GRID");

            entity.HasIndex(e => new { e.SyName, e.SySeq, e.SyCode }, "SY_NAMCODE");

            entity.HasIndex(e => e.SyName, "SY_NAME");

            entity.HasIndex(e => new { e.SyName, e.SyCode, e.SyDesc, e.SyText1 }, "SY_PRIMARY");

            entity.HasIndex(e => new { e.SyName, e.SyCode }, "SY_UNAMCOD");

            entity.HasIndex(e => new { e.SyName, e.SyCode, e.SyText1 }, "SY_UNIQUE");

            entity.Property(e => e.SyRecno).HasColumnName("sy_recno");
            entity.Property(e => e.SyChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sy_chgdate");
            entity.Property(e => e.SyChguser)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sy_chguser");
            entity.Property(e => e.SyCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sy_code");
            entity.Property(e => e.SyCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sy_crdate");
            entity.Property(e => e.SyCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sy_crlogin");
            entity.Property(e => e.SyCrsfrn).HasColumnName("sy_crsfrn");
            entity.Property(e => e.SyDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sy_desc");
            entity.Property(e => e.SyName)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sy_name");
            entity.Property(e => e.SySeq)
                .HasColumnType("decimal(5, 0)")
                .HasColumnName("sy_seq");
            entity.Property(e => e.SyText1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sy_text1");
            entity.Property(e => e.SyText2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sy_text2");
            entity.Property(e => e.SyText3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sy_text3");
            entity.Property(e => e.SyText4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("sy_text4");
            entity.Property(e => e.SyUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sy_update");
            entity.Property(e => e.SyUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("sy_uplogin");
            entity.Property(e => e.SyUpsfrn).HasColumnName("sy_upsfrn");
            entity.Property(e => e.SyValue1)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("sy_value1");
            entity.Property(e => e.SyValue2)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("sy_value2");
            entity.Property(e => e.SyValue3)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("sy_value3");
            entity.Property(e => e.SyValue4)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("sy_value4");
        });

        modelBuilder.Entity<SpTimesheet>(entity =>
        {
            entity.HasKey(e => e.TsRecno).HasName("pk_ts_recno");

            entity.ToTable("spTimesheet");

            entity.HasIndex(e => e.TsChgdate, "TS_CHGDATE");

            entity.HasIndex(e => e.TsInrecno, "TS_INRECNO");

            entity.HasIndex(e => e.TsMorecno, "TS_MORECNO");

            entity.HasIndex(e => e.TsSttime, "TS_STTIME");

            entity.Property(e => e.TsRecno).HasColumnName("ts_recno");
            entity.Property(e => e.CcEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("cc_email");
            entity.Property(e => e.ChangeStatusSrTo)
                .HasMaxLength(10)
                .HasColumnName("change_status_sr_to");
            entity.Property(e => e.CommDirection)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("comm_direction");
            entity.Property(e => e.ToEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("to_email");
            entity.Property(e => e.TsCategry)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ts_categry");
            entity.Property(e => e.TsChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ts_chgdate");
            entity.Property(e => e.TsChgeF).HasColumnName("ts_chge_f");
            entity.Property(e => e.TsComplet).HasColumnName("ts_complet");
            entity.Property(e => e.TsCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ts_crdate");
            entity.Property(e => e.TsCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ts_crlogin");
            entity.Property(e => e.TsCrsfrn).HasColumnName("ts_crsfrn");
            entity.Property(e => e.TsCuCtrecno).HasColumnName("ts_cu_ctrecno");
            entity.Property(e => e.TsGendesc)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ts_gendesc");
            entity.Property(e => e.TsInrecno).HasColumnName("ts_inrecno");
            entity.Property(e => e.TsInternalOnly).HasColumnName("ts_internal_only");
            entity.Property(e => e.TsItemid)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("ts_itemid");
            entity.Property(e => e.TsMinutes)
                .HasColumnType("decimal(5, 0)")
                .HasColumnName("ts_minutes");
            entity.Property(e => e.TsMorecno).HasColumnName("ts_morecno");
            entity.Property(e => e.TsNotes)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("ts_notes");
            entity.Property(e => e.TsSfrecno).HasColumnName("ts_sfrecno");
            entity.Property(e => e.TsSource)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ts_source");
            entity.Property(e => e.TsSrrecno).HasColumnName("ts_srrecno");
            entity.Property(e => e.TsSttime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ts_sttime");
            entity.Property(e => e.TsUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ts_update");
            entity.Property(e => e.TsUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ts_uplogin");
            entity.Property(e => e.TsUpsfrn).HasColumnName("ts_upsfrn");
        });

        modelBuilder.Entity<SpUserTable>(entity =>
        {
            entity.HasKey(e => e.UtRecno).HasName("pk_ut_recno");

            entity.ToTable("spUserTable");

            entity.HasIndex(e => e.UtChgdate, "UT_CHGDATE");

            entity.HasIndex(e => e.UtCode, "UT_CODE");

            entity.HasIndex(e => new { e.UtDocode, e.UtName, e.UtCode }, "UT_DNAMCOD");

            entity.HasIndex(e => e.UtDocode, "UT_DOCODE");

            entity.HasIndex(e => new { e.UtName, e.UtSeq, e.UtCode }, "UT_GRID");

            entity.HasIndex(e => new { e.UtName, e.UtSeq, e.UtCode }, "UT_NAMCODE");

            entity.HasIndex(e => e.UtName, "UT_NAME");

            entity.HasIndex(e => new { e.UtDocode, e.UtName, e.UtCode, e.UtDesc, e.UtText1 }, "UT_PRIMARY");

            entity.HasIndex(e => new { e.UtName, e.UtCode }, "UT_UNAMCOD");

            entity.HasIndex(e => new { e.UtDocode, e.UtName, e.UtCode, e.UtText1 }, "UT_UNIQUE");

            entity.Property(e => e.UtRecno).HasColumnName("ut_recno");
            entity.Property(e => e.UtChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ut_chgdate");
            entity.Property(e => e.UtChguser)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ut_chguser");
            entity.Property(e => e.UtCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ut_code");
            entity.Property(e => e.UtCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ut_crdate");
            entity.Property(e => e.UtCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ut_crlogin");
            entity.Property(e => e.UtCrsfrn).HasColumnName("ut_crsfrn");
            entity.Property(e => e.UtDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ut_desc");
            entity.Property(e => e.UtDocode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ut_docode");
            entity.Property(e => e.UtMemo1)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("ut_memo1");
            entity.Property(e => e.UtMemo2)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("ut_memo2");
            entity.Property(e => e.UtMemo3)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("ut_memo3");
            entity.Property(e => e.UtMemo4)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("ut_memo4");
            entity.Property(e => e.UtName)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ut_name");
            entity.Property(e => e.UtSeq)
                .HasColumnType("decimal(5, 0)")
                .HasColumnName("ut_seq");
            entity.Property(e => e.UtStatus)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ut_status");
            entity.Property(e => e.UtText1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ut_text1");
            entity.Property(e => e.UtText2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ut_text2");
            entity.Property(e => e.UtText3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ut_text3");
            entity.Property(e => e.UtText4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("ut_text4");
            entity.Property(e => e.UtType).HasColumnName("ut_type");
            entity.Property(e => e.UtUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ut_update");
            entity.Property(e => e.UtUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("ut_uplogin");
            entity.Property(e => e.UtUpsfrn).HasColumnName("ut_upsfrn");
            entity.Property(e => e.UtValue1)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("ut_value1");
            entity.Property(e => e.UtValue2)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("ut_value2");
            entity.Property(e => e.UtValue3)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("ut_value3");
            entity.Property(e => e.UtValue4)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("ut_value4");
        });

        modelBuilder.Entity<SpZip>(entity =>
        {
            entity.HasKey(e => e.ZpRecno).HasName("pk_zp_recno");

            entity.ToTable("spZips");

            entity.HasIndex(e => e.ZpUpdate, "ZP_upDATE");

            entity.Property(e => e.ZpRecno).HasColumnName("zp_recno");
            entity.Property(e => e.ZpCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("zp_crdate");
            entity.Property(e => e.ZpCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("zp_crlogin");
            entity.Property(e => e.ZpCrsfrn).HasColumnName("zp_crsfrn");
            entity.Property(e => e.ZpFile)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("zp_file");
            entity.Property(e => e.ZpGendesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("zp_gendesc");
            entity.Property(e => e.ZpSmrecno).HasColumnName("zp_smrecno");
            entity.Property(e => e.ZpUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("zp_update");
            entity.Property(e => e.ZpUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("zp_uplogin");
            entity.Property(e => e.ZpUpsfrn).HasColumnName("zp_upsfrn");

            entity.HasOne(d => d.ZpSmrecnoNavigation).WithMany(p => p.SpZips)
                .HasForeignKey(d => d.ZpSmrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_zp_smrecno_sm_recno");
        });

        modelBuilder.Entity<Spdflog>(entity =>
        {
            entity.HasKey(e => e.DlRecno).HasName("pk_dl_recno");

            entity.ToTable("spdflog");

            entity.Property(e => e.DlRecno).HasColumnName("dl_recno");
            entity.Property(e => e.DlCrdate)
                .HasColumnType("datetime")
                .HasColumnName("dl_crdate");
            entity.Property(e => e.DlCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("dl_crlogin");
            entity.Property(e => e.DlCrsfrn).HasColumnName("dl_crsfrn");
            entity.Property(e => e.DlNotes)
                .HasColumnType("text")
                .HasColumnName("dl_notes");
            entity.Property(e => e.DlSdir)
                .HasColumnType("text")
                .HasColumnName("dl_sdir");
            entity.Property(e => e.DlSfile)
                .HasColumnType("text")
                .HasColumnName("dl_sfile");
            entity.Property(e => e.DlTdrecno).HasColumnName("dl_tdrecno");
            entity.Property(e => e.DlUpdate)
                .HasColumnType("datetime")
                .HasColumnName("dl_update");
            entity.Property(e => e.DlUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("dl_uplogin");
            entity.Property(e => e.DlUpsfrn).HasColumnName("dl_upsfrn");

            entity.HasOne(d => d.DlTdrecnoNavigation).WithMany(p => p.Spdflogs)
                .HasForeignKey(d => d.DlTdrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_dl_tdrecno_td_recno");
        });

        modelBuilder.Entity<Spdpnd>(entity =>
        {
            entity.HasKey(e => e.DpRecno).HasName("pk_dp_recno");

            entity.ToTable("spdpnd");

            entity.HasIndex(e => e.DpChgdate, "DP_CHGDATE");

            entity.Property(e => e.DpRecno).HasColumnName("dp_recno");
            entity.Property(e => e.DpChfile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("dp_chfile");
            entity.Property(e => e.DpChgdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dp_chgdate");
            entity.Property(e => e.DpCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dp_crdate");
            entity.Property(e => e.DpCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("dp_crlogin");
            entity.Property(e => e.DpCrsfrn).HasColumnName("dp_crsfrn");
            entity.Property(e => e.DpSmrecch).HasColumnName("dp_smrecch");
            entity.Property(e => e.DpSmrecpr).HasColumnName("dp_smrecpr");
            entity.Property(e => e.DpUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dp_update");
            entity.Property(e => e.DpUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("dp_uplogin");
            entity.Property(e => e.DpUpsfrn).HasColumnName("dp_upsfrn");
            entity.Property(e => e.DpVersno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("dp_versno");
        });

        modelBuilder.Entity<Spfld>(entity =>
        {
            entity.HasKey(e => e.FlRecno).HasName("pk_fl_recno");

            entity.ToTable("spflds");

            entity.Property(e => e.FlRecno).HasColumnName("fl_recno");
            entity.Property(e => e.FlCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fl_crdate");
            entity.Property(e => e.FlCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("fl_crlogin");
            entity.Property(e => e.FlCrsfrn).HasColumnName("fl_crsfrn");
            entity.Property(e => e.FlGendesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("fl_gendesc");
            entity.Property(e => e.FlName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("fl_name");
            entity.Property(e => e.FlTbrecno).HasColumnName("fl_tbrecno");
            entity.Property(e => e.FlUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fl_update");
            entity.Property(e => e.FlUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("fl_uplogin");
            entity.Property(e => e.FlUpsfrn).HasColumnName("fl_upsfrn");

            entity.HasOne(d => d.FlTbrecnoNavigation).WithMany(p => p.Spflds)
                .HasForeignKey(d => d.FlTbrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_fl_tbrecno_tb_recno");
        });

        modelBuilder.Entity<Sphol>(entity =>
        {
            entity.HasKey(e => e.HoRecno).HasName("pk_ho_recno");

            entity.ToTable("sphols");

            entity.Property(e => e.HoRecno).HasColumnName("ho_recno");
            entity.Property(e => e.HoChgdate)
                .HasColumnType("datetime")
                .HasColumnName("ho_chgdate");
            entity.Property(e => e.HoCountry)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ho_country");
            entity.Property(e => e.HoCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ho_crdate");
            entity.Property(e => e.HoCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ho_crlogin");
            entity.Property(e => e.HoCrsfrn).HasColumnName("ho_crsfrn");
            entity.Property(e => e.HoGendesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ho_gendesc");
            entity.Property(e => e.HoItemid)
                .HasColumnType("text")
                .HasColumnName("ho_itemid");
            entity.Property(e => e.HoLogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ho_login");
            entity.Property(e => e.HoSfrecno).HasColumnName("ho_sfrecno");
            entity.Property(e => e.HoTsrecno).HasColumnName("ho_tsrecno");
            entity.Property(e => e.HoUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ho_update");
            entity.Property(e => e.HoUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ho_uplogin");
            entity.Property(e => e.HoUpsfrn).HasColumnName("ho_upsfrn");
            entity.Property(e => e.HoUsrsfrn).HasColumnName("ho_usrsfrn");

            entity.HasOne(d => d.HoSfrecnoNavigation).WithMany(p => p.Sphols)
                .HasForeignKey(d => d.HoSfrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ho_sfrecno_sf_recno");

            entity.HasOne(d => d.HoTsrecnoNavigation).WithMany(p => p.Sphols)
                .HasForeignKey(d => d.HoTsrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ho_tsrecno_ts_recno");
        });

        modelBuilder.Entity<Spmemo>(entity =>
        {
            entity.HasKey(e => e.MeRecno).HasName("pk_me_recno");

            entity.ToTable("spmemo");

            entity.HasIndex(e => e.MeCode, "uix_ME_CODE").IsUnique();

            entity.Property(e => e.MeRecno).HasColumnName("me_recno");
            entity.Property(e => e.MeBody)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("me_body");
            entity.Property(e => e.MeCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("me_code");
            entity.Property(e => e.MeCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("me_crdate");
            entity.Property(e => e.MeCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("me_crlogin");
            entity.Property(e => e.MeCrsfrn).HasColumnName("me_crsfrn");
            entity.Property(e => e.MeName)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("me_name");
            entity.Property(e => e.MeUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("me_update");
            entity.Property(e => e.MeUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("me_uplogin");
            entity.Property(e => e.MeUpsfrn).HasColumnName("me_upsfrn");
        });

        modelBuilder.Entity<Spnum>(entity =>
        {
            entity.HasKey(e => e.NuRecno).HasName("pk_nu_recno");

            entity.ToTable("spnums");

            entity.Property(e => e.NuRecno).HasColumnName("nu_recno");
            entity.Property(e => e.NuCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("nu_crdate");
            entity.Property(e => e.NuCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("nu_crlogin");
            entity.Property(e => e.NuCrsfrn).HasColumnName("nu_crsfrn");
            entity.Property(e => e.NuUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("nu_update");
            entity.Property(e => e.NuUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("nu_uplogin");
            entity.Property(e => e.NuUpsfrn).HasColumnName("nu_upsfrn");
        });

        modelBuilder.Entity<Spodet>(entity =>
        {
            entity.HasKey(e => e.OdRecno).HasName("pk_od_recno");

            entity.ToTable("spodet");

            entity.Property(e => e.OdRecno).HasColumnName("od_recno");
            entity.Property(e => e.OdCandate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("od_candate");
            entity.Property(e => e.OdCharge).HasColumnName("od_charge");
            entity.Property(e => e.OdCost)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("od_cost");
            entity.Property(e => e.OdCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("od_crdate");
            entity.Property(e => e.OdCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("od_crlogin");
            entity.Property(e => e.OdCrsfrn).HasColumnName("od_crsfrn");
            entity.Property(e => e.OdCurecno).HasColumnName("od_curecno");
            entity.Property(e => e.OdDelcost)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("od_delcost");
            entity.Property(e => e.OdDelgst)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("od_delgst");
            entity.Property(e => e.OdDelin)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("od_delin");
            entity.Property(e => e.OdDelout)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("od_delout");
            entity.Property(e => e.OdDetdesc)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("od_detdesc");
            entity.Property(e => e.OdGendesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("od_gendesc");
            entity.Property(e => e.OdGstin)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("od_gstin");
            entity.Property(e => e.OdIninvno)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("od_ininvno");
            entity.Property(e => e.OdInrecno).HasColumnName("od_inrecno");
            entity.Property(e => e.OdOrrecno).HasColumnName("od_orrecno");
            entity.Property(e => e.OdSfrecno).HasColumnName("od_sfrecno");
            entity.Property(e => e.OdUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("od_update");
            entity.Property(e => e.OdUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("od_uplogin");
            entity.Property(e => e.OdUpsfrn).HasColumnName("od_upsfrn");

            entity.HasOne(d => d.OdCurecnoNavigation).WithMany(p => p.Spodets)
                .HasForeignKey(d => d.OdCurecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_od_curecno_cu_recno");

            entity.HasOne(d => d.OdInrecnoNavigation).WithMany(p => p.Spodets)
                .HasForeignKey(d => d.OdInrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_od_inrecno_in_recno");

            entity.HasOne(d => d.OdOrrecnoNavigation).WithMany(p => p.Spodets)
                .HasForeignKey(d => d.OdOrrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_od_orrecno_or_recno");

            entity.HasOne(d => d.OdSfrecnoNavigation).WithMany(p => p.Spodets)
                .HasForeignKey(d => d.OdSfrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_od_sfrecno_sf_recno");
        });

        modelBuilder.Entity<Spord>(entity =>
        {
            entity.HasKey(e => e.OrRecno).HasName("pk_or_recno");

            entity.ToTable("spord");

            entity.Property(e => e.OrRecno).HasColumnName("or_recno");
            entity.Property(e => e.OrCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("or_crdate");
            entity.Property(e => e.OrCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("or_crlogin");
            entity.Property(e => e.OrCrsfrn).HasColumnName("or_crsfrn");
            entity.Property(e => e.OrDate)
                .HasDefaultValueSql("('')")
                .HasColumnType("datetime")
                .HasColumnName("or_date");
            entity.Property(e => e.OrDeliv)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("or_deliv");
            entity.Property(e => e.OrDetdesc)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("or_detdesc");
            entity.Property(e => e.OrGendesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("or_gendesc");
            entity.Property(e => e.OrSurecno).HasColumnName("or_surecno");
            entity.Property(e => e.OrUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("or_update");
            entity.Property(e => e.OrUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("or_uplogin");
            entity.Property(e => e.OrUpsfrn).HasColumnName("or_upsfrn");

            entity.HasOne(d => d.OrSurecnoNavigation).WithMany(p => p.Spords)
                .HasForeignKey(d => d.OrSurecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_or_surecno_su_recno");
        });

        modelBuilder.Entity<Spsecr>(entity =>
        {
            entity.HasKey(e => e.ScRecno).HasName("pk_sc_recno");

            entity.ToTable("spsecr");

            entity.Property(e => e.ScRecno).HasColumnName("sc_recno");
            entity.Property(e => e.ScCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sc_crdate");
            entity.Property(e => e.ScCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_crlogin");
            entity.Property(e => e.ScCrsfrn).HasColumnName("sc_crsfrn");
            entity.Property(e => e.ScDocode)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_docode");
            entity.Property(e => e.ScOrgroup)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_orgroup");
            entity.Property(e => e.ScPasswd)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_passwd");
            entity.Property(e => e.ScPbname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_pbname");
            entity.Property(e => e.ScPrname)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_prname");
            entity.Property(e => e.ScSlevel)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_slevel");
            entity.Property(e => e.ScType)
                .HasMaxLength(5)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_type");
            entity.Property(e => e.ScUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("sc_update");
            entity.Property(e => e.ScUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_uplogin");
            entity.Property(e => e.ScUpsfrn).HasColumnName("sc_upsfrn");
            entity.Property(e => e.ScVrname)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sc_vrname");
        });

        modelBuilder.Entity<Spsupp>(entity =>
        {
            entity.HasKey(e => e.SuRecno).HasName("pk_su_recno");

            entity.ToTable("spsupp");

            entity.Property(e => e.SuRecno).HasColumnName("su_recno");
            entity.Property(e => e.SuAccno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("su_accno");
            entity.Property(e => e.SuContact)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("su_contact");
            entity.Property(e => e.SuCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("su_crdate");
            entity.Property(e => e.SuCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("su_crlogin");
            entity.Property(e => e.SuCrsfrn).HasColumnName("su_crsfrn");
            entity.Property(e => e.SuDeliv)
                .HasColumnType("decimal(4, 2)")
                .HasColumnName("su_deliv");
            entity.Property(e => e.SuEmail)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("su_email");
            entity.Property(e => e.SuFax)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("su_fax");
            entity.Property(e => e.SuName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("su_name");
            entity.Property(e => e.SuPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("su_phone");
            entity.Property(e => e.SuUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("su_update");
            entity.Property(e => e.SuUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("su_uplogin");
            entity.Property(e => e.SuUpsfrn).HasColumnName("su_upsfrn");
            entity.Property(e => e.SuUrl)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("su_url");
            entity.Property(e => e.SuUserno)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("su_userno");
        });

        modelBuilder.Entity<Sptbl>(entity =>
        {
            entity.HasKey(e => e.TbRecno).HasName("pk_tb_recno");

            entity.ToTable("sptbls");

            entity.Property(e => e.TbRecno).HasColumnName("tb_recno");
            entity.Property(e => e.TbCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tb_crdate");
            entity.Property(e => e.TbCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("tb_crlogin");
            entity.Property(e => e.TbCrsfrn).HasColumnName("tb_crsfrn");
            entity.Property(e => e.TbGendesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tb_gendesc");
            entity.Property(e => e.TbName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tb_name");
            entity.Property(e => e.TbUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tb_update");
            entity.Property(e => e.TbUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("tb_uplogin");
            entity.Property(e => e.TbUpsfrn).HasColumnName("tb_upsfrn");
        });

        modelBuilder.Entity<Sptest>(entity =>
        {
            entity.HasKey(e => e.TtRecno).HasName("pk_tt_recno");

            entity.ToTable("sptest");

            entity.Property(e => e.TtRecno).HasColumnName("tt_recno");
            entity.Property(e => e.TtCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tt_crdate");
            entity.Property(e => e.TtCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("tt_crlogin");
            entity.Property(e => e.TtCrsfrn).HasColumnName("tt_crsfrn");
            entity.Property(e => e.TtGendesc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tt_gendesc");
            entity.Property(e => e.TtName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("tt_name");
            entity.Property(e => e.TtNotes)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("tt_notes");
            entity.Property(e => e.TtSmrecno).HasColumnName("tt_smrecno");
            entity.Property(e => e.TtUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tt_update");
            entity.Property(e => e.TtUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("tt_uplogin");
            entity.Property(e => e.TtUpsfrn).HasColumnName("tt_upsfrn");

            entity.HasOne(d => d.TtSmrecnoNavigation).WithMany(p => p.Sptests)
                .HasForeignKey(d => d.TtSmrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tt_smrecno_sm_recno");
        });

        modelBuilder.Entity<Sptstdf>(entity =>
        {
            entity.HasKey(e => e.TdRecno).HasName("pk_td_recno");

            entity.ToTable("sptstdf");

            entity.Property(e => e.TdRecno).HasColumnName("td_recno");
            entity.Property(e => e.TdCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("td_crdate");
            entity.Property(e => e.TdCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("td_crlogin");
            entity.Property(e => e.TdCrsfrn).HasColumnName("td_crsfrn");
            entity.Property(e => e.TdName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("td_name");
            entity.Property(e => e.TdNotes)
                .HasColumnType("text")
                .HasColumnName("td_notes");
            entity.Property(e => e.TdSddir)
                .HasColumnType("text")
                .HasColumnName("td_sddir");
            entity.Property(e => e.TdSdir)
                .HasColumnType("text")
                .HasColumnName("td_sdir");
            entity.Property(e => e.TdSfile)
                .HasColumnType("text")
                .HasColumnName("td_sfile");
            entity.Property(e => e.TdTddir)
                .HasColumnType("text")
                .HasColumnName("td_tddir");
            entity.Property(e => e.TdTdir)
                .HasColumnType("text")
                .HasColumnName("td_tdir");
            entity.Property(e => e.TdTfile)
                .HasColumnType("text")
                .HasColumnName("td_tfile");
            entity.Property(e => e.TdTtrecno).HasColumnName("td_ttrecno");
            entity.Property(e => e.TdUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("td_update");
            entity.Property(e => e.TdUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("td_uplogin");
            entity.Property(e => e.TdUpsfrn).HasColumnName("td_upsfrn");

            entity.HasOne(d => d.TdTtrecnoNavigation).WithMany(p => p.Sptstdfs)
                .HasForeignKey(d => d.TdTtrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_td_ttrecno_tt_recno");
        });

        modelBuilder.Entity<Sptsterr>(entity =>
        {
            entity.HasKey(e => e.TeRecno).HasName("pk_te_recno");

            entity.ToTable("sptsterr");

            entity.Property(e => e.TeRecno).HasColumnName("te_recno");
            entity.Property(e => e.TeCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("te_crdate");
            entity.Property(e => e.TeCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("te_crlogin");
            entity.Property(e => e.TeCrsfrn).HasColumnName("te_crsfrn");
            entity.Property(e => e.TeError)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("te_error");
            entity.Property(e => e.TeField)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("te_field");
            entity.Property(e => e.TeFile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("te_file");
            entity.Property(e => e.TeSource)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("te_source");
            entity.Property(e => e.TeTarget)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("te_target");
            entity.Property(e => e.TeTlrecno).HasColumnName("te_tlrecno");
            entity.Property(e => e.TeUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("te_update");
            entity.Property(e => e.TeUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("te_uplogin");
            entity.Property(e => e.TeUpsfrn).HasColumnName("te_upsfrn");

            entity.HasOne(d => d.TeTlrecnoNavigation).WithMany(p => p.Sptsterrs)
                .HasForeignKey(d => d.TeTlrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_te_tlrecno_tl_recno");
        });

        modelBuilder.Entity<Sptstfl>(entity =>
        {
            entity.HasKey(e => e.TfRecno).HasName("pk_tf_recno");

            entity.ToTable("sptstfl");

            entity.Property(e => e.TfRecno).HasColumnName("tf_recno");
            entity.Property(e => e.TfCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tf_crdate");
            entity.Property(e => e.TfCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("tf_crlogin");
            entity.Property(e => e.TfCrsfrn).HasColumnName("tf_crsfrn");
            entity.Property(e => e.TfExpres)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("tf_expres");
            entity.Property(e => e.TfFlrecno).HasColumnName("tf_flrecno");
            entity.Property(e => e.TfIsblank).HasColumnName("tf_isblank");
            entity.Property(e => e.TfIsexact).HasColumnName("tf_isexact");
            entity.Property(e => e.TfIsnow).HasColumnName("tf_isnow");
            entity.Property(e => e.TfIssame).HasColumnName("tf_issame");
            entity.Property(e => e.TfTtrecno).HasColumnName("tf_ttrecno");
            entity.Property(e => e.TfUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tf_update");
            entity.Property(e => e.TfUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("tf_uplogin");
            entity.Property(e => e.TfUpsfrn).HasColumnName("tf_upsfrn");
            entity.Property(e => e.TfValue)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("tf_value");

            entity.HasOne(d => d.TfFlrecnoNavigation).WithMany(p => p.Sptstfls)
                .HasForeignKey(d => d.TfFlrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tf_flrecno_fl_recno");

            entity.HasOne(d => d.TfTtrecnoNavigation).WithMany(p => p.Sptstfls)
                .HasForeignKey(d => d.TfTtrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tf_ttrecno_tt_recno");
        });

        modelBuilder.Entity<Sptstlog>(entity =>
        {
            entity.HasKey(e => e.TlRecno).HasName("pk_tl_recno");

            entity.ToTable("sptstlog");

            entity.Property(e => e.TlRecno).HasColumnName("tl_recno");
            entity.Property(e => e.TlCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tl_crdate");
            entity.Property(e => e.TlCrlogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("tl_crlogin");
            entity.Property(e => e.TlCrsfrn).HasColumnName("tl_crsfrn");
            entity.Property(e => e.TlDlrecno).HasColumnName("tl_dlrecno");
            entity.Property(e => e.TlMorecno).HasColumnName("tl_morecno");
            entity.Property(e => e.TlPrgnotes)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("tl_prgnotes");
            entity.Property(e => e.TlTstrslt)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("tl_tstrslt");
            entity.Property(e => e.TlUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tl_update");
            entity.Property(e => e.TlUplogin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("tl_uplogin");
            entity.Property(e => e.TlUpsfrn).HasColumnName("tl_upsfrn");

            entity.HasOne(d => d.TlDlrecnoNavigation).WithMany(p => p.Sptstlogs)
                .HasForeignKey(d => d.TlDlrecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tl_dlrecno_dl_recno");

            entity.HasOne(d => d.TlMorecnoNavigation).WithMany(p => p.Sptstlogs)
                .HasForeignKey(d => d.TlMorecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tl_morecno_mo_recno");
        });

        modelBuilder.Entity<Spusrt>(entity =>
        {
            entity.HasKey(e => e.UsRecno).HasName("pk_us_recno");

            entity.ToTable("spusrt");

            entity.Property(e => e.UsRecno).HasColumnName("us_recno");
            entity.Property(e => e.UsCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("us_code");
            entity.Property(e => e.UsComment)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("us_comment");
            entity.Property(e => e.UsCrdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("us_crdate");
            entity.Property(e => e.UsCrlogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("us_crlogin");
            entity.Property(e => e.UsCrsfrn).HasColumnName("us_crsfrn");
            entity.Property(e => e.UsCurecno).HasColumnName("us_curecno");
            entity.Property(e => e.UsDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("us_desc");
            entity.Property(e => e.UsMemo1)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("us_memo1");
            entity.Property(e => e.UsMemo2)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("us_memo2");
            entity.Property(e => e.UsMemo3)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("us_memo3");
            entity.Property(e => e.UsMemo4)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("us_memo4");
            entity.Property(e => e.UsMorecno).HasColumnName("us_morecno");
            entity.Property(e => e.UsName)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("us_name");
            entity.Property(e => e.UsText1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("us_text1");
            entity.Property(e => e.UsText2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("us_text2");
            entity.Property(e => e.UsText3)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("us_text3");
            entity.Property(e => e.UsText4)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("")
                .IsFixedLength()
                .HasColumnName("us_text4");
            entity.Property(e => e.UsUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("us_update");
            entity.Property(e => e.UsUplogin)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValueSql("(user_name())")
                .IsFixedLength()
                .HasColumnName("us_uplogin");
            entity.Property(e => e.UsUpsfrn).HasColumnName("us_upsfrn");
            entity.Property(e => e.UsValue1)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("us_value1");
            entity.Property(e => e.UsValue2)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("us_value2");
            entity.Property(e => e.UsValue3)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("us_value3");
            entity.Property(e => e.UsValue4)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("us_value4");

            entity.HasOne(d => d.UsCurecnoNavigation).WithMany(p => p.Spusrts)
                .HasForeignKey(d => d.UsCurecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_us_curecno_cu_recno");

            entity.HasOne(d => d.UsMorecnoNavigation).WithMany(p => p.Spusrts)
                .HasForeignKey(d => d.UsMorecno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_us_morecno_mo_recno");
        });

        modelBuilder.Entity<StagingSupportEmail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StagingS__3213E83F1F8719ED");

            entity.ToTable("StagingSupportEmail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActionAt)
                .HasColumnType("datetime")
                .HasColumnName("action_at");
            entity.Property(e => e.ActionBy).HasColumnName("action_by");
            entity.Property(e => e.Body)
                .HasColumnType("text")
                .HasColumnName("body");
            entity.Property(e => e.CcEmail)
                .HasColumnType("text")
                .HasColumnName("cc_email");
            entity.Property(e => e.FromEmail)
                .HasColumnType("text")
                .HasColumnName("from_email");
            entity.Property(e => e.FromName)
                .HasColumnType("text")
                .HasColumnName("from_name");
            entity.Property(e => e.IsHtmlContent)
                .HasDefaultValue(false)
                .HasColumnName("is_html_content");
            entity.Property(e => e.OutlookMessageId)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("outlook_message_id");
            entity.Property(e => e.StagingTime)
                .HasColumnType("datetime")
                .HasColumnName("staging_time");
            entity.Property(e => e.Status)
                .HasDefaultValue(0)
                .HasColumnName("status");
            entity.Property(e => e.Subject)
                .HasColumnType("text")
                .HasColumnName("subject");
            entity.Property(e => e.ToEmail)
                .HasColumnType("text")
                .HasColumnName("to_email");
        });

        modelBuilder.Entity<StagingSupportEmailAttachment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StagingS__3213E83FDC8DFE3A");

            entity.ToTable("StagingSupportEmail_Attachment");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AttachmentContent).HasColumnName("attachment_content");
            entity.Property(e => e.AttachmentName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("attachment_name");
            entity.Property(e => e.AttachmentPath)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("attachment_path");
            entity.Property(e => e.OutlookMessageId)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("outlook_message_id");
            entity.Property(e => e.StagingSupportEmailId).HasColumnName("staging_support_email_id");
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.RecNo).HasName("PK__system_s__97D3B39F5018681F");

            entity.ToTable("system_setting");

            entity.Property(e => e.RecNo).HasColumnName("rec_no");
            entity.Property(e => e.IsLiveMode).HasColumnName("is_live_mode");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
