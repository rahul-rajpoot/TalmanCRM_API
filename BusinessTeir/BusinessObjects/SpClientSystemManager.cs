using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SpClientSystemManager : RootManager
    {
        public SpClientSystemManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SpClientSystemListEnvelope GetListEnvelope(SpClientSystemListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SpClientSystemListHelper();
            }
            return GetSpClientSystemRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpClientSystem spClientSystem)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSpClientSystemRepository().Create(spClientSystem);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating ClientSystem it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpClientSystem spClientSystem)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSpClientSystemRepository().Update(spClientSystem);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update ClientSystem it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpClientSystem Get(int CsRecno)
        {
            SpClientSystem spClientSystem = GetSpClientSystemRepository().Get(CsRecno);          
            return spClientSystem;
        }
        public List<SpClientSystem> GetListBySrNo(int srNo)
        {
           List<SpClientSystem> spClientSystemList = GetSpClientSystemRepository().GetListBySrNo(srNo);
            foreach(var spClientSystem in spClientSystemList)
            {
                if (spClientSystem.CsRecno!= null)
                {

                }
            }
            return spClientSystemList;
        }
        public void CreateClientSystem(int CuRecno, string utCode)
        {
           
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpClientSystem spClientSystem = new SpClientSystem();
                    spClientSystem.CsRecno = 0;
                    spClientSystem.CsSystype = utCode;
                    spClientSystem.CsCurecno = CuRecno;
                    GetSpClientSystemRepository().Create(spClientSystem);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating ClientSystem it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Delete(int Recno)
        {
            GetSpClientSystemRepository().Delete(Recno);
        }
    }
}
