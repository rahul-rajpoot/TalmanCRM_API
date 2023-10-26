using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace EntityModel.Models
{
    public partial class localdbContext : DbContext
    {
        public localdbContext()
        {
        }

        public localdbContext(DbContextOptions<localdbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Emailqueue> Emailqueues { get; set; } = null!;
        public virtual DbSet<EmailqueueAttachment> EmailqueueAttachments { get; set; } = null!;
        public virtual DbSet<Emailtemplate> Emailtemplates { get; set; } = null!;
        public virtual DbSet<EmailtemplateVariable> EmailtemplateVariables { get; set; } = null!;
        public virtual DbSet<Invoice> Invoices { get; set; } = null!;
        public virtual DbSet<InvoicePayment> InvoicePayments { get; set; } = null!;
        public virtual DbSet<Invoiceitem> Invoiceitems { get; set; } = null!;
        public virtual DbSet<Item> Items { get; set; } = null!;
        public virtual DbSet<Login> Logins { get; set; } = null!;
        public virtual DbSet<OnlineBooking> OnlineBookings { get; set; } = null!;
        public virtual DbSet<Payment> Payments { get; set; } = null!;
        public virtual DbSet<PrintingLog> PrintingLogs { get; set; } = null!;
        public virtual DbSet<Setting> Settings { get; set; } = null!;
        public virtual DbSet<Site> Sites { get; set; } = null!;
        public virtual DbSet<Sitechangelog> Sitechangelogs { get; set; } = null!;
        public virtual DbSet<Sitecontactdetail> Sitecontactdetails { get; set; } = null!;
        public virtual DbSet<SmsSummary> SmsSummaries { get; set; } = null!;
        public virtual DbSet<State> States { get; set; } = null!;
        public virtual DbSet<SupportIssueTimelineLog> SupportIssueTimelineLogs { get; set; } = null!;
        public virtual DbSet<SupportNote> SupportNotes { get; set; } = null!;
        public virtual DbSet<Supportissue> Supportissues { get; set; } = null!;
        public virtual DbSet<SupportissueAttachment> SupportissueAttachments { get; set; } = null!;
        public virtual DbSet<Supportissueactivity> Supportissueactivities { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseNpgsql("Server=aws-dotnet-dev-db.omnix.com.au; Database=Mediflex_Billing; User Id=postgres; Password=boknaai1;", x => x
                    .UseNodaTime()
                    .UseNetTopologySuite());
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Emailqueue>(entity =>
            {
                entity.ToTable("emailqueue");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.BccEmail)
                    .HasMaxLength(200)
                    .HasColumnName("bcc_email")
                    .HasDefaultValueSql("NULL::character varying");

                entity.Property(e => e.Body).HasColumnName("body");

                entity.Property(e => e.CcEmail)
                    .HasMaxLength(200)
                    .HasColumnName("cc_email")
                    .HasDefaultValueSql("NULL::character varying");

                entity.Property(e => e.CreatedBy).HasColumnName("created_by");

                entity.Property(e => e.FromEmail)
                    .HasMaxLength(50)
                    .HasColumnName("from_email")
                    .HasDefaultValueSql("NULL::character varying");

                entity.Property(e => e.FromName)
                    .HasMaxLength(50)
                    .HasColumnName("from_name")
                    .HasDefaultValueSql("NULL::character varying");

                entity.Property(e => e.IsHtmlContent)
                    .HasColumnName("is_html_content")
                    .HasDefaultValueSql("'0'::smallint");

                entity.Property(e => e.LastFailTime).HasColumnName("last_fail_time");

                entity.Property(e => e.QueueTime).HasColumnName("queue_time");

                entity.Property(e => e.ReplyTo)
                    .HasMaxLength(50)
                    .HasColumnName("reply_to")
                    .HasDefaultValueSql("NULL::character varying");

                entity.Property(e => e.SentFailCount).HasColumnName("sent_fail_count");

                entity.Property(e => e.SentFailedError)
                    .HasMaxLength(250)
                    .HasColumnName("sent_failed_error")
                    .HasDefaultValueSql("NULL::character varying");

                entity.Property(e => e.SentTime).HasColumnName("sent_time");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.Subject)
                    .HasMaxLength(300)
                    .HasColumnName("subject");

                entity.Property(e => e.TemplateId).HasColumnName("template_id");

                entity.Property(e => e.TemplateType).HasColumnName("template_type");

                entity.Property(e => e.ToEmail)
                    .HasMaxLength(200)
                    .HasColumnName("to_email");
            });

            modelBuilder.Entity<EmailqueueAttachment>(entity =>
            {
                entity.ToTable("emailqueue_attachment");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.AttachmentContent).HasColumnName("attachment_content");

                entity.Property(e => e.AttachmentName)
                    .HasMaxLength(200)
                    .HasColumnName("attachment_name");

                entity.Property(e => e.EmailqueueId).HasColumnName("emailqueue_id");
            });

            modelBuilder.Entity<Emailtemplate>(entity =>
            {
                entity.ToTable("emailtemplate");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.BccEmail).HasColumnName("bcc_email");

                entity.Property(e => e.CcEmail).HasColumnName("cc_email");

                entity.Property(e => e.Content).HasColumnName("content");

                entity.Property(e => e.CreatedBy).HasColumnName("created_by");

                entity.Property(e => e.CreatedDate).HasColumnName("created_date");

                entity.Property(e => e.IsDefault)
                    .HasColumnName("is_default")
                    .HasDefaultValueSql("'0'::smallint");

                entity.Property(e => e.IsEnable)
                    .HasColumnName("is_enable")
                    .HasDefaultValueSql("'1'::smallint");

                entity.Property(e => e.LastUpdated).HasColumnName("last_updated");

                entity.Property(e => e.LastUpdatedBy).HasColumnName("last_updated_by");

                entity.Property(e => e.Name).HasColumnName("name");

                entity.Property(e => e.Subject).HasColumnName("subject");

                entity.Property(e => e.TemplateType).HasColumnName("template_type");

                entity.Property(e => e.ToEmail).HasColumnName("to_email");
            });

            modelBuilder.Entity<EmailtemplateVariable>(entity =>
            {
                entity.ToTable("emailtemplate_variable");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.DefaultValue).HasColumnName("default_value");

                entity.Property(e => e.IsEnable)
                    .HasColumnName("is_enable")
                    .HasDefaultValueSql("'1'::smallint");

                entity.Property(e => e.Name).HasColumnName("name");

                entity.Property(e => e.TemplateType).HasColumnName("template_type");
            });

            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.Invoicenumber)
                    .HasName("Invoice_pkey");

                entity.ToTable("invoice");

                entity.Property(e => e.Invoicenumber)
                    .HasMaxLength(31)
                    .HasColumnName("invoicenumber");

                entity.Property(e => e.BillBuildingname)
                    .HasMaxLength(100)
                    .HasColumnName("bill_buildingname");

                entity.Property(e => e.BillCity)
                    .HasMaxLength(100)
                    .HasColumnName("bill_city");

                entity.Property(e => e.BillCountry)
                    .HasMaxLength(50)
                    .HasColumnName("bill_country");

                entity.Property(e => e.BillEmail)
                    .HasMaxLength(70)
                    .HasColumnName("bill_email");

                entity.Property(e => e.BillFax)
                    .HasMaxLength(30)
                    .HasColumnName("bill_fax");

                entity.Property(e => e.BillPhone)
                    .HasMaxLength(30)
                    .HasColumnName("bill_phone");

                entity.Property(e => e.BillPostcode)
                    .HasMaxLength(9)
                    .HasColumnName("bill_postcode");

                entity.Property(e => e.BillState)
                    .HasMaxLength(50)
                    .HasColumnName("bill_state");

                entity.Property(e => e.BillStreetname)
                    .HasMaxLength(150)
                    .HasColumnName("bill_streetname");

                entity.Property(e => e.Currency)
                    .HasMaxLength(3)
                    .HasColumnName("currency");

                entity.Property(e => e.Duedate).HasColumnName("duedate");

                entity.Property(e => e.Invoicedate).HasColumnName("invoicedate");

                entity.Property(e => e.Invoicegst).HasColumnName("invoicegst");

                entity.Property(e => e.Invoicetotalexgst).HasColumnName("invoicetotalexgst");

                entity.Property(e => e.Invoicetotalinclgst).HasColumnName("invoicetotalinclgst");

                entity.Property(e => e.Issuedate).HasColumnName("issuedate");

                entity.Property(e => e.Outstandingamount).HasColumnName("outstandingamount");

                entity.Property(e => e.Paidamount).HasColumnName("paidamount");

                entity.Property(e => e.PurchageOrderNo).HasColumnName("purchage_order_no");

                entity.Property(e => e.SiteId)
                    .HasMaxLength(50)
                    .HasColumnName("site_id");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.Thsimportdate).HasColumnName("thsimportdate");

                entity.Property(e => e.Thsimportflag).HasColumnName("thsimportflag");

                entity.Property(e => e.Thsimportmessage)
                    .HasMaxLength(200)
                    .HasColumnName("thsimportmessage");

                entity.Property(e => e.Totalcreditamount).HasColumnName("totalcreditamount");
            });

            modelBuilder.Entity<InvoicePayment>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("invoice_payment_pkey");

                entity.ToTable("invoice_payment");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.Appliedby)
                    .HasMaxLength(20)
                    .HasColumnName("appliedby")
                    .HasDefaultValueSql("'ADMIN123'::character varying");

                entity.Property(e => e.DateApplied).HasColumnName("date_applied");

                entity.Property(e => e.InvoiceDate).HasColumnName("invoice_date");

                entity.Property(e => e.InvoiceTotal).HasColumnName("invoice_total");

                entity.Property(e => e.Invoicenumber)
                    .HasMaxLength(31)
                    .HasColumnName("invoicenumber");

                entity.Property(e => e.OutstandigAmount).HasColumnName("outstandig_amount");

                entity.Property(e => e.PaymentAmount).HasColumnName("payment_amount");

                entity.Property(e => e.PaymentRecno).HasColumnName("payment_recno");

                entity.Property(e => e.Paymentdate).HasColumnName("paymentdate");

                entity.Property(e => e.Timeapplied)
                    .HasMaxLength(20)
                    .HasColumnName("timeapplied");
            });

            modelBuilder.Entity<Invoiceitem>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("invoiceitem_pkey");

                entity.ToTable("invoiceitem");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.Invoicenumber)
                    .HasMaxLength(31)
                    .HasColumnName("invoicenumber");

                entity.Property(e => e.Itemcode)
                    .HasMaxLength(10)
                    .HasColumnName("itemcode");

                entity.Property(e => e.Itemdescription).HasColumnName("itemdescription");

                entity.Property(e => e.Linetotalextax)
                    .HasColumnType("money")
                    .HasColumnName("linetotalextax");

                entity.Property(e => e.Linetotalinctax).HasColumnName("linetotalinctax");

                entity.Property(e => e.Linetype).HasColumnName("linetype");

                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.Property(e => e.Unitpriceextax).HasColumnName("unitpriceextax");

                entity.Property(e => e.Unitpriceinctax).HasColumnName("unitpriceinctax");
            });

            modelBuilder.Entity<Item>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("item_pkey");

                entity.ToTable("item");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.Code)
                    .HasMaxLength(10)
                    .HasColumnName("code");

                entity.Property(e => e.Description)
                    .HasMaxLength(1000)
                    .HasColumnName("description");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("name");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.Unitpriceextax)
                    .HasPrecision(13, 2)
                    .HasColumnName("unitpriceextax");
            });

            modelBuilder.Entity<Login>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("login_pkey");

                entity.ToTable("login");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.AuthToken).HasColumnName("auth_token");

                entity.Property(e => e.Loginid)
                    .HasMaxLength(20)
                    .HasColumnName("loginid");

                entity.Property(e => e.Name)
                    .HasMaxLength(150)
                    .HasColumnName("name");

                entity.Property(e => e.Password)
                    .HasMaxLength(20)
                    .HasColumnName("password");

                entity.Property(e => e.Securityrole).HasColumnName("securityrole");

                entity.Property(e => e.Status).HasColumnName("status");
            });

            modelBuilder.Entity<OnlineBooking>(entity =>
            {
                entity.HasKey(e => e.RecNo)
                    .HasName("online_booking_pkey");

                entity.ToTable("online_booking");

                entity.Property(e => e.RecNo).HasColumnName("rec_no");

                entity.Property(e => e.Amount).HasColumnName("amount");

                entity.Property(e => e.BillingMonth).HasColumnName("billing_month");

                entity.Property(e => e.Count).HasColumnName("count");

                entity.Property(e => e.ImportDate).HasColumnName("import_date");

                entity.Property(e => e.Invoice).HasColumnName("invoice");

                entity.Property(e => e.SiteId).HasColumnName("site_id");

                entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasComment("1.Delete");
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("payment_pkey");

                entity.ToTable("payment");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.Amount).HasColumnName("amount");

                entity.Property(e => e.Comments).HasColumnName("comments");

                entity.Property(e => e.Credit)
                    .HasPrecision(12, 2)
                    .HasColumnName("credit")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Dateapplied).HasColumnName("dateapplied");

                entity.Property(e => e.Paidstatusrecordedby).HasColumnName("paidstatusrecordedby");

                entity.Property(e => e.Paidstatusrecordedon).HasColumnName("paidstatusrecordedon");

                entity.Property(e => e.Paymentdate).HasColumnName("paymentdate");

                entity.Property(e => e.Paymentmethod)
                    .HasMaxLength(20)
                    .HasColumnName("paymentmethod");

                entity.Property(e => e.SiteId)
                    .HasMaxLength(50)
                    .HasColumnName("site_id");

                entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.Timeapplied)
                    .HasMaxLength(20)
                    .HasColumnName("timeapplied");

                entity.Property(e => e.Total).HasColumnName("total");

                entity.Property(e => e.TotalAmountPay).HasColumnName("total_amount_pay");
            });

            modelBuilder.Entity<PrintingLog>(entity =>
            {
                entity.HasKey(e => e.LineNo)
                    .HasName("printing_log_pkey");

                entity.ToTable("printing_log");

                entity.Property(e => e.LineNo).HasColumnName("line_no");

                entity.Property(e => e.Message).HasColumnName("message");

                entity.Property(e => e.Path).HasColumnName("path");

                entity.Property(e => e.StackTrace).HasColumnName("stack_trace");

                entity.Property(e => e.Time).HasColumnName("time");
            });

            modelBuilder.Entity<Setting>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("setting_pkey");

                entity.ToTable("setting");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.BillingMaintenanceBaseFeeExtax)
                    .HasPrecision(13, 2)
                    .HasColumnName("billing_maintenance_base_fee_extax");

                entity.Property(e => e.InvoicenumberPrefix)
                    .HasMaxLength(31)
                    .HasColumnName("invoicenumber_prefix");

                entity.Property(e => e.NextInvoicenumber)
                    .HasMaxLength(31)
                    .HasColumnName("next_invoicenumber");

                entity.Property(e => e.NextSiteId)
                    .HasMaxLength(50)
                    .HasColumnName("next_site_id");
            });

            modelBuilder.Entity<Site>(entity =>
            {
                entity.ToTable("site");

                entity.Property(e => e.SiteId)
                    .HasMaxLength(50)
                    .HasColumnName("site_id");

                entity.Property(e => e.Abn)
                    .HasMaxLength(15)
                    .HasColumnName("abn");

                entity.Property(e => e.AddressLine1)
                    .HasMaxLength(150)
                    .HasColumnName("address_line1");

                entity.Property(e => e.AddressLine2)
                    .HasMaxLength(150)
                    .HasColumnName("address_line2");

                entity.Property(e => e.BillEmail)
                    .HasMaxLength(70)
                    .HasColumnName("bill_email");

                entity.Property(e => e.BillingLicenseCount).HasColumnName("billing_license_count");

                entity.Property(e => e.BillingMaintenanceBaseFeeExtax)
                    .HasPrecision(13, 2)
                    .HasColumnName("billing_maintenance_base_fee_extax");

                entity.Property(e => e.BillingMaintenanceExpiry).HasColumnName("billing_maintenance_expiry");

                entity.Property(e => e.BillingMaintenanceFeeExtax)
                    .HasPrecision(13, 2)
                    .HasColumnName("billing_maintenance_fee_extax");

                entity.Property(e => e.BillingMaintenanceFeePerlicenseExtax)
                    .HasPrecision(13, 2)
                    .HasColumnName("billing_maintenance_fee_perlicense_extax");

                entity.Property(e => e.City)
                    .HasMaxLength(100)
                    .HasColumnName("city");

                entity.Property(e => e.ClinicalDayExtend).HasColumnName("clinical_day_extend");

                entity.Property(e => e.ClinicalDayReason).HasColumnName("clinical_day_reason");

                entity.Property(e => e.ClinicalFlag)
                    .HasColumnName("clinical_flag")
                    .HasDefaultValueSql("false");

                entity.Property(e => e.ClinicalLicenseCount).HasColumnName("clinical_license_count");

                entity.Property(e => e.ClinicalSubscriptionExpiry).HasColumnName("clinical_subscription_expiry");

                entity.Property(e => e.ClinicalSubscriptionFeeExtax)
                    .HasPrecision(13, 2)
                    .HasColumnName("clinical_subscription_fee_extax");

                entity.Property(e => e.ClinicalSubscriptionFeePerlicenseExtax)
                    .HasPrecision(13, 2)
                    .HasColumnName("clinical_subscription_fee_perlicense__extax");

                entity.Property(e => e.ClinicalSubscriptionStartDate).HasColumnName("clinical_subscription_start_date");

                entity.Property(e => e.Company)
                    .HasMaxLength(100)
                    .HasColumnName("company");

                entity.Property(e => e.Country)
                    .HasMaxLength(50)
                    .HasColumnName("country");

                entity.Property(e => e.CreditTo).HasColumnName("credit_to");

                entity.Property(e => e.DeactivationDate).HasColumnName("deactivation_date");

                entity.Property(e => e.DeactivationReason)
                    .HasMaxLength(70)
                    .HasColumnName("deactivation_reason");

                entity.Property(e => e.ExtensionDateClinical).HasColumnName("extension_date_clinical");

                entity.Property(e => e.ExtensionDateMediflexCore).HasColumnName("extension_date_mediflex_core");

                entity.Property(e => e.Gstapplicable).HasColumnName("gstapplicable");

                entity.Property(e => e.Lastupdatedate).HasColumnName("lastupdatedate");

                entity.Property(e => e.LeftTo).HasColumnName("left_to");

                entity.Property(e => e.MediflexCoreFlag)
                    .HasColumnName("mediflex_core_flag")
                    .HasDefaultValueSql("false");

                entity.Property(e => e.MediflexDayExtend).HasColumnName("mediflex_day_extend");

                entity.Property(e => e.MediflexDayReason).HasColumnName("mediflex_day_reason");

                entity.Property(e => e.MediflexSetupDate).HasColumnName("mediflex_setup_date");

                entity.Property(e => e.MediflexVersion)
                    .HasMaxLength(30)
                    .HasColumnName("mediflex_version");

                entity.Property(e => e.Notes).HasColumnName("notes");

                entity.Property(e => e.PaymentTermsIndays).HasColumnName("payment_terms_indays");

                entity.Property(e => e.Postcode)
                    .HasMaxLength(9)
                    .HasColumnName("postcode");

                entity.Property(e => e.PracticeEmail)
                    .HasMaxLength(70)
                    .HasColumnName("practice_email");

                entity.Property(e => e.PracticeName)
                    .HasMaxLength(150)
                    .HasColumnName("practice_name");

                entity.Property(e => e.State)
                    .HasMaxLength(50)
                    .HasColumnName("state");

                entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasComment("0:Setting-up, 1:Active, 3:Inactive, 4:Subcription Cancelled");

                entity.Property(e => e.SubcriptionCancelledDate).HasColumnName("subcription_cancelled_date");

                entity.Property(e => e.SubcriptionCancelledReason).HasColumnName("subcription_cancelled_reason");

                entity.Property(e => e.VdfLicense)
                    .HasColumnName("vdf_license")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.VdfLicenseExpiry).HasColumnName("vdf_license_expiry");

                entity.Property(e => e.VdfLicenseKey).HasColumnName("vdf_license_key");

                entity.Property(e => e.VdfSerialNo)
                    .HasColumnName("vdf_serial_no")
                    .HasDefaultValueSql("0");
            });

            modelBuilder.Entity<Sitechangelog>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("sitechangelog_pkey");

                entity.ToTable("sitechangelog");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.ActionDate).HasColumnName("action_date");

                entity.Property(e => e.Activityperformedby)
                    .HasMaxLength(20)
                    .HasColumnName("activityperformedby");

                entity.Property(e => e.ChangeFor)
                    .HasMaxLength(50)
                    .HasColumnName("change_for");

                entity.Property(e => e.ChangeType)
                    .HasMaxLength(50)
                    .HasColumnName("change_type");

                entity.Property(e => e.NewValue)
                    .HasMaxLength(50)
                    .HasColumnName("new_value");

                entity.Property(e => e.PreviousValue)
                    .HasMaxLength(50)
                    .HasColumnName("previous_value");

                entity.Property(e => e.SiteId)
                    .HasMaxLength(50)
                    .HasColumnName("site_id");
            });

            modelBuilder.Entity<Sitecontactdetail>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("sitecontactdetail_pkey");

                entity.ToTable("sitecontactdetail");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.AddressLine1)
                    .HasMaxLength(150)
                    .HasColumnName("address_line1");

                entity.Property(e => e.AddressLine2)
                    .HasMaxLength(150)
                    .HasColumnName("address_line2");

                entity.Property(e => e.City)
                    .HasMaxLength(100)
                    .HasColumnName("city");

                entity.Property(e => e.Country)
                    .HasMaxLength(50)
                    .HasColumnName("country");

                entity.Property(e => e.Email)
                    .HasMaxLength(70)
                    .HasColumnName("email");

                entity.Property(e => e.FirstName)
                    .HasMaxLength(50)
                    .HasColumnName("first_name");

                entity.Property(e => e.Gender)
                    .HasMaxLength(30)
                    .HasColumnName("gender");

                entity.Property(e => e.Isprimarycontact).HasColumnName("isprimarycontact");

                entity.Property(e => e.LastName)
                    .HasMaxLength(50)
                    .HasColumnName("last_name");

                entity.Property(e => e.Location)
                    .HasMaxLength(100)
                    .HasColumnName("location");

                entity.Property(e => e.MobilePhone)
                    .HasMaxLength(30)
                    .HasColumnName("mobile_phone");

                entity.Property(e => e.Note)
                    .HasMaxLength(70)
                    .HasColumnName("note");

                entity.Property(e => e.Phone)
                    .HasMaxLength(30)
                    .HasColumnName("phone");

                entity.Property(e => e.Position)
                    .HasMaxLength(30)
                    .HasColumnName("position");

                entity.Property(e => e.Postcode)
                    .HasMaxLength(9)
                    .HasColumnName("postcode");

                entity.Property(e => e.SiteId)
                    .HasMaxLength(50)
                    .HasColumnName("site_id");

                entity.Property(e => e.State)
                    .HasMaxLength(50)
                    .HasColumnName("state");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.Title)
                    .HasMaxLength(10)
                    .HasColumnName("title");

                entity.Property(e => e.Type).HasColumnName("type");

                entity.Property(e => e.WithBuisnessSince).HasColumnName("with_buisness_since");
            });

            modelBuilder.Entity<SmsSummary>(entity =>
            {
                entity.HasKey(e => e.RecNo)
                    .HasName("sms_summary_pkey");

                entity.ToTable("sms_summary");

                entity.Property(e => e.RecNo).HasColumnName("rec_no");

                entity.Property(e => e.Account).HasColumnName("account");

                entity.Property(e => e.AccountName).HasColumnName("account_name");

                entity.Property(e => e.Amount).HasColumnName("amount");

                entity.Property(e => e.BillingMonth)
                    .HasColumnName("billing_month")
                    .HasDefaultValueSql("(2 / 2023)");

                entity.Property(e => e.ImportDate).HasColumnName("import_date");

                entity.Property(e => e.Inbound).HasColumnName("inbound");

                entity.Property(e => e.InvoiceNumber).HasColumnName("invoice_number");

                entity.Property(e => e.Outbound).HasColumnName("outbound");

                entity.Property(e => e.SiteId).HasColumnName("site_id");

                entity.Property(e => e.Units).HasColumnName("units");
            });

            modelBuilder.Entity<State>(entity =>
            {
                entity.ToTable("state");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Country).HasColumnName("country");

                entity.Property(e => e.Depot).HasColumnName("depot");

                entity.Property(e => e.LocCode).HasColumnName("loc_code");

                entity.Property(e => e.Postcode).HasColumnName("postcode");

                entity.Property(e => e.State1).HasColumnName("state");

                entity.Property(e => e.Suburb).HasColumnName("suburb");
            });

            modelBuilder.Entity<SupportIssueTimelineLog>(entity =>
            {
                entity.HasKey(e => e.RecNo)
                    .HasName("support_issue_timeline_log_pkey");

                entity.ToTable("support_issue_timeline_log");

                entity.Property(e => e.RecNo).HasColumnName("rec_no");

                entity.Property(e => e.ActionType).HasColumnName("action_type");

                entity.Property(e => e.ActionTypeName).HasColumnName("action_type_name");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .HasColumnName("created_by");

                entity.Property(e => e.CreationDate)
                    .HasColumnType("timestamp(0) without time zone")
                    .HasColumnName("creation_date");

                entity.Property(e => e.Description).HasColumnName("description");

                entity.Property(e => e.MasterRecNo).HasColumnName("master_rec_no");

                entity.Property(e => e.SubmasterName).HasColumnName("submaster_name");

                entity.Property(e => e.SubmasterRecNo).HasColumnName("submaster_rec_no");
            });

            modelBuilder.Entity<SupportNote>(entity =>
            {
                entity.HasKey(e => e.RecNo)
                    .HasName("support_note_pkey");

                entity.ToTable("support_note");

                entity.Property(e => e.RecNo).HasColumnName("rec_no");

                entity.Property(e => e.CreatedBy).HasColumnName("created_by");

                entity.Property(e => e.CreationDate)
                    .HasColumnType("timestamp(0) with time zone")
                    .HasColumnName("creation_date");

                entity.Property(e => e.Note).HasColumnName("note");

                entity.Property(e => e.SupportRecno).HasColumnName("support_recno");

                entity.Property(e => e.Title).HasColumnName("title");
            });

            modelBuilder.Entity<Supportissue>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("supportissue_pkey");

                entity.ToTable("supportissue");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.Assignedto)
                    .HasMaxLength(100)
                    .HasColumnName("assignedto");

                entity.Property(e => e.Description).HasColumnName("description");

                entity.Property(e => e.FirstRespondedBy)
                    .HasMaxLength(100)
                    .HasColumnName("first_responded_by");

                entity.Property(e => e.Issuetype).HasColumnName("issuetype");

                entity.Property(e => e.Loggedby)
                    .HasMaxLength(100)
                    .HasColumnName("loggedby");

                entity.Property(e => e.Loggedon).HasColumnName("loggedon");

                entity.Property(e => e.Priority).HasColumnName("priority");

                entity.Property(e => e.Reportedby)
                    .HasMaxLength(100)
                    .HasColumnName("reportedby");

                entity.Property(e => e.Resolution).HasColumnName("resolution");

                entity.Property(e => e.SiteId)
                    .HasMaxLength(50)
                    .HasColumnName("site_id");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.Subject).HasColumnName("subject");

                entity.Property(e => e.Summary)
                    .HasMaxLength(500)
                    .HasColumnName("summary");

                entity.Property(e => e.Totalbillabletime).HasColumnName("totalbillabletime");

                entity.Property(e => e.Totalsupporttime).HasColumnName("totalsupporttime");
            });

            modelBuilder.Entity<SupportissueAttachment>(entity =>
            {
                entity.HasKey(e => e.RecNo)
                    .HasName("supportissue_attachment_pkey");

                entity.ToTable("supportissue_attachment");

                entity.Property(e => e.RecNo).HasColumnName("rec_no");

                entity.Property(e => e.AttachmentedBy)
                    .HasMaxLength(20)
                    .HasColumnName("attachmented_by");

                entity.Property(e => e.Content).HasColumnName("content");

                entity.Property(e => e.Date).HasColumnName("date");

                entity.Property(e => e.Name)
                    .HasMaxLength(200)
                    .HasColumnName("name");

                entity.Property(e => e.SupportissueRecno).HasColumnName("supportissue_recno");
            });

            modelBuilder.Entity<Supportissueactivity>(entity =>
            {
                entity.HasKey(e => e.Recno)
                    .HasName("supportissueactivity_pkey");

                entity.ToTable("supportissueactivity");

                entity.Property(e => e.Recno).HasColumnName("recno");

                entity.Property(e => e.Activitydate).HasColumnName("activitydate");

                entity.Property(e => e.Activityperformedby).HasColumnName("activityperformedby");

                entity.Property(e => e.Activityperformertype).HasColumnName("activityperformertype");

                entity.Property(e => e.Billablesupporttime).HasColumnName("billablesupporttime");

                entity.Property(e => e.Billinginvoicenumber)
                    .HasMaxLength(31)
                    .HasColumnName("billinginvoicenumber");

                entity.Property(e => e.Description).HasColumnName("description");

                entity.Property(e => e.Isbilled)
                    .HasColumnType("bit(1)")
                    .HasColumnName("isbilled");

                entity.Property(e => e.Supportissuerecno).HasColumnName("supportissuerecno");

                entity.Property(e => e.Totalsupporttime).HasColumnName("totalsupporttime");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
