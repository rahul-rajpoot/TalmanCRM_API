using EntityModel.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/api/file")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        public FilesController()
        {

        }
        [HttpPost("save")]
        public async Task<IActionResult> SaveFile([FromBody] dynamic request)
        {
            if (request == null || string.IsNullOrEmpty(request) || string.IsNullOrEmpty(request))
            {
                return BadRequest("Invalid file data.");
            }

            try
            {
                // Define the path to the folder where the file should be saved
                var filePath = Path.Combine("YourFolderName", request);

                // Ensure the directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                // Write the file content to the specified path
                await System.IO.File.WriteAllTextAsync(filePath, request);

                return Ok("File saved successfully.");
            }
            catch (System.Exception ex)
            {
                // Log the error (ex.Message) and return a server error response
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("all-files")]
        public IActionResult GetAllFiles(string folderPath)
        {
            try
            {
                string[] files = Directory.GetFiles(folderPath);

                var filteredFiles = files.Where(file => file.Contains("MX")).ToArray();

                List<string> fileList = new List<string>();

                foreach (var file in filteredFiles)
                {
                    fileList.Add(Path.GetFileName(file)); // Get only file names, not full paths
                }
                return Ok(fileList);
            }
            catch (DirectoryNotFoundException)
            {
                return NotFound("The specified directory was not found.");
            }
            catch (Exception ex)
            {
                // Catch any other exceptions
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
