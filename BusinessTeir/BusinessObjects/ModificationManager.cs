using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ModificationManager : RootManager
    {
        public ModificationManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ModificationListEnvelope GetListEnvelope(ModificationListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ModificationListHelper();
            }
            return GetModificationRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpModification spModification)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spModification.MoChgdate = DateTime.Now;
                    spModification.MoCrdate = DateTime.Now;

                    /* if (spModification.createSfBrthday != null)
                     {
                         spStaff.SfBrthday = (DateTime)spStaff.createSfBrthday;
                     }
                     if (spStaff.createSfStdate != null)
                     {
                         spStaff.SfStdate = (DateTime)spStaff.createSfStdate;
                     }*/
                    if (spModification.MoDatereq != null)
                    {
                        spModification.MoDatereq = (DateTime)spModification.MoDatereq;
                    }
                   
                    if (spModification.MoAvadate != null)
                    {
                        spModification.MoAvadate = (DateTime)spModification.MoAvadate;
                    }

                    GetModificationRepository().Create(spModification);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpModification spModification)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetModificationRepository().Update(spModification);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpModification Get(int MoRecno)
        {
            SpModification spModification = GetModificationRepository().Get(MoRecno);
            return spModification;
        }

        public void Delete(int MoRecno)
        {
            GetModificationRepository().Delete(MoRecno);
        }
        public List<SpModification> GetAllList() 
        {
            return GetModificationRepository().GetDropdownList();
        }
        public List<SpSoftwareMaster> LinkedMod()
        {
            return GetModificationRepository().LinkedModList();
        }
    }
}
