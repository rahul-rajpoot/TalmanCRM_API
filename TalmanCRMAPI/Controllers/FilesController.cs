using EntityModel.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/api/file")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        public FilesController()
        {

        }


        [HttpGet("all-files")]
        public IActionResult GetAllFiles(string folderPath)
        {
            try
            {
                string[] files = Directory.GetFiles(folderPath);
                var keywords = new[] { "MX", "COREMETA", "DBCXREG", "SDTMETA", "SDTUSER" };
                var filteredFiles = files.Where(file => keywords.Any(keyword => file.Contains(keyword))).ToArray();

                List<string> fileList = new List<string>();

                foreach (var file in filteredFiles)
                {
                    fileList.Add(Path.GetFileName(file)); 
                }
                return Ok(fileList);
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
