using DAOTeir.Repository;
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
        public SiteRepository GetSiteRepository()
        {
            return new SiteRepository(this._ctx);
        }
        public InvoiceRepository GetInvoiceRepository()
        {
            return new InvoiceRepository(this._ctx);
        }
        public InvoiceItemRepository GetInvoiceItemRepository()
        {
            return new InvoiceItemRepository(this._ctx);
        }
        public InvoicePaymentRepository GetInvoicePaymentRepository()
        {
            return new InvoicePaymentRepository(this._ctx);
        }
        public ItemRepository GetItemRepository()
        {
            return new ItemRepository(this._ctx);
        }
        public PaymentRepository GetPaymentRepository()
        {
            return new PaymentRepository(this._ctx);
        }
        public OnlineBookingRepository GetOnlineBookingRepository()
        {
            return new OnlineBookingRepository(this._ctx);
        }
        public SettingRepository GetSettingRepository()
        {
            return new SettingRepository(this._ctx);
        }
        public SiteChangeLogRepository GetSiteChangeLogRepository()
        {
            return new SiteChangeLogRepository(this._ctx);
        }
        public SiteContactDetailRepository GetSiteContactDetailRepository()
        {
            return new SiteContactDetailRepository(this._ctx);
        }
        public SupportIssueActivityRepository GetSupportIssueActivityRepository()
        {
            return new SupportIssueActivityRepository(this._ctx);
        }
        public SupportIssueRepository GetSupportIssueRepository()
        {
            return new SupportIssueRepository(this._ctx);
        }
        public SmsSummaryRepository GetSmsSummaryRepository()
        {
            return new SmsSummaryRepository(this._ctx);
        }
        public StateRepository GetStateRepository()
        {
            return new StateRepository(this._ctx);
        }
        public EmailtemplateRepository GetEmailtemplateRepository()
        {
            return new EmailtemplateRepository(this._ctx);
        }
    }
}
