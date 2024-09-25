using EntityModel.Models;
using System.Net;
using System.Net.Mail;

namespace DAOTier.UtilDtos
{
    public class UploadFileHelper
    {
        public static string SaveFileOnNetwork(string name, byte[] content)
        {
            try
            {
                string basePath = "file://dev-ts01/attachments/";
                //string basePath = @"C:\SrAttachment\";
                string filePath = basePath + name;

                using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                using (BinaryWriter writer = new BinaryWriter(fileStream))
                {
                    writer.Write(content);
                }

                return filePath;
            }
            catch(Exception ex)
            {
                return ex.ToString();
            }
        }
    }
}