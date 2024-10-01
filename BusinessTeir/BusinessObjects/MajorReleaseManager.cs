using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class MajorReleaseManager : RootManager
    {
        public MajorReleaseManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public MajorReleaseListEnvelope GetListEnvelope(MajorReleaseListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new MajorReleaseListHelper();
            }
            return GetMajorReleaseRepository().GetListEnvelope(listHelper);
        }
        public ErrorMessageException Create(SpMajorRelease spMajorRelease)
        {
            ErrorMessageException responce = new ErrorMessageException();
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpMajorRelease majorrelease = GetMajorReleaseRepository().GetRealNo(spMajorRelease.MrRelno);
                    if (majorrelease != null) 
                    {
                        responce.errorMsg = "Release No :- "+ majorrelease.MrRelno+ " already exists.";
                        return responce;
                    }
                    spMajorRelease.MrCrdate = DateTime.Now;
                    spMajorRelease.Status = 1;
                    spMajorRelease.MrCrlogin = this._signedInUserPrivilege.loginId;
                    GetMajorReleaseRepository().Create(spMajorRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Major Release it's dependents in DB: " + e.StackTrace);
                }
            }
            return responce;
        }
        public void Update(SpMajorRelease spMajorRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spMajorRelease.MrUpdate=DateTime.Now;
                    spMajorRelease.MrChgdate = DateTime.Now;
                    if (spMajorRelease.MrCrlogin==null)
                    {
                        spMajorRelease.MrCrlogin = this._signedInUserPrivilege.loginId;
                    }
                    spMajorRelease.MrUplogin = "  ";
                    if (spMajorRelease.createMrCrdate!=null) 
                    {
                        spMajorRelease.MrCrdate = (DateTime)spMajorRelease.createMrCrdate;
                    }
                    GetMajorReleaseRepository().Update(spMajorRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while update Major Release it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpMajorRelease Get(int MrRecno)
        {
            SpMajorRelease spMajorRelease = GetMajorReleaseRepository().Get(MrRecno);
            return spMajorRelease;
        }
        public void Delete(int mrRecno)
        {
            GetMajorReleaseRepository().Delete(mrRecno);
        }
        public bool SaveTinFile(byte[] fileName, int recNo)
        {
           return GetMajorReleaseRepository().SaveTinFile(fileName, recNo);
        }
        public SpMajorRelease GetTinFile(int recNo)
        {
            return GetMajorReleaseRepository().GetTinFile(recNo);
        }
        public MajorReleaseListEnvelope GetDropdownList()
        {
            return GetMajorReleaseRepository().GetDropdownListNo();
        }

        public List<SpMajorRelease> GetList()
        {
            List<SpMajorRelease> list = GetMajorReleaseRepository().GetList();
            foreach (SpMajorRelease spMajorRelease in list)
            {
                SpReleaseSoftware  spReleaseSoftware = this._ctx.SpReleaseSoftwares.Where(x => x.RsMrrecno.Equals(spMajorRelease.MrRecno)).FirstOrDefault();
                if (spReleaseSoftware != null)
                {
                    spMajorRelease.RsVersno = spReleaseSoftware.RsVersno;
                }
            }
            return list;
        }
        public void changeStatusSheduled(int mrRecno)
        {
            GetMajorReleaseRepository().changeStatusSheduled(mrRecno);
        }
        public void changeStatusCancelled(int mrRecno)
        {
            GetMajorReleaseRepository().changeStatusCancelled(mrRecno);
        }
        public void changeStatusReleased(int mrRecno)
        {
            GetMajorReleaseRepository().changeStatusReleased(mrRecno);
        }
        public MajorReleaseListEnvelope FullList(MajorReleaseListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new MajorReleaseListHelper();
            }
            return GetMajorReleaseRepository().FullList(listHelper);
        }
    }    
}
