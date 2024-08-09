using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTeir.BusinessObjects
{
    public class StagingSupportEmailAttachmentManager : RootManager
    {

        public StagingSupportEmailAttachmentManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public StagingSupportEmailAttachmentListEnvelope GetListEnvelope(StagingSupportEmailAttachmentListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new StagingSupportEmailAttachmentListHelper();
            }
            return GetStagingSupportEmailAttachmentRepository().GetListEnvelope(listHelper);
        }
        //public void SaveData(StagingSupportEmailAttachment stagingSupportEmailAttachment)
        //{
        //    using (var transaction = this._ctx.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //    GetStagingSupportEmailAttachmentRepository().Create(stagingSupportEmailAttachment);
        //        }
        //        catch (Exception ex)
        //        {
        //            transaction.Rollback();
        //            throw new Exception("Problem while saving emails to DB: " + ex.StackTrace);
        //        }
        //    }
        //}

        //public void Update(StagingSupportEmailAttachment stagingSupportEmailAttachment)
        //{
        //    using (var transaction = this._ctx.Database.BeginTransaction())
        //    {

        //        try
        //        {

        //            GetStagingSupportEmailAttachmentRepository().Create(stagingSupportEmailAttachment);
        //            transaction.Commit();
        //        }
        //        catch (Exception e)
        //        {
        //            transaction.Rollback();
        //            throw new Exception("Problem while Update emails it's dependents in DB: " + e.StackTrace);
        //        }
        //    }
        //}

        public StagingSupportEmailAttachment Get(int Id)
        {
            StagingSupportEmailAttachment stagingSupportEmailAttachment = GetStagingSupportEmailAttachmentRepository().Get(Id);
            return stagingSupportEmailAttachment;
        }

        public List<StagingSupportEmailAttachment> GetListByid(int id)
        {
            List<StagingSupportEmailAttachment> stagingSupportEmailAttachmentList = GetStagingSupportEmailAttachmentRepository().GetListByid(id);

            return stagingSupportEmailAttachmentList;
        }
    }
    
}
