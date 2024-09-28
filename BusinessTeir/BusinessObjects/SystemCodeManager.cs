using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using static System.Net.Mime.MediaTypeNames;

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
        public ErrorMessageException Create(SpClientSystem spSystemCode)
        {
            ErrorMessageException response = new ErrorMessageException();

            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var SysCode = GetSystemCodeRepository().GetBySysCode(spSystemCode.CsSystem);
                    if (SysCode == null)
                    {
                        spSystemCode.CsCrlogin = "  ";
                        spSystemCode.CsUplogin = "  ";
                        spSystemCode.CsCrdate = DateTime.Now;
                        spSystemCode.CsUpdate = DateTime.Now;
                        spSystemCode.CsChgdate = DateTime.Now;
                        GetSystemCodeRepository().Create(spSystemCode);
                        transaction.Commit();
                    }
                    else {
                        response.errorMsg = "System Code " + spSystemCode.CsSystem + "  is Already Exists. ";
                    }
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating System Codes it's dependents in DB: " + e.StackTrace);
                    response.errorMsg = e.Message;
                }
            }
            return response;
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