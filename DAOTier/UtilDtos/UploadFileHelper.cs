using EntityModel.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;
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
                string basePath = @"\\dev-ts01\attachments";
                string filePath = Path.Combine(basePath, name);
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