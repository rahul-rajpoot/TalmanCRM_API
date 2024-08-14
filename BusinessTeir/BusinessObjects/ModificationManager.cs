using Business.Facade;
using BusinessTeir.ExportImport.Export.ReleaseManagemnet;
using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ModificationManager : RootManager
    {
        protected BusinessContext _btx;
        public ModificationManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
            _btx = new BusinessContext(this._signedInUserPrivilege);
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
                    spModification.MoStatus = "LOGGED";
                    if (spModification.MoDatereq != null)
                    {
                        spModification.MoDatereq = (DateTime)spModification.MoDatereq;
                    }
                    spModification.MoNo = "-";
                    var modification= GetModificationRepository().Create(spModification);
                    spModification.MoNo= modification.MoRecno.ToString();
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
                    spModification.MoUpdate = DateTime.Now;
                   
                    if (spModification.createmoCrdate != null)
                    {
                        spModification.MoCrdate = (DateTime)spModification.createmoCrdate;
                    }
                    if (spModification.createmoDatein != null)
                    {
                        spModification.MoDatein = (DateTime)spModification.createmoDatein;
                    }
                    if (spModification.createmoDatecom != null)
                    {
                        spModification.MoDatecom = (DateTime)spModification.createmoDatecom;
                    }
                    if (spModification.createmoSchdt != null)
                    {
                        spModification.MoSchdt = (DateTime)spModification.createmoSchdt;
                    }
                    if (spModification.createmoAppdt != null)
                    {
                        spModification.MoAppdt = (DateTime)spModification.createmoAppdt;
                    }
                    if (spModification.createmoAssdt != null)
                    {
                        spModification.MoAssdt = (DateTime)spModification.createmoAssdt;
                    }
                    if (spModification.createmoTstdt != null)
                    {
                        spModification.MoTstdt = (DateTime)spModification.createmoTstdt;
                    }
                    if (spModification.createmoQadt != null)
                    {
                        spModification.MoQadt = (DateTime)spModification.createmoQadt;
                    }
                    if (spModification.createmoCutstdt != null)
                    {
                        spModification.MoCutstdt = (DateTime)spModification.createmoCutstdt;
                    }
                    if (spModification.createmoTstokdt != null)
                    {
                        spModification.MoTstokdt = (DateTime)spModification.createmoTstokdt;
                    }
                    if (spModification.createmoAvadate != null)
                    {
                        spModification.MoAvadate = (DateTime)spModification.createmoAvadate;
                    }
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
        public SpModification saveDescription(SpModification spModification)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpModification modification = GetModificationRepository().GetbyMoRecno(spModification.MoRecno);
                    if (spModification.isField.Equals("Description")){
                        if (modification != null)
                        {
                            modification.MoChgbussrules = spModification.MoChgbussrules; 
                        }

                    }
                    if (spModification.isField.Equals("Usersetting"))
                    {
                        if (modification != null)
                        {
                            modification.MoUsertblset = spModification.MoUsertblset;
                        }

                    }
                    if (spModification.isField.Equals("Reportchanges"))
                    {
                        if (modification != null)
                        {
                            modification.MoRepchg = spModification.MoRepchg;
                        }

                    }
                    if (spModification.isField.Equals("Databasechange"))
                    {
                        if (modification != null)
                        {
                            modification.MoDatabasechg = spModification.MoDatabasechg;
                        }

                    }
                    if (spModification.isField.Equals("Newrequirements"))
                    {
                        if (modification != null)
                        {
                            modification.MoNewreq = spModification.MoNewreq;
                        }

                    }
                    if (spModification.isField.Equals("Globalchange"))
                    {
                        if (modification != null)
                        {
                            modification.MoGlobalchg = spModification.MoGlobalchg;
                        }

                    }
                    if (spModification.isField.Equals("Programname"))
                    {
                        if (modification != null)
                        {
                            modification.MoPrgname = spModification.MoPrgname;
                        }

                    }
                    if (spModification.isField.Equals("Testingrequirements"))
                    {
                        if (modification != null)
                        {
                            modification.MoTestreq = spModification.MoTestreq;
                        }

                    }
                    if (spModification.isField.Equals("Reproduceissue"))
                    {
                        if (modification != null)
                        {
                            modification.MoRepissue = spModification.MoRepissue;
                        }

                    }
                    if (spModification.isField.Equals("Expectedbehaviour"))
                    {
                        if (modification != null)
                        {
                            modification.MoExpbehv = spModification.MoExpbehv;
                        }

                    }
                    if (spModification.isField.Equals("Otherinformation"))
                    {
                        if (modification != null)
                        {
                            modification.MoOtherinfo = spModification.MoOtherinfo;
                        }

                    }
                    if (spModification.isField.Equals("Workinvolved"))
                    {
                        if (modification != null)
                        {
                            modification.MoScopewrk = spModification.MoScopewrk;
                        }

                    }

                    GetModificationRepository().Update(modification);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Support Requests it's dependents in DB: " + e.StackTrace);
                }
                return spModification;
            }
        }
        public ModificationListEnvelope ModificationListByProgram(ModificationListHelper listHelper)
        {
            return GetModificationRepository().ModificationListByProgram(listHelper);
        }
        public void releaseMgmtEditMod(SpModification spModification)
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
                    throw new Exception("Problem while Update Modification Via Release Management it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public ErrorMessageException PrintReleaseNotes(ModificationListHelper listHelper)
        {
            int id = listHelper.MoMrrecno;
            ErrorMessageException response = new ErrorMessageException();

            ModificationListEnvelope spModifications = GetModificationRepository().ModificationListByReleaseNo(listHelper);
            SpMajorRelease majorReleases = GetMajorReleaseRepository().Get(id);

            response.body = new ReleaseNotesPrint(this._btx, this._ctx, this._signedInUserPrivilege).PrintReleaseNotes(spModifications, majorReleases);

            response.success = true;
            return response;
        }
    }
}
