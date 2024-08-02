using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class DocumentfileManager : RootManager
    {
        public DocumentfileManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public DocumentfileListEnvelope GetListEnvelope(DocumentfileListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new DocumentfileListHelper();
            }
            return GetDocumentfileRepository().GetListEnvelope(listHelper);
        }
        public DocumentfileListEnvelope GetAllList(DocumentfileListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new DocumentfileListHelper();
            }
            return GetDocumentfileRepository().GetAllList(listHelper);
        }
        public void Create(Documentfile documentfile)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetDocumentfileRepository().Create(documentfile);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Documentfile it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(Documentfile documentfile)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetDocumentfileRepository().Update(documentfile);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Documentfile it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Delete(int Recno)
        {
            GetDocumentfileRepository().Delete(Recno);
        }
        /*public DocumentfileListEnvelope GetDropdownList()
        {
            return GetUserRepository().GetDropdownList();
        }
        public UserListEnvelope GetBudgetTupeList()
        {
            return GetUserRepository().GetBudgetTupeList();
        }*/
        public Documentfile Get(int Recno)
        {
            Documentfile documentfile = GetDocumentfileRepository().Get(Recno);
            return documentfile;
        }

        /* public void Delete(int utRecno)
         {
             throw new NotImplementedException();
         }*/
    }
}
