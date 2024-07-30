using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class SettingRepository
    {
        private localdbContext _ctx;

        public SettingRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        
        public Setting Get()
        {
            Setting? setting = this._ctx.Settings.FirstOrDefault();
            return setting;
        }
        public Setting Create(Setting setting)
        {
            this._ctx.Settings.Add(setting);
            this._ctx.SaveChanges();
            return setting;
        }
        public void Update(Setting setting)
        {
            this._ctx.Settings.Update(setting);
            this._ctx.SaveChanges();
        }
    }
}
