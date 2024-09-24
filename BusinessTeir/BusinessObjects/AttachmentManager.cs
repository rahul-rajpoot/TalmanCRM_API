using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class AttachmentManager : RootManager
    {
        public AttachmentManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public AttachmentListEnvelope GetListEnvelope(AttachmentListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new AttachmentListHelper();
            }
            return GetAttachmentRepository().GetListEnvelope(listHelper);
        }
        public FilterAttachmentListEnvelope GetFilterListEnvelope(AttachmentListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new AttachmentListHelper();
            }
            return GetAttachmentRepository().GetFilteredListEnvelope(listHelper);
        }
        public class FileByteWriterExample
        {
            public static void Main()
            {
                string filePath = @"C:\Path\To\Your\File.bin"; // Replace with your desired file path

                // Example byte array (you can replace this with your actual byte data)
                byte[] byteData = { 0x48, 0x65, 0x6C, 0x6C, 0x6F, 0x20, 0x57, 0x6F, 0x72, 0x6C, 0x64 };

                // Write byte data to file
                try
                {
                    using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                    using (BinaryWriter writer = new BinaryWriter(fileStream))
                    {
                        writer.Write(byteData);
                    }

                    Console.WriteLine("Byte data has been successfully written to file.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error writing file: {ex.Message}");
                }
            }
        }
        public void Create(SpAttachment spAttachment)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                { 
                    //string filePath = @"C:\SrAttachment\"; // Replace with your desired file path
                    //if (!Directory.Exists(filePath))
                    //{
                    //    // If it does not exist, create the directory
                    //    Directory.CreateDirectory(filePath);
                    //}
                    GetAttachmentRepository().Create(spAttachment);
                    //filePath = filePath + spAttachment.AtRecno+"_"+spAttachment.AtFname ;

                    string fileName = string.Format("{0}_{1}", spAttachment.AtRecno, spAttachment.AtFname);
                    string filePath = UploadFileHelper.SaveFileOnNetwork(fileName, spAttachment.AttachmentContent);
                    //using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                    //using (BinaryWriter writer = new BinaryWriter(fileStream))
                    //{
                    //    writer.Write(spAttachment.AttachmentContent);
                    //}
                    spAttachment.AtFname = filePath;
                    spAttachment.AtUpdate = DateTime.Now;
                    spAttachment.AtCrdate = DateTime.Now;
                    spAttachment.AtCrsfrn = this._signedInUserPrivilege.recno;
                    spAttachment.AtUpsfrn = this._signedInUserPrivilege.recno;
                    GetAttachmentRepository().Update(spAttachment);
                    transaction.Commit();

                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void CreateModAttachment(SpAttachment spAttachment)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string filePath = @"C:\ModAttachment\"; // Replace with your desired file path
                    if (!Directory.Exists(filePath))
                    {
                        // If it does not exist, create the directory
                        Directory.CreateDirectory(filePath);
                    }
                    GetAttachmentRepository().Create(spAttachment);
                    filePath = filePath + spAttachment.AtRecno + "_" + spAttachment.AtFname;
                    using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                    using (BinaryWriter writer = new BinaryWriter(fileStream))
                    {
                        writer.Write(spAttachment.AttachmentContent);
                    }
                    spAttachment.AtUpdate = DateTime.Now;
                    spAttachment.AtCrdate = DateTime.Now;
                    spAttachment.AtCrsfrn = this._signedInUserPrivilege.recno;
                    spAttachment.AtUpsfrn = this._signedInUserPrivilege.recno;
                    spAttachment.AtFname = filePath;
                    GetAttachmentRepository().Update(spAttachment);
                    transaction.Commit();

                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpAttachment spAttachment)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetAttachmentRepository().Update(spAttachment);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpAttachment Get(int AtRecno)
        {
            SpAttachment spAttachment = GetAttachmentRepository().Get(AtRecno);          
            return spAttachment;
        }
        public List<SpAttachment> GetListBySrNo(int srNo)
        {
            List<SpAttachment> spAttachmentList = GetAttachmentRepository().GetListBySrNo(srNo);
            
            return spAttachmentList;
        }
        public List<SpAttachment> GetListByMoRecno(int MoRecno)
        {
            List<SpAttachment> spAttachmentList = GetAttachmentRepository().GetListByModRecno(MoRecno);

            return spAttachmentList;
        }
        public void Delete(int atRecno)
        {
            GetAttachmentRepository().Delete(atRecno);
        }
    }
}
