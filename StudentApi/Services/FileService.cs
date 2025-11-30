using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace StudentApi.Services
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file, string folderName);
        void DeleteFile(string filePath);
    }

    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly ILogger<FileService> _logger;

        public FileService(IWebHostEnvironment environment, IConfiguration configuration, ILogger<FileService> logger)
        {
            _environment = environment;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
                return null;

            try
            {
                // Use the EXACT folder name from your file system
                var basePath = "StudentFiles"; // Capital 'S' to match your folder

                var uploadsFolder = Path.Combine(_environment.WebRootPath, basePath, folderName);

                _logger.LogInformation("Saving file to: {UploadsFolder}", uploadsFolder);

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                    _logger.LogInformation("Created directory: {UploadsFolder}", uploadsFolder);
                }

                var safeFileName = Path.GetFileName(file.FileName);
                var uniqueFileName = $"{Guid.NewGuid()}_{safeFileName}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                _logger.LogInformation("File saved successfully. Path: /{BasePath}/{FolderName}/{FileName}",
                    basePath, folderName, uniqueFileName);

                // Return the path that matches your folder structure
                return $"/{basePath}/{folderName}/{uniqueFileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving file {FileName}", file.FileName);
                throw;
            }
        }

        public void DeleteFile(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                try
                {
                    var fullPath = Path.Combine(_environment.WebRootPath, filePath.TrimStart('/'));
                    _logger.LogInformation("Deleting file: {FullPath}", fullPath);

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                        _logger.LogInformation("File deleted: {FilePath}", fullPath);
                    }
                    else
                    {
                        _logger.LogWarning("File not found: {FilePath}", fullPath);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting file {FilePath}", filePath);
                }
            }
        }
    }
}