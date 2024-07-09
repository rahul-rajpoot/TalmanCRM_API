using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ClientManager : RootManager
    {
        public ClientManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ClientListEnvelope GetListEnvelope(ClientListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientListHelper();
            }
            return GetClientRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpClient spClient)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetClientRepository().Create(spClient);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Support Requests it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpClient spClient)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetClientRepository().Update(spClient);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Support Requests it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpClient Get(string cuNo)
        {
            SpClient spClient = GetClientRepository().Get(cuNo);          
            return spClient;
        }
        public ClientListEnvelope GetDropdownList()
        {
            return GetClientRepository().GetDropdownList();
        }
    }
}
