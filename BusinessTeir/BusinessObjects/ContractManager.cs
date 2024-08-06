using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ContractManager : RootManager
    {
        public ContractManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ContractListEnvelope GetListEnvelope(ContractListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ContractListHelper();
            }
            return GetContractRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpContract spContract)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spContract.CoActflg = true;
                    GetContractRepository().Create(spContract);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Visit it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpContract spContract)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetContractRepository().Update(spContract);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public List<SpContract> GetDetailByCoCuRecno(int coCurecno)
        {
            return GetContractRepository().GetDetailByCoCuRecno(coCurecno);
        }
        public void addNewDbCount(SpContract spContract)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                   var contract = GetContractRepository().Get(spContract.CoRecno);
                    contract.NewAdditionalDbFee=spContract.NewAdditionalDbFee;
                    contract.NewLicnDbCount=spContract.NewLicnDbCount;
                    GetContractRepository().Update(contract);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Visit it's dependents in DB: " + e.StackTrace);
                }
            }
        }
    }
}
