using yousssef.Services.Interfaces;

namespace yousssef.Services.Implementations
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<FileUploadService> _logger;

        public FileUploadService(
            IWebHostEnvironment environment,
            ICloudinaryService cloudinaryService,
            IConfiguration configuration,
            ILogger<FileUploadService> logger)
        {
            _environment = environment;
            _cloudinaryService = cloudinaryService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided");

            // Check if Cloudinary is configured
            var useCloudinary = !string.IsNullOrEmpty(_configuration["CloudinarySettings:CloudName"]);

            if (useCloudinary)
            {
                // Upload to Cloudinary
                return await _cloudinaryService.UploadImageAsync(file, folder);
            }
            else
            {
                // Fallback to local storage
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                    throw new ArgumentException("Invalid file type. Only image files are allowed.");

                return await SaveFileAsync(file, folder);
            }
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided");

            // For non-image files (like PDFs), always use local storage
            return await SaveFileAsync(file, folder);
        }

        public async Task<List<string>> UploadMultipleImagesAsync(List<IFormFile> files, string folder)
        {
            var uploadedPaths = new List<string>();

            // Check if Cloudinary is configured
            var useCloudinary = !string.IsNullOrEmpty(_configuration["CloudinarySettings:CloudName"]);

            if (useCloudinary)
            {
                // Upload to Cloudinary
                return await _cloudinaryService.UploadMultipleImagesAsync(files, folder);
            }
            else
            {
                // Fallback to local storage
                foreach (var file in files)
                {
                    try
                    {
                        var path = await UploadImageAsync(file, folder);
                        uploadedPaths.Add(path);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error uploading file: {FileName}", file.FileName);
                    }
                }

                return uploadedPaths;
            }
        }

        public bool DeleteFile(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                    return false;

                // Check if it's a Cloudinary URL
                if (filePath.Contains("cloudinary.com"))
                {
                    // Delete from Cloudinary
                    var result = _cloudinaryService.DeleteImageAsync(filePath).GetAwaiter().GetResult();
                    return result;
                }
                else
                {
                    // Delete from local storage
                    var fullPath = Path.Combine(_environment.WebRootPath, filePath.TrimStart('/'));

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                        return true;
                    }

                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file: {FilePath}", filePath);
                return false;
            }
        }

        private async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return $"/uploads/{folder}/{uniqueFileName}";
        }
    }
}
