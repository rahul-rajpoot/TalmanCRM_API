using System;

namespace BusinessTeir.Framework.BusinessTier.Facade
{
    public class SystemDrivers
    {
        private String _ipAddress;
        private Boolean _isAdmin;
        private Boolean _isUser;

        public SystemDrivers(String ipAddress, Boolean isAdmin, Boolean isUser)
        {
            this._ipAddress = ipAddress;
            this._isAdmin = isAdmin;
            this._isUser = isUser;
        }

        public String ipAddress
        {
            get { return _ipAddress; }
            set { _ipAddress = value; }
        }

        public Boolean isAdmin
        {
            get { return _isAdmin; }
            set { _isAdmin = value; }
        }

        public Boolean isUser
        {
            get { return _isUser; }
            set { _isUser = value; }
        }
    }
}