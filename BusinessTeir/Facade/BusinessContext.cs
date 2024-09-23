using BusinessTeir.BusinessObjects;
using BusinessTeir.Framework.Utils;
using System;

namespace Business.Facade
{
    public class BusinessContext
    {
        private SignedInUserPrivilege _signedInUserPrivilege;
        public BusinessContext(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public LoginManager GetLoginManager()
        {
            return new LoginManager(this._signedInUserPrivilege);
        }
        public SupportRequestsManager GetSupportRequestsManager()
        {
            return new SupportRequestsManager(this._signedInUserPrivilege);
        }

        public StagingSupportEmailManager GetStagingSupportEmailManager()
        {
            return new StagingSupportEmailManager(this._signedInUserPrivilege);

        }
        public StagingSupportEmailAttachmentManager GetStagingSupportEmailAttachmentManager()
        {
            return new StagingSupportEmailAttachmentManager(this._signedInUserPrivilege);
        }
        public SpContactsManager GetSpContactsManager()
        {
            return new SpContactsManager(this._signedInUserPrivilege);
        }
        public SpClientReleaseManager GetSpClientReleaseManager()
        {
            return new SpClientReleaseManager(this._signedInUserPrivilege);
        }
        public UserManager GetSpUserTablesManager()
        {
            return new UserManager(this._signedInUserPrivilege);
        }
        public SystemManager GetSpSystemTableManager()
        {
            return new SystemManager(this._signedInUserPrivilege);
        }
        public StaffManager GetSpStaffManager()
        {
            return new StaffManager(this._signedInUserPrivilege);
        }
        public ClientManager GetClientManager()
        {
            return new ClientManager(this._signedInUserPrivilege);
        }
        public ApplicationManager GetApplicationManager()
        {
            return new ApplicationManager(this._signedInUserPrivilege);
        }
        public ProjectManager GetProjectManager()
        {
            return new ProjectManager(this._signedInUserPrivilege);
        }
        public MajorReleaseManager GetMajorReleaseManager()
        {
            return new MajorReleaseManager(this._signedInUserPrivilege);
        }
        public SoftwareMasterManager GetSoftwareMasterManager()
        {
            return new SoftwareMasterManager(this._signedInUserPrivilege);
        }
        public AttachmentManager GetAttachmentManager()
        {
            return new AttachmentManager(this._signedInUserPrivilege);
        }
        public SpTimesheetManager GetSpTimesheetManager()
        {
            return new SpTimesheetManager(this._signedInUserPrivilege);
        }
        public ClientVisitManager GetClientVisitManager()
        {
            return new ClientVisitManager(this._signedInUserPrivilege);
        }
        public ModificationManager GetModificationManager()
        {
            return new ModificationManager(this._signedInUserPrivilege);
        }        
        public ContractManager GetContractManager()
        {
            return new ContractManager(this._signedInUserPrivilege);
        }
        public InvoiceManager GetInvoiceManager()
        {
            return new InvoiceManager(this._signedInUserPrivilege);
        }
        public QuotationManager GetQuotationManager()
        {
            return new QuotationManager(this._signedInUserPrivilege);
        }
        public SpClientSystemManager GetSpClientSystemManager()
        {
            return new SpClientSystemManager(this._signedInUserPrivilege);
        }
        public ModSrLinkManager GetModSrLinkManager()
        {
            return new ModSrLinkManager(this._signedInUserPrivilege);
        }
        public SystemCodeManager GetSystemCodeManager()
        {
            return new SystemCodeManager(this._signedInUserPrivilege);
        }
        public SrbudgetHourManager GetSrbudgetHourManager()
        {
            return new SrbudgetHourManager(this._signedInUserPrivilege);
        }
        public ReleaseSoftwareManager GetReleaseSoftwareManager()
        {
            return new ReleaseSoftwareManager(this._signedInUserPrivilege);
        }
        public ItemManager GetItemManager()
        {
            return new ItemManager(this._signedInUserPrivilege);
        }
        public ModStatusHistoryManager GetModStatusHistoryManager()
        {
            return new ModStatusHistoryManager(this._signedInUserPrivilege);
        }
        public AspUserManager GetAspUserManager()
        {
            return new AspUserManager(this._signedInUserPrivilege);
        }

        public InvoiceItemManager GetInvoiceItemManager()
        {
            return new InvoiceItemManager(this._signedInUserPrivilege);
        }
        public CpiIncrementManager GetCpiIncreementManager()
        {
            return new CpiIncrementManager(this._signedInUserPrivilege);
        }
        public DocumentfileManager GetDocumentfileManager()
        {
            return new DocumentfileManager(this._signedInUserPrivilege);
        }
        public ClientContractAuditLogManager GetClientContractAuditLogManager()
        {
            return new ClientContractAuditLogManager(this._signedInUserPrivilege);
        }
        public PaymentManager GetPaymentManager()
        {
            return new PaymentManager(this._signedInUserPrivilege);
        }
        public SpSrstatusHistoryManager GetSpSrstatusHistoryManager()
        {
            return new SpSrstatusHistoryManager(this._signedInUserPrivilege);
        }
        public DocumentPrintTemplatesManager GetDocumentPrintTemplatesManager()
        {
            return new DocumentPrintTemplatesManager(this._signedInUserPrivilege);
        }
        public InvoicePaymentManager GetInvoicePaymentManager()
        {
            return new InvoicePaymentManager(this._signedInUserPrivilege);
        }
        public EmailTemplateManager GetEmailTemplateManager()
        {
            return new EmailTemplateManager(this._signedInUserPrivilege);
        }
    }
}
