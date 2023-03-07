using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SettingManager : RootManager
    {
        public SettingManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public SettingListEnvelope GetListEnvelope(SettingListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SettingListHelper();
            }
            return GetSettingRepository().GetListEnvelope(listHelper);
        }

        public Setting Get(int recno)
        {
            return GetSettingRepository().Get(recno);
        }
        public void Create(Setting setting)
        {
            GetSettingRepository().Create(setting);
        }

        public void Update(Setting setting)
        {
            GetSettingRepository().Update(setting);
        }
    }
}
