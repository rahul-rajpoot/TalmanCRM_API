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
                    spModification.MoNo = "-";
                   var modification= GetModificationRepository().Create(spModification);
                    GetModificationRepository().Update(modification);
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
                    spModification.MoChgdate = DateTime.Now;
                    spModification.MoCrdate = DateTime.Now;
                    spModification.MoUpdate = DateTime.Now;
                    spModification.MoAppdt = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spModification.MoAssdt = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spModification.MoAvadate = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spModification.MoCutstdt = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spModification.MoDatecom = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spModification.MoTstdt = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spModification.MoTstokdt = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spModification.MoSchdt = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spModification.MoQadt = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spModification.MoDatein = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    
                    if (spModification.MoBugfix == null)
                    {
                        spModification.MoBugfix = "  ";
                    }
                    if (spModification.MoCrlogin == null)
                    {
                        spModification.MoCrlogin = "  ";
                //        spModification.MoCrlogin = this._signedInUserPrivilege.loginId;
                    }
                    spModification.MoUplogin = "  ";
                    spModification.MoPrgnote = "  ";
                    spModification.MoRelinfo = "  ";
                    spModification.MoStatus = "  ";
                    spModification.MoTstnot = "  ";
                    spModification.MoVerscom = "  ";
                    spModification.MoVerstst = "  ";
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
        public ModificationListEnvelope ModificationListByReleaseNo(ModificationListHelper listHelper)
        {
            return GetModificationRepository().ModificationListByReleaseNo(listHelper);
        }

    }
}
