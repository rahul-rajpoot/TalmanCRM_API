using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.CodeAnalysis;

namespace BusinessTeir.BusinessObjects
{
    public class ReleaseSoftwareManager : RootManager
    {
        public ReleaseSoftwareManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ReleaseSoftwareListEnvelope GetListEnvelope(ReleaseSoftwareListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ReleaseSoftwareListHelper();
            }
            return GetReleaseSoftwareRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpReleaseSoftware spReleaseSoftware)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetReleaseSoftwareRepository().Create(spReleaseSoftware);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpReleaseSoftware spReleaseSoftware)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {

                try
                {
                  
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpReleaseSoftware Get(int RsRecno)
        {
            SpReleaseSoftware spReleaseSoftware = GetReleaseSoftwareRepository().Get(RsRecno);
            return spReleaseSoftware;
        }

        //public void Delete(int RsRecno)
        //{
        //    GetReleaseSoftwareRepository().Delete(RsRecno);
        //}

    }
}
