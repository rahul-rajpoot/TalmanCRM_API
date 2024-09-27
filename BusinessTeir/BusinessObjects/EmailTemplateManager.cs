using Business.Facade;
using BusinessTeir.ExportImport.Export.Client;
using BusinessTeir.Framework.Utils;
using DAOTeir.ListHelpers;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using static iTextSharp.text.pdf.AcroFields;
using static System.Net.Mime.MediaTypeNames;

namespace BusinessTeir.BusinessObjects
{
    public class EmailTemplateManager : RootManager
    {
        protected BusinessContext _btx;
        public EmailTemplateManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
            _btx = new BusinessContext(this._signedInUserPrivilege);
        }
        public EmailTemplateListEnvelope GetListEnvelope(EmailTemplateListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new EmailTemplateListHelper();
            }
            return GetEmailTemplateRepository().GetListEnvelope(listHelper);
        }
        public void Create(Emailtemplate emailtemplate)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    emailtemplate.IsEnable = true;
                    GetEmailTemplateRepository().Create(emailtemplate);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Visit it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public Emailtemplate Get(int Id)
        {
            Emailtemplate emailtemplate = GetEmailTemplateRepository().Get(Id);
            /*if (!String.IsNullOrEmpty(spClient.CuType))
            {
                spClient.CuType = spClient.CuType.Trim();
            }
            if (String.IsNullOrEmpty(spClient.CuType))
            {
                spClient.CuType = null;
            }
            if (!String.IsNullOrEmpty(spClient.CuIndstry))
            {
                spClient.CuIndstry = spClient.CuIndstry.Trim();
            }
            if (String.IsNullOrEmpty(spClient.CuIndstry))
            {
                spClient.CuIndstry = null;
            }*/
            return emailtemplate;
        }
        public void Update(Emailtemplate emailtemplate)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {



                    GetEmailTemplateRepository().Update(emailtemplate);
                    transaction.Commit();
                  
                    }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public void Delete(int id)
        {
            GetEmailTemplateRepository().Delete(id);
        }

        public void onMarkEnableEmailTemplate(int Id)
        {
            GetEmailTemplateRepository().onMarkEnableEmailTemplate(Id);
        }
        public void onMarkDisabledEmailTemplate(int Id)
        {
            GetEmailTemplateRepository().onMarkDisabledEmailTemplate(Id);
        }
        public void onMarkDefaultEmailTemplate(int Id)
        {
            GetEmailTemplateRepository().onMarkDefaultEmailTemplate(Id);
        }

    }
}
