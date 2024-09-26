using Business.Facade;
using BusinessTeir.ExportImport.Export.ReleaseManagemnet;
using BusinessTeir.Framework.Utils;
using DAOTeir.ListHelpers;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System;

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
                    spModification.MoDatein = DateTime.Now;
                    spModification.MoStatus = "LOGGED    ";
                    spModification.MoLogsfrn = this._signedInUserPrivilege.recno;
                    if (spModification.MoDatereq != null)
                    {
                        spModification.MoDatereq = (DateTime)spModification.MoDatereq;
                    }
                    spModification.MoNo = "-";
                    var modification = GetModificationRepository().Create(spModification);
                    spModification.MoNo = modification.MoRecno.ToString();

                    GetModificationRepository().Update(modification);
                    SpModSrLink spModSrLink = new SpModSrLink();
                    spModSrLink.MsMono = modification.MoNo;
                    spModSrLink.MsSrno = modification.srNo;
                    spModSrLink.MsCrdate = DateTime.Now;
                    spModSrLink.MsChgdate = DateTime.Now;
                    spModSrLink.MsCrsfrn = this._signedInUserPrivilege.recno;
                    GetModSrLinkRepository().Create(spModSrLink);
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
        public SpModification GetByMoNo(string MoNo)
        {
            SpModification spModification = GetModificationRepository().GetByMoNo(MoNo);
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
                    if (spModification.isField.Equals("Description"))
                    {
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
                    throw new Exception("Problem while Update Modification it's dependents in DB: " + e.StackTrace);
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
        public ErrorMessageException ChangeStatus(SpModification spModification)
        {
            ErrorMessageException response = new ErrorMessageException();
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpModification modification = GetModificationRepository().GetbyMoRecno(spModification.MoRecno);
                    var oldStatus = modification.MoStatus;
                    if (spModification.ChangeStatus.Equals("APPROVED"))
                    {
                        modification.MoChgdate = DateTime.Now;
                        modification.MoUpsfrn = this._signedInUserPrivilege.recno;
                        if (modification != null)
                        {
                            modification.MoStatus = spModification.ChangeStatus;
                            modification.MoAppdt = DateTime.Now;
                            modification.MoAppsfrn = this._signedInUserPrivilege.recno;
                        }
                    }
                    if (spModification.ChangeStatus.Equals("SCHEDULED"))
                    {
                        if (modification != null)
                        {
                            modification.MoStatus = spModification.ChangeStatus;
                            modification.MoSchdt = DateTime.Now;
                            modification.MoSchsfrn = spModification.MoSchsfrn;
                            modification.MoSeq = spModification.MoSeq;
                            if (spModification.applyIsAssign == true)
                            {
                                modification.MoAppdt = DateTime.Now;
                                modification.MoAppsfrn = this._signedInUserPrivilege.recno;
                                this.addHistory(modification.MoRecno, "APPROVED  ", oldStatus);
                                oldStatus = "APPROVED  ";
                            }
                        }
                    }
                    if (spModification.ChangeStatus.Equals("ASSIGNED"))
                    {
                        if (modification != null)
                        {
                            if (modification.MoSchsfrn == this._signedInUserPrivilege.recno)
                            {
                                modification.MoStatus = spModification.ChangeStatus;
                                modification.MoAssdt = DateTime.Now;
                                modification.MoAsgsfrn = this._signedInUserPrivilege.recno;
                            }
                            else
                            {
                                response.errorMsg = "Only assigned staff can change the status to In Development";
                            }
                        }
                    }
                    if (spModification.ChangeStatus.Equals("VALIDREADY"))
                    {
                        if (modification != null)
                        {
                            if (modification.MoAsgsfrn == this._signedInUserPrivilege.recno)
                            {
                                modification.MoStatus = spModification.ChangeStatus;
                                modification.ValidationReadyDate = DateTime.Now;
                                modification.ValidationReadyBy = this._signedInUserPrivilege.recno;
                            }
                            else
                            {
                                response.errorMsg = "Only assigned staff can change the status to Validation Ready";
                            }
                        }
                    }
                    if (spModification.ChangeStatus.Equals("TESTING"))
                    {
                        if (modification != null)
                        {
                            modification.MoStatus = spModification.ChangeStatus;
                            modification.MoTstdt = DateTime.Now;
                            modification.MoVerstst = spModification.MoVerstst;
                        }
                    }
                    if (spModification.ChangeStatus.Equals("TESTED-OK"))
                    {
                        if (modification != null)
                        {
                            modification.MoStatus = spModification.ChangeStatus;
                            modification.MoTstokdt = DateTime.Now;
                            modification.MoTstsfrn = this._signedInUserPrivilege.recno;
                        }
                    }
                    if (spModification.ChangeStatus.Equals("ASSFORQA"))
                    {
                        if (modification != null)
                        {
                            modification.MoStatus = spModification.ChangeStatus;
                            modification.AssignForQaDate = DateTime.Now;
                            modification.AssignForQaBy = spModification.AssignForQaBy;
                        }
                    }
                    if (spModification.ChangeStatus.Equals("INQA"))
                    {
                        if (modification != null)
                        {
                            if (modification.AssignForQaBy == this._signedInUserPrivilege.recno)
                            {
                                modification.MoStatus = spModification.ChangeStatus;
                                modification.InQaDate = DateTime.Now;
                                modification.InQaBy = this._signedInUserPrivilege.recno;
                            }
                            else
                            {
                                response.errorMsg = "Only assigned QA staff can change the status to In QA";
                            }
                        }
                    }
                    if (spModification.ChangeStatus.Equals("QA-DONE"))
                    {
                        if (modification != null)
                        {
                            if (modification.MoAsgsfrn == this._signedInUserPrivilege.recno)
                            {
                                modification.MoStatus = spModification.ChangeStatus;
                                modification.InQaDate = DateTime.Now;
                                modification.InQaBy = this._signedInUserPrivilege.recno;
                            }
                            else
                            {
                                response.errorMsg = "Only assigned QA staff can change the status to QA OK";
                            }
                        }
                    }
                    if (spModification.ChangeStatus.Equals("CUST TEST"))
                    {
                        if (modification != null)
                        {
                            modification.MoStatus = spModification.ChangeStatus;
                            modification.MoCutstdt = DateTime.Now;
                            modification.MoCutstsf = this._signedInUserPrivilege.recno;
                            modification.MoCutst = spModification.MoCutst;
                        }
                    }
                    if (spModification.ChangeStatus.Equals("CUST TSTOK"))
                    {
                        if (modification != null)
                        {
                            modification.MoStatus = spModification.ChangeStatus;
                            modification.MoCutokdt = DateTime.Now;
                            modification.MoCutoksf = this._signedInUserPrivilege.recno;
                        }
                    }
                    if (spModification.ChangeStatus.Equals("COMPLETED"))
                    {
                        if (modification != null)
                        {
                            modification.MoStatus = spModification.ChangeStatus;
                            modification.MoDatecom = DateTime.Now;
                            modification.MoComsfrn = this._signedInUserPrivilege.recno;
                            modification.MoVerscom = spModification.MoVerscom == null ? " " : spModification.MoVerscom;
                            this.lockRealeaseManagement(modification);
                            this.ChangeSRStatus(modification);
                        }
                    }
                    if (spModification.ChangeStatus.Equals("CANCELLED"))
                    {
                        if (modification != null)
                        {
                            modification.MoStatus = spModification.ChangeStatus;
                        }
                    }
                    GetModificationRepository().Update(modification);
                    this.addHistory(modification.MoRecno, spModification.ChangeStatus, oldStatus);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Modification Status it's dependents in DB: " + e.StackTrace);
                }
                return response;
            }
        }
        public SpModStatusHistory addHistory(int MoRecno, string ChangeStatus, string MoStatus)
        {
            SpModStatusHistory modStatusHistory = new SpModStatusHistory();
            modStatusHistory.ShRecno = 0;
            modStatusHistory.ShAsgsfrn = this._signedInUserPrivilege.recno;
            modStatusHistory.ShCrdate = DateTime.Now;
            modStatusHistory.ShMorecno = MoRecno;
            modStatusHistory.ShOldstat = MoStatus;
            modStatusHistory.ShNewstat = ChangeStatus;
            if (ChangeStatus.Equals("SCHEDULED "))
            {
                modStatusHistory.ShNewstat = "ASSIGNED  ";
            }
            modStatusHistory.ShUpdate = DateTime.Now;
            modStatusHistory.ShChgdate = DateTime.Now;
            modStatusHistory.ShDate = DateTime.Now;
            modStatusHistory.ShUpsfrn = this._signedInUserPrivilege.recno;
            GetModStatusHistoryRepository().Create(modStatusHistory);
            return modStatusHistory;
        }
        public ModificationListEnvelope GetAllDropdownList()
        {
            return GetModificationRepository().GetAllDropdownList();
        }
        public void lockRealeaseManagement(SpModification modification)
        {
            /*SpMajorRelease majorRelease = GetMajorReleaseRepository().Get(modification.MoMrrecno);
            if (majorRelease != null) 
            {
                majorRelease. 
            }*/

        }
        public string GetTestingVersion(int Recno)
        {
            string testingVersion = null;
            SpModification spModification = GetModificationRepository().GetbyMoRecno(Recno);
            if (spModification != null)
            {
                SpSoftwareMaster spSoftwareMaster = GetSoftwareMasterRepository().Get(spModification.MoSmrecno);
                if (spSoftwareMaster != null)
                {
                    var version = double.Parse(spSoftwareMaster.SmVersno);
                    version = ((double)version) + 0.01;
                    testingVersion = version.ToString();
                }
            }
            return testingVersion;
        }
        public void ChangeSRStatus(SpModification modification)
        {
            List<SpModSrLink> ModLink = GetModSrLinkRepository().GetListByMoNo(modification.MoNo);
            if (ModLink == null && ModLink.Count == 0) return;
            var msSrNos = ModLink.Select(r => r.MsSrno).ToList();

            foreach (var srNo in msSrNos)
            {
                GetSupportRequestsRepository().UpdateModCompleteStatus(srNo);
            }
        }
        public EditAndUpdateDataObject GetEditAndUpdateData(int moRecNo)
        {
            SpModification spModifications = GetModificationRepository().GetbyMoRecno(moRecNo);
            MajorReleaseListHelper majorReleaseListHelper = new MajorReleaseListHelper
            {
                MrRecno = (spModifications != null && spModifications.MoMrrecno != null) ? Convert.ToInt16(spModifications.MoMrrecno.ToString().Trim()) : 0,
            };
            EditAndUpdateDataObject editAndUpdateDataObject = new EditAndUpdateDataObject();
            editAndUpdateDataObject.spMajorReleaseList = GetMajorReleaseRepository().FullList(majorReleaseListHelper).results;
            editAndUpdateDataObject.spSoftwareMasterList = GetModificationRepository().GetSPSoftwareMasterByRecNo(spModifications.MoSmrecno != null ? Convert.ToInt16(spModifications.MoSmrecno.ToString().Trim()) : 0);
            editAndUpdateDataObject.spSupportRequestList = GetSupportRequestsRepository().GetListbySrRecno(spModifications.MoSmrecno != null ? Convert.ToInt16(spModifications.MoSmrecno.ToString().Trim()) : 0);
            return editAndUpdateDataObject;
        }
    }
}
