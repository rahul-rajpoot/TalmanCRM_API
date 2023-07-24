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
        public SiteManager GetSiteManager()
        {
            return new SiteManager(this._signedInUserPrivilege);
        }
        public InvoiceManager GetInvoiceManager()
        {
            return new InvoiceManager(this._signedInUserPrivilege);
        }
        public InvoiceItemManager GetInvoiceItemManager()
        {
            return new InvoiceItemManager(this._signedInUserPrivilege);
        }
        public InvoicePaymentManager GetInvoicePaymentManager()
        {
            return new InvoicePaymentManager(this._signedInUserPrivilege);
        }
        public ItemManager GetItemManager()
        {
            return new ItemManager(this._signedInUserPrivilege);
        }
        public LoginManager GetLoginManager()
        {
            return new LoginManager(this._signedInUserPrivilege);
        }
        public OnlineBookingManager GetOnlineBookingManager()
        {
            return new OnlineBookingManager(this._signedInUserPrivilege);
        }
        public PaymentManager GetPaymentManager()
        {
            return new PaymentManager(this._signedInUserPrivilege);
        }
        public SettingManager GetSettingManager()
        {
            return new SettingManager(this._signedInUserPrivilege);
        }
        public SiteChangeLogManager GetSiteChangeLogManager()
        {
            return new SiteChangeLogManager(this._signedInUserPrivilege);
        }
        public SiteContactDetailManager GetSiteContactDetailManager()
        {
            return new SiteContactDetailManager(this._signedInUserPrivilege);
        }
        public SupportIssueActivityManager GetSupportIssueActivityManager()
        {
            return new SupportIssueActivityManager(this._signedInUserPrivilege);
        }
        public SupportIssueManager GetSupportIssueManager()
        {
            return new SupportIssueManager(this._signedInUserPrivilege);
        }
        public SmsSummaryManager GetSmsSummaryManager()
        {
            return new SmsSummaryManager(this._signedInUserPrivilege);
        }
        public StateManager GetStateManager()
        {
            return new StateManager(this._signedInUserPrivilege);
        }
        public EmailtemplateManager GetEmailtemplateManager()
        {
            return new EmailtemplateManager(this._signedInUserPrivilege);
        }
    }
}
