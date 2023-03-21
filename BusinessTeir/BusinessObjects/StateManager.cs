using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTeir.BusinessObjects
{
    public class StateManager : RootManager
    {
        public StateManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public StateListEnvelope GetListEnvelope(StateListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new StateListHelper();
            }
            return GetStateRepository().GetListEnvelope(listHelper);
        }
        public State Get(int id)
        {
            return GetStateRepository().Get(id);
        }
        public void Create(State state)
        {
            GetStateRepository().Create(state);
        }
        public void Update(State state)
        {
            GetStateRepository().Update(state);
        }
        public StateListEnvelope GetDropdownList()
        {
            return GetStateRepository().GetDropdownList();
        }
    }
}
