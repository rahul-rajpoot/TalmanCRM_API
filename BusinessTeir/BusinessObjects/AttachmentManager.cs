using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Net.Mail;

namespace BusinessTeir.BusinessObjects
{
    public class AttachmentManager : RootManager
    {
        public AttachmentManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public AttachmentListEnvelope GetListEnvelope(AttachmentListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new AttachmentListHelper();
            }
            return GetAttachmentRepository().GetListEnvelope(listHelper);
        }
        public FilterAttachmentListEnvelope GetFilterListEnvelope(AttachmentListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new AttachmentListHelper();
            }
            return GetAttachmentRepository().GetFilteredListEnvelope(listHelper);
        }
        public void Create(SpAttachment spAttachment)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetAttachmentRepository().Create(spAttachment);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpAttachment spAttachment)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetAttachmentRepository().Update(spAttachment);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpAttachment Get(int AtRecno)
        {
            SpAttachment spAttachment = GetAttachmentRepository().Get(AtRecno);          
            return spAttachment;
        }
    }
}
