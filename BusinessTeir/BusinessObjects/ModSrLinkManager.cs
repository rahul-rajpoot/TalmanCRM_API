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
                    spModSrLink.MsChgdate = DateTime.Now;
                    spModSrLink.MsCrdate = DateTime.Now;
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
            return GetModSrLinkRepository().Get(Id);
        }
        public void Delete(int recno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpModSrLink spModSrLink =GetModSrLinkRepository().Get(recno);
                    if (spModSrLink!=null)
                    {
                        GetModSrLinkRepository().Delete(spModSrLink);
                        transaction.Commit();
                    }
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Delete User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public List<SpModSrLink> GetSRModLinkbySrNo(string srNo)
        {
            List<SpModSrLink> spModSrLinkList = GetModSrLinkRepository().GetListBySrNo(srNo);
            foreach (SpModSrLink spModSrLink in spModSrLinkList)
            {
                if (spModSrLink != null)
                {
                    SpModification spModification = GetModificationRepository().GetByMoNo(spModSrLink.MsMono);
                    if (spModification != null)
                    {
                        spModSrLink.ModName= spModification.MoGendesc;
                        spModSrLink.MoRecno = spModification.MoRecno;
                    }
                    SpStaff spStaff = GetStaffRepository().Get(spModification.MoAsgsfrn);
                    if (spStaff != null)
                    {
                        spModSrLink.assign= spStaff.SfNo;
                    }
                    SpSoftwareMaster spSoftwareMaster = GetSoftwareMasterRepository().Get(spModification.MoSmrecno);
                    if (spSoftwareMaster != null)
                    {
                        spModSrLink.program = spSoftwareMaster.SmInname;
                    }
                }
            }
            return spModSrLinkList;
        }
        public List<SpModSrLink> GetSRModLinkbyMono(string Mono)
        {
            List<SpModSrLink> spModSrLinkList = GetModSrLinkRepository().GetListByMoNo(Mono);
            foreach (SpModSrLink spModSrLink in spModSrLinkList)
            {
                if (spModSrLink != null)
                {
                    SpSupportRequest supportRequest = GetSupportRequestsRepository().Get(spModSrLink.MsSrno);
                    if (supportRequest != null)
                    {
                        spModSrLink.SrDesc = supportRequest.SrGendesc;
                        spModSrLink.SrRecno= supportRequest.SrRecno;
                    }
                    SpStaff spStaff = GetStaffRepository().Get(supportRequest.SrAsgsfrn);
                    if (spStaff != null)
                    {
                        spModSrLink.assign = spStaff.SfNo;
                    }
                }
            }
            return spModSrLinkList;
        }
        public SpModSrLink linkSRToModification(string SrNo, string MoNo)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpModSrLink spModSrLink = new SpModSrLink();
                    spModSrLink.MsMono = MoNo;
                    spModSrLink.MsSrno = SrNo;
                    spModSrLink.MsChgdate = DateTime.Now;
                    spModSrLink.MsCrdate = DateTime.Now;
                    GetModSrLinkRepository().Create(spModSrLink);
                    transaction.Commit();
                    return spModSrLink;
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating ModSrlink it's dependents in DB: " + e.StackTrace);
                }
            }
        }
    }
}
