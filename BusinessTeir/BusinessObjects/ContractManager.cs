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
                    spContract.CoCrdate = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spContract.CoEndate = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spContract.CoSentd = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spContract.CoSentd = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spContract.CoUpdate = Convert.ToDateTime("1900-01-01 00:00:00.000");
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
                    if (spContract.createcoCrdate != null)
                    {
                        spContract.CoCrdate = (DateTime)spContract.createcoCrdate;
                    }
                    if (spContract.createcoEndate != null)
                    {
                        spContract.CoEndate = (DateTime)spContract.createcoEndate;
                    }
                    if (spContract.createcoSentd != null)
                    {
                        spContract.CoSentd = (DateTime)spContract.createcoSentd;
                    }
                    if (spContract.createcoStdate != null)
                    {
                        spContract.CoSentd = (DateTime)spContract.createcoStdate;
                    }
                    if (spContract.createcoUpdate != null)
                    {
                        spContract.CoUpdate = (DateTime)spContract.createcoUpdate;
                    }
                    if (spContract.CoCrlogin == null) { spContract.CoCrlogin = "        "; }

                    if (spContract.CoUplogin == null) { spContract.CoUplogin = "        "; }

                    if (spContract.CoInvtext == null) { spContract.CoInvtext = "        "; }

                    if (spContract.CoRvwmnth == null) { spContract.CoRvwmnth = "        "; }

                    if (spContract.CoCurr == null) { spContract.CoCurr = "        "; }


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

        public void addNewContract(SpContract spContract)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var contract = GetContractRepository().Get(spContract.CoRecno);
                    contract.CoInvfreq = spContract.CoInvfreq;
                    contract.CoInvmnth = spContract.CoInvmnth;
                    contract.CoUserfee = spContract.CoUserfee;
                    contract.CoSupphrs = spContract.CoSupphrs;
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

        public void changeStatusInActive(int coRecno)
        {
            GetContractRepository().changeStatusInActive(coRecno);
        }


    }
}
