using System;

namespace BusinessTeir.Framework.BusinessTier.Facade
{
    public interface IEnvironment
    {
        void ChangePassword(String oldPassword, String newPassword);
    }
}
