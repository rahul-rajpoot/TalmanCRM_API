using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.CodeAnalysis;

namespace BusinessTeir.BusinessObjects
{
    public class SoftwareMasterManager : RootManager
    {
        public SoftwareMasterManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SoftwareMasterListEnvelope GetListEnvelope(SoftwareMasterListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SoftwareMasterListHelper();
            }
            return GetSoftwareMasterRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpSoftwareMaster spSoftwareMaster)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    if (spSoftwareMaster.createSmDatefil!=null)
                    {
                        spSoftwareMaster.SmDatefil = (DateTime)spSoftwareMaster.createSmDatefil;
                    }

                    if (spSoftwareMaster.createSmDatelck != null)
                    {
                        spSoftwareMaster.SmDatelck = (DateTime)spSoftwareMaster.createSmDatelck;
                    }

                    if (spSoftwareMaster.createSmDateul != null)
                    {
                        spSoftwareMaster.SmDateul = (DateTime)spSoftwareMaster.createSmDateul;
                    }

                    if (spSoftwareMaster.createSmCrdate != null)
                    {
                        spSoftwareMaster.SmCrdate = (DateTime)spSoftwareMaster.createSmCrdate;
                    }

                    if (spSoftwareMaster.createSmChgdate != null)
                    {
                        spSoftwareMaster.SmChgdate = (DateTime)spSoftwareMaster.createSmChgdate;
                    }

                    if (spSoftwareMaster.createSmFiledt != null)
                    {
                        spSoftwareMaster.SmChgdate = (DateTime)spSoftwareMaster.createSmFiledt;

                    }
                    if (spSoftwareMaster.createSmDateadd != null)
                    {
                        spSoftwareMaster.SmDateadd = (DateTime)spSoftwareMaster.createSmDateadd;
                    }
                    if (spSoftwareMaster.createSmUpddate != null)
                    {
                        spSoftwareMaster.SmUpddate = (DateTime)spSoftwareMaster.createSmUpddate;
                    }

                    if (spSoftwareMaster.createSmDatevup != null)
                    {
                        spSoftwareMaster.SmDatevup = (DateTime)spSoftwareMaster.createSmDatevup;
                    }

                    GetSoftwareMasterRepository().Create(spSoftwareMaster);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpSoftwareMaster spSoftwareMaster)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {

                try
               {
                    spSoftwareMaster.SmUpdate = DateTime.Now;
                    spSoftwareMaster.SmDateadd = (DateTime)spSoftwareMaster.createSmDateadd;
                    spSoftwareMaster.SmDatevup = (DateTime)spSoftwareMaster.createSmDatevup;
                    spSoftwareMaster.SmDatefil = (DateTime)spSoftwareMaster.createSmDatefil;
                    spSoftwareMaster.SmDatelck = (DateTime)spSoftwareMaster.createSmDatelck;
                    spSoftwareMaster.SmDateul = (DateTime)spSoftwareMaster.createSmDateul;
                    spSoftwareMaster.SmFiledt = (DateTime)spSoftwareMaster.createSmFiledt;
                    spSoftwareMaster.SmChgdate = (DateTime)spSoftwareMaster.createSmChgdate;
                    spSoftwareMaster.SmUpddate = (DateTime)spSoftwareMaster.createSmUpddate;
                    spSoftwareMaster.SmCrdate = (DateTime)spSoftwareMaster.createSmCrdate;

                    GetSoftwareMasterRepository().Update(spSoftwareMaster);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpSoftwareMaster Get(int SmRecno)
        {
            SpSoftwareMaster spSoftwareMaster = GetSoftwareMasterRepository().Get(SmRecno);
            return spSoftwareMaster;
        }

        public void Delete(int smRecno)
        {
            GetSoftwareMasterRepository().Delete(smRecno);
        }

        public List<SpSoftwareMaster> LinkedSoft1()
        {
            return GetSoftwareMasterRepository().LinkedSoft1List();
        }
        public SoftwareMasterListEnvelope programList(SoftwareMasterListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SoftwareMasterListHelper();
            }
            return GetSoftwareMasterRepository().programList(listHelper);
        }
        public void saveExcludeModifications(SpSoftwareMaster spSoftwareMaster)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    foreach (var swMaster in spSoftwareMaster.modificationList)
                    {
                        spSoftwareMaster.SmDatefil = (DateTime)spSoftwareMaster.createSmDatefil;
                        spSoftwareMaster.SmDatelck = (DateTime)spSoftwareMaster.createSmDatelck;
                        spSoftwareMaster.SmDateul = (DateTime)spSoftwareMaster.createSmDateul;
                        spSoftwareMaster.SmCrdate = (DateTime)spSoftwareMaster.createSmCrdate;
                        spSoftwareMaster.SmChgdate = (DateTime)spSoftwareMaster.createSmChgdate;
                        spSoftwareMaster.SmChgdate = (DateTime)spSoftwareMaster.createSmFiledt;
                        spSoftwareMaster.SmDateadd = (DateTime)spSoftwareMaster.createSmDateadd;
                        spSoftwareMaster.SmUpddate = (DateTime)spSoftwareMaster.createSmUpddate;
                        spSoftwareMaster.SmDatevup = (DateTime)spSoftwareMaster.createSmDatevup;

                        GetSoftwareMasterRepository().Create(spSoftwareMaster);
                        transaction.Commit();
                    }
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
    }
}
