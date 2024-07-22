using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ModSrLinkManager : RootManager
    {
        public ModSrLinkManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ModSrLinkListEnvelope GetListEnvelope(ModSrLinkListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ModSrLinkListHelper();
            }
            return GetModSrLinkRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpModSrLink spModSrLink)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetModSrLinkRepository().Create(spModSrLink);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating ModSrlink it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpModSrLink spModSrLink)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetModSrLinkRepository().Update(spModSrLink);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update ModSrlink it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpModSrLink Get(int Id)
        {

            SpModSrLink spModSrLink = this._ctx.SpModSrLinks.FirstOrDefault(x => x.MsRecno == Id);

            return spModSrLink;
        }
        public void Delete(SpModSrLink  spModSrLink)
        {
            /*using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetModSrLinkRepository().Delete(spModSrLink);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Delete User it's dependents in DB: " + e.StackTrace);
                }
            }*/
        }
    }
}
