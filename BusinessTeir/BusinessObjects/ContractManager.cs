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
        //public void Create(SpContract spContact)
        //{
        //    using (var transaction = this._ctx.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            spContact.CtCrlogin = this._signedInUserPrivilege.loginId;
        //            spContact.CtCrdate = DateTime.Now;
        //            spContact.CtUpdate = DateTime.Now;
        //            spContact.CtBirthdt = DateTime.Now;
        //            spContact.CtChgdate = DateTime.Now;
        //            spContact.CtCnfrmdt = DateTime.Now;
        //            GetContactRepository().Create(spContact);                    
        //            transaction.Commit();
        //        }
        //        catch (Exception e)
        //        {
        //            transaction.Rollback();
        //            throw new Exception("Problem while creating Contact it's dependents in DB: " + e.StackTrace);
        //        }
        //    }
        //}
        //public void Update(SpContact spContact)
        //{
        //    using (var transaction = this._ctx.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            spContact.CtCrdate = (DateTime)spContact.createCtCrdate;
        //            spContact.CtUpdate = (DateTime)spContact.createCtUpdate;
        //            spContact.CtBirthdt = (DateTime)spContact.createCtBirthdt;
        //            spContact.CtChgdate = (DateTime)spContact.createCtChgdate;
        //            spContact.CtCnfrmdt = (DateTime)spContact.createCtCnfrmdt;
        //            GetContactRepository().Update(spContact);
        //            transaction.Commit();
        //        }
        //        catch (Exception e)
        //        {
        //            transaction.Rollback();
        //            throw new Exception("Problem while Update Contact it's dependents in DB: " + e.StackTrace);
        //        }
        //    }
        //}
        //public SpContact Get(int ctRec)
        //{
        //    SpContact spContact = GetContactRepository().Get(ctRec);          
        //    return spContact;
        //}
        public List<SpContract> GetDetailByCoCuRecno(int coCurecno)
        {
            return GetContractRepository().GetDetailByCoCuRecno(coCurecno);
        }

        //public List<SpContact> GetDropdownList()
        //{
        //    return GetContactRepository().GetDropdownList();
        //}
        //public void Delete(int ctRecno)
        //{
        //    GetContactRepository().Delete(ctRecno);
        //}
    }
}
