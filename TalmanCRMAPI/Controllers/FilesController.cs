using EntityModel.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/file")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        public FilesController()
        {

        }

        [HttpGet("all-files/{filePath}")]
        public IActionResult GetAllFiles(string filePath)
        {
            List<string> fileList = new List<string>();
            try
            {
                string[] files = Directory.GetFiles(filePath);
                var keywords = new[] { "MX", "COREMETA", "DBCXREG", "SDTMETA", "SDTUSER" };
                var filteredFiles = files.Where(file => keywords.Any(keyword => file.Contains(keyword))).ToArray();

                foreach (var file in filteredFiles)
                {
                    fileList.Add(Path.GetFileName(file)); 
                }
                return Ok(fileList);
            }
            catch (DirectoryNotFoundException)
            {
                return BadRequest(fileList);
            }
            catch (Exception ex)
            {
                return BadRequest(fileList);
            }
        }
    }
}
