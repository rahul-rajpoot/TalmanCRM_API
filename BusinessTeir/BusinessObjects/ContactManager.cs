using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SpContactsManager : RootManager
    {
        public SpContactsManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ContactListEnvelope GetListEnvelope(ContactListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ContactListHelper();
            }
            return GetContactRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpContact spContact)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spContact.CtCrlogin = this._signedInUserPrivilege.loginId;
                    spContact.CtCrdate = DateTime.Now;
                    spContact.CtUpdate = DateTime.Now;
                    spContact.CtBirthdt = DateTime.Now;
                    spContact.CtChgdate = DateTime.Now;
                    spContact.CtCnfrmdt = DateTime.Now;
                    spContact.CtCrmlogid = spContact.CtEmail;
                    GetContactRepository().Create(spContact);
                    Login login = GetLoginRepository().GetByLoginId(spContact.CtCrmlogid);
                    if (login == null && spContact.CtCrmstatusf == true)
                    {
                        Login createLogin = new Login
                        {
                            LoginId = spContact.CtEmail,
                            Password = spContact.CtCrmpaswrd,
                            UserType = "C",
                            Name = spContact.CtName,
                            AuthToken = new Guid().ToString(),
                        };
                        login = GetLoginRepository().Create(createLogin);
                    }
                    if (spContact.CtCrmstatusf == true)
                    {
                        LoginRole loginOwner = new LoginRole
                        {
                            RecNo = 0,
                            LoginId = (int)login.RecNo,
                            EntityRecNo = spContact.CtRecno,
                        };
                        GetLoginRoleRepository().Create(loginOwner);
                    }

                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Contact it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpContact spContact)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spContact.CtCrdate = (DateTime)spContact.createCtCrdate;
                    spContact.CtUpdate = (DateTime)spContact.createCtUpdate;
                    spContact.CtBirthdt = (DateTime)spContact.createCtBirthdt;
                    spContact.CtChgdate = (DateTime)spContact.createCtChgdate;
                    spContact.CtCnfrmdt = (DateTime)spContact.createCtCnfrmdt;
                    GetContactRepository().Update(spContact);
                    if (spContact.CtCrmstatusf != true)
                    {
                        LoginRole loginRoles = GetLoginRoleRepository().GetByCtRecno(spContact.CtRecno);
                        if (loginRoles != null)
                        {
                            List<LoginRole> loginRoleList = GetLoginRoleRepository().GetListByLoginid(loginRoles.LoginId);
                            if (loginRoleList != null && loginRoleList.Count == 1)
                            {
                                GetLoginRepository().Delete(loginRoleList[0].EntityRecNo);
                            }
                            GetLoginRoleRepository().Delete(loginRoles);
                        }
                    }
                    else
                    {
                        LoginRole loginRoles = GetLoginRoleRepository().GetByCtRecno(spContact.CtRecno);
                        if (loginRoles == null)
                        {
                            Login login = GetLoginRepository().GetByLoginId(spContact.CtCrmlogid);
                            if (login == null)
                            {
                                Login createLogin = new Login
                                {
                                    LoginId = spContact.CtEmail,
                                    Password = spContact.CtCrmpaswrd,
                                    UserType = "C",
                                    Name = spContact.CtName,
                                    AuthToken = new Guid().ToString(),
                                };
                                login = GetLoginRepository().Create(createLogin);
                            }

                            LoginRole loginOwner = new LoginRole
                            {
                                RecNo = 0,
                                LoginId = (int)login.RecNo,
                                EntityRecNo = spContact.CtRecno,
                            };
                            GetLoginRoleRepository().Create(loginOwner);
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Contact it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpContact Get(int ctRec)
        {
            SpContact spContact = GetContactRepository().Get(ctRec);
            return spContact;
        }
        public List<SpContact> GetDetailByCtCuRecno(int ctCurecno)
        {
            return GetContactRepository().GetDetailByCtCuRecno(ctCurecno);
        }

        public List<SpContact> GetDropdownList()
        {
            return GetContactRepository().GetDropdownList();
        }
        public void Delete(int ctRecno)
        {
            LoginRole loginRoles = GetLoginRoleRepository().GetByCtRecno(ctRecno);
            if (loginRoles != null)
            {
                List<LoginRole> loginRoleList = GetLoginRoleRepository().GetListByLoginid(loginRoles.LoginId);
                if (loginRoleList != null && loginRoleList.Count == 1)
                {
                    GetLoginRepository().Delete(loginRoleList[0].EntityRecNo);
                }
                GetLoginRoleRepository().Delete(loginRoles);
            }
            GetContactRepository().Delete(ctRecno);
        }
        public ContactListEnvelope GetAllDropdownList()
        {
            return GetContactRepository().GetAllDropdownList();
        }

        public void ChangeStatus(int ctRecno, bool status)
        {
            GetContactRepository().ChangeStatus(ctRecno, status);
        }

        public void DetailConfirm(int ctRecno)
        {
            SpContact spContact = GetContactRepository().Get(ctRecno);
            spContact.CtCnfrmdt = DateTime.Now;
            GetContactRepository().Update(spContact);
        }
    }
}
