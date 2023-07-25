using BusinessTeir.Framework.Utils;
using DAOTeir.ListEnvelopes;
using DAOTeir.ListHelpers;
using Edi.DataAccessLayer;
using EntityModel.Models;
using NodaTime;

namespace BusinessTeir.BusinessObjects
{
    public class EmailtemplateManager : RootManager
    {
        public EmailtemplateManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public EmailtemplateGridListEnvelope GetGridListEnvelope(EmailtemplateListHelper listHelper)
        {
            return GetEmailtemplateRepository().GetGridListEnvelope(listHelper);
        }

        public void Create(Emailtemplate emailtemplate)
        {
            emailtemplate.CreatedDate = LocalDateTime.FromDateTime(DateTime.Now);
            emailtemplate.CreatedBy = this._signedInUserPrivilege.name;
            GetEmailtemplateRepository().Create(emailtemplate);
        }

        public void Update(Emailtemplate emailtemplate)
        {
            emailtemplate.CreatedDate = LocalDateTime.FromDateTime(emailtemplate.formattedCreatedDate);
            emailtemplate.LastUpdated = LocalDateTime.FromDateTime(DateTime.Now);
            emailtemplate.LastUpdatedBy = this._signedInUserPrivilege.name;
            GetEmailtemplateRepository().Update(emailtemplate);
        }

        public Emailtemplate GetEmailTemplateById(long Id)
        {
            return GetEmailtemplateRepository().Get(Id);
        }

        public List<EmailtemplateVariable> GetEmailtemplateVariableByType(string type)
        {
            return GetEmailtemplateRepository().GetEmailtemplateVariableByType(type);
        }
        public List<Emailtemplate> GetActiveEmailTemplateList(string type)
        {
            return GetEmailtemplateRepository().GetActiveEmailTemplateList(type);
        }

        public Emailqueue GetQuoteEmailWithDefaultValue(long id, string invoicenumber)
        {
            Invoice invoice = GetInvoiceRepository().Get(invoicenumber);
            if (invoice == null) return null;

            List<EmailtemplateVariable> templateVariableList = GetEmailtemplateRepository().GetEmailtemplateVariableByType("Invoice");

            Site site = GetSiteRepository().Get(invoice.SiteId);
            Emailtemplate emailtemplate = GetEmailtemplateRepository().Get(id);

            byte[] fileContent = new InvoiceReport(this._ctx).ExecuteInvoicePdf(invoicenumber);

            List<EmailqueueAttachment> attachmentList = new List<EmailqueueAttachment>();
            EmailqueueAttachment emailqueueAttachment = new EmailqueueAttachment
            {
                EmailqueueId = 0,
                AttachmentName = string.Format("QuoteOrder_{0}.pdf", invoice.Invoicenumber),
                AttachmentContent = fileContent,
                IsDeleted = false,
            };
            attachmentList.Add(emailqueueAttachment);

            Emailqueue emailqueue = new Emailqueue
            {
                FromEmail = "test@gmail.com",
                FromName = this._signedInUserPrivilege.name,
                ToEmail = !string.IsNullOrEmpty(invoice.BillEmail) ? invoice.BillEmail : site.BillEmail,
                ReplyTo = "test@gmail.com",
                CcEmail = emailtemplate.CcEmail,
                BccEmail = emailtemplate.BccEmail,
                Subject = emailtemplate.Subject,
                Body = emailtemplate.Content,
                TemplateType = emailtemplate.TemplateType,
                TemplateId = emailtemplate.Id,
                IsHtmlContent = 1,
                AttachmentList = attachmentList
            };

            Dictionary<string, object> paramsDict = new Dictionary<string, object>();
            paramsDict.Add("site", string.IsNullOrEmpty(site.Company) ? "" : site.Company);
            //paramsDict.Add("purchageorderno", string.IsNullOrEmpty(invoice.PurchageOrderNo) ? "" : invoice.PurchageOrderNo);

            //emailqueue.Body = Template.Parse(emailqueue.Body).Render(Hash.FromDictionary(paramsDict));

            foreach (EmailtemplateVariable variable in templateVariableList)
            {
                string value = !string.IsNullOrEmpty(variable.DefaultValue) ? variable.DefaultValue : paramsDict[variable.Name].ToString();
                emailqueue.Body = emailqueue.Body.Replace("<span class=\"ql-placeholder-content\" data-id=\"" + variable.Name + "\" data-label=\"" + variable.Name + "\" spellcheck=\"false\">﻿<span contenteditable=\"false\">{" + variable.Name + "}</span>﻿</span>", value);
            }
            return emailqueue;
        }

        public void SaveEmailQueque(Emailqueue emailqueue)
        {
            emailqueue.Status = 1;
            emailqueue.QueueTime = LocalDateTime.FromDateTime(DateTime.Now);
            emailqueue.CreatedBy = this._signedInUserPrivilege.name;
            GetEmailtemplateRepository().SaveEmailQuequeWithAttachment(emailqueue);
        }
    }
}


