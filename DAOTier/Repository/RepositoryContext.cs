using DAOTier.Repository;
using EntityModel.Models;
using System;

namespace DAOTeir.Repository
{
    public class RepositoryContext
    {
        protected readonly localdbContext _ctx;

        public RepositoryContext()
        {
            this._ctx = new localdbContext();
        }
        public LoginRepository GetLoginRepository()
        {
            return new LoginRepository(this._ctx);
        }
        public SupportRequestsRepository GetSupportRequestsRepository()
        {
            return new SupportRequestsRepository(this._ctx);
        }

        public StagingSupportEmailRepository GetStagingSupportEmailRepository() { 
        
        return new StagingSupportEmailRepository(this._ctx);
        }

        public StagingSupportEmailAttachmentRepository GetStagingSupportEmailAttachmentRepository()
        {

            return new StagingSupportEmailAttachmentRepository(this._ctx);
        }

        public ContactRepository GetContactRepository()
        {
            return new ContactRepository(this._ctx);
        }
        public ClientReleaseRepository GetClientReleaseRepository()
        {
            return new ClientReleaseRepository(this._ctx);
        }
        public SrbudgetHourRepository GetSrbudgetHourRepository()
        {
            return new SrbudgetHourRepository(this._ctx);
        }
        public UserRepository GetUserRepository()
        {
            return new UserRepository(this._ctx);
        }
        public SystemRepository GetSystemRepository()
        {
            return new SystemRepository(this._ctx);
        }
        public StaffRepository GetStaffRepository()
        {
            return new StaffRepository(this._ctx);
        }
        public ClientRepository GetClientRepository()
        {
            return new ClientRepository(this._ctx);
        }

        public ApplicationRepository GetApplicationRepository()
        {
            return new ApplicationRepository(this._ctx);
        }
        public ProjectRepository GetProjectRepository()
        {
            return new ProjectRepository(this._ctx);
        }
        public MajorReleaseRepository GetMajorReleaseRepository()
        {
            return new MajorReleaseRepository(this._ctx);
        }
        public SoftwareMasterRepository GetSoftwareMasterRepository()
        {
            return new SoftwareMasterRepository(this._ctx);
        }
        public AttachmentRepository GetAttachmentRepository()
        {
            return new AttachmentRepository(this._ctx);
        }
        public SpTimesheetRepository GetSpTimesheetRepository() 
        { 
            return new SpTimesheetRepository(this._ctx);
        }
        public ClientVisitRepository GetClientVisitRepository()
        {
            return new ClientVisitRepository(this._ctx);
        }
        public ModificationRepository GetModificationRepository()
        {
            return new ModificationRepository(this._ctx);
        }
        public ContractRepository GetContractRepository()
        {
            return new ContractRepository(this._ctx);
        }
        public InvoiceRepository GetInvoiceRepository()
        {
            return new InvoiceRepository(this._ctx);
        }
        public QuotationRepository GetQuotationRepository()
        {
            return new QuotationRepository(this._ctx);
        }
        public SpClientSystemRepository GetSpClientSystemRepository()
        {
            return new SpClientSystemRepository(this._ctx);
        }
        public ModSrLinkRepository GetModSrLinkRepository()
        {
            return new ModSrLinkRepository(this._ctx);
        }
        public SystemCodeRepository GetSystemCodeRepository()
        {
            return new SystemCodeRepository(this._ctx);
        }
        public ReleaseSoftwareRepository GetReleaseSoftwareRepository()
        {
            return new ReleaseSoftwareRepository(this._ctx);
        }
        public QuoteAuditLogRepository GetQuoteAuditLogRepository()
        {
            return new QuoteAuditLogRepository(this._ctx);
        }
        public EmailqueueRepository GetEmailqueueRepository()
        {
            return new EmailqueueRepository(this._ctx);
        }
        public ItemRepository GetItemRepository()
        {
            return new ItemRepository(this._ctx);
        }
        public ModStatusHistoryRepository GetModStatusHistoryRepository()
        {
            return new ModStatusHistoryRepository(this._ctx);
        }
        public AspUserRepository GetAspUserRepository()
        {
            return new AspUserRepository(this._ctx);
        }
        public SettingRepository GetSettingRepository()
        {
            return new SettingRepository(this._ctx);
        }
        public InvoiceItemRepository GetInvoiceItemRepository()
        {
            return new InvoiceItemRepository(this._ctx);
        }
        public CpiIncreementRepository GetCpiIncreementRepository()
        {
            return new CpiIncreementRepository(this._ctx);
        }
        public DocumentfileRepository GetDocumentfileRepository()
        {
            return new DocumentfileRepository(this._ctx);
        }
        public ClientContractAuditLogRepository GetClientContractAuditLogRepository()
        {
            return new ClientContractAuditLogRepository(this._ctx);
        }
        public PaymentRepository GetPaymentRepository()
        {
            return new PaymentRepository(this._ctx);
        }
        public SpSrstatusHistoryRepository GetSpSrstatusHistoryRepository()
        {
            return new SpSrstatusHistoryRepository(this._ctx);
        }
        public DocumentPrintTemplatesRepository GetDocumentPrintTemplatesRepository()
        {
            return new DocumentPrintTemplatesRepository(this._ctx);
        }
        public InvoicePaymentRepository GetInvoicePaymentRepository()
        {
            return new InvoicePaymentRepository(this._ctx);
        }

        public InvoiceServiceRepository GetInvoiceServiceRepository()
        {
            return new InvoiceServiceRepository(this._ctx);
        }
        public LoginRoleRepository GetLoginRoleRepository()
        {
            return new LoginRoleRepository(this._ctx);
        }

        public EmailTemplateRepository GetEmailTemplateRepository()
        {
            return new EmailTemplateRepository(this._ctx);
        }
    }
}
