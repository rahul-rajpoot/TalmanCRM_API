using BusinessTeir.Framework.Utils;
using DAOTeir.ListHelpers;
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
                    spClient.CuNo = "-";
                   var client= GetClientRepository().Create(spClient);
                    spClient.CuNo= client.CuRecno.ToString();
                    GetClientRepository().Update(client);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Client  it's dependents in DB: " + e.StackTrace);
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
                    throw new Exception("Problem while Update Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public void UpdateClientForCpi(SpClient spClient)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpClient spUpdateClient =GetClientRepository().Get(spClient.CuNo);
                    spUpdateClient.CpiIncrement = spClient.CpiIncrement;
                    GetClientRepository().Update(spUpdateClient);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Delete(int cuRecno)
        {
            GetClientRepository().Delete(cuRecno);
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
        public List<SpClient> GetDetailByCtCuRecno(int cuRecno)
        {
            return GetClientRepository().GetDetailByCtCuRecno(cuRecno);
        }
        public ClientReleaseListEnvelope ClientListByReleaseNo(ClientReleaseListHelper listHelper)
        {
            return GetClientRepository().ClientListByReleaseNo(listHelper);
        }
        public ClientListEnvelope GetListEnvelopeClient(ClientListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientListHelper();
            }
            return GetClientRepository().GetListEnvelopeClient(listHelper);
        }
        public List<SpClient> getAllClient()
        {
            return GetClientRepository().getAllClient();
        }
        public ClientListEnvelope FullList(ClientListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientListHelper();
            }
            return GetClientRepository().FullList(listHelper);
        }
    }
}
