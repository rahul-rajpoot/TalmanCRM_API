using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SystemCodeManager : RootManager
    {
        public SystemCodeManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SystemCodeListEnvelope GetListEnvelope(SystemCodeListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SystemCodeListHelper();
            }
            return GetSystemCodeRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpClientSystem spSystemCode)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spSystemCode.CsCrlogin = "  ";
                    spSystemCode.CsUplogin = "  ";
                    spSystemCode.CsCrdate=DateTime.Now;
                    GetSystemCodeRepository().Create(spSystemCode);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating System Codes it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpClientSystem spSystemCode)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spSystemCode.CsUpdate = DateTime.Now;
                    spSystemCode.CsChgdate = DateTime.Now;
                    if (spSystemCode.CsCrlogin == null)
                    {
                        spSystemCode.CsCrlogin = "";
                    }
                    spSystemCode.CsUplogin = "  ";

                    /*if (spSystemCode.createPjCrdate != null)
                    {
                        spSystemCode.PjCrdate = (DateTime)spSystemCode.createPjCrdate;
                    }*/
                    GetSystemCodeRepository().Update(spSystemCode);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update System Codes it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpClientSystem Get(int CsRecno)
        {
            SpClientSystem spSystemCode = GetSystemCodeRepository().Get(CsRecno);
            return spSystemCode;
        }
        public void Delete(int CsRecno)
        {
            GetSystemCodeRepository().Delete(CsRecno);
        }
        public SystemCodeListEnvelope GetDropdownList()
        {
            return GetSystemCodeRepository().GetDropdownList();
        }
    }
}