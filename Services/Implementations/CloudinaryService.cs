using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace yousssef.Services.Implementations
{
    public class CloudinaryService : Services.Interfaces.ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        private readonly ILogger<CloudinaryService> _logger;

        public CloudinaryService(IConfiguration configuration, ILogger<CloudinaryService> logger)
        {
            _logger = logger;

            // Get Cloudinary settings from appsettings.json
            var cloudName = configuration["CloudinarySettings:CloudName"];
            var apiKey = configuration["CloudinarySettings:ApiKey"];
            var apiSecret = configuration["CloudinarySettings:ApiSecret"];

            if (string.IsNullOrEmpty(cloudName) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret))
            {
                throw new InvalidOperationException("Cloudinary settings are not configured properly in appsettings.json");
            }

            var account = new Account(cloudName, apiKey, apiSecret);
            _cloudinary = new Cloudinary(account);
            _cloudinary.Api.Secure = true; // Use HTTPS
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("No file provided");
            }

            try
            {
                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    throw new ArgumentException($"Invalid file type. Allowed: {string.Join(", ", allowedExtensions)}");
                }

                // Validate file size (max 10MB)
                if (file.Length > 10 * 1024 * 1024)
                {
                    throw new ArgumentException("File size exceeds 10MB limit");
                }

                using var stream = file.OpenReadStream();

                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = $"portfolio/{folder}", // Organized in folders
                    Transformation = new Transformation()
                        .Quality("auto") // Auto quality optimization
                        .FetchFormat("auto"), // Auto format (WebP if supported)
                    UseFilename = true,
                    UniqueFilename = true,
                    Overwrite = false
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    _logger.LogInformation("Image uploaded successfully to Cloudinary: {PublicId}", uploadResult.PublicId);
                    return uploadResult.SecureUrl.ToString(); // Return HTTPS URL
                }
                else
                {
                    _logger.LogError("Cloudinary upload failed: {Error}", uploadResult.Error?.Message);
                    throw new Exception($"Image upload failed: {uploadResult.Error?.Message}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading image to Cloudinary");
                throw;
            }
        }

        public async Task<List<string>> UploadMultipleImagesAsync(List<IFormFile> files, string folder)
        {
            var uploadedUrls = new List<string>();

            foreach (var file in files)
            {
                try
                {
                    var url = await UploadImageAsync(file, folder);
                    uploadedUrls.Add(url);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error uploading file: {FileName}", file.FileName);
                    // Continue with other files
                }
            }

            return uploadedUrls;
        }

        public async Task<bool> DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                return false;
            }

            try
            {
                var publicId = GetPublicIdFromUrl(imageUrl);

                if (string.IsNullOrEmpty(publicId))
                {
                    _logger.LogWarning("Could not extract public ID from URL: {Url}", imageUrl);
                    return false;
                }

                var deletionParams = new DeletionParams(publicId)
                {
                    ResourceType = ResourceType.Image
                };

                var result = await _cloudinary.DestroyAsync(deletionParams);

                if (result.Result == "ok")
                {
                    _logger.LogInformation("Image deleted from Cloudinary: {PublicId}", publicId);
                    return true;
                }
                else
                {
                    _logger.LogWarning("Failed to delete image from Cloudinary: {Result}", result.Result);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image from Cloudinary: {Url}", imageUrl);
                return false;
            }
        }

        public string GetPublicIdFromUrl(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                return string.Empty;
            }

            try
            {
                // Cloudinary URL format: https://res.cloudinary.com/{cloud_name}/image/upload/{transformations}/{version}/{public_id}.{format}
                // Example: https://res.cloudinary.com/demo/image/upload/v1234567890/portfolio/profiles/abc123.jpg
                
                var uri = new Uri(imageUrl);
                var pathParts = uri.AbsolutePath.Split('/');

                // Find "upload" in the path
                var uploadIndex = Array.IndexOf(pathParts, "upload");
                if (uploadIndex == -1 || uploadIndex >= pathParts.Length - 1)
                {
                    return string.Empty;
                }

                // Get everything after "upload" (skip version if present)
                var publicIdParts = pathParts.Skip(uploadIndex + 1).ToList();
                
                // Skip version (starts with 'v' followed by numbers)
                if (publicIdParts.Count > 0 && publicIdParts[0].StartsWith("v") && publicIdParts[0].Length > 1)
                {
                    publicIdParts.RemoveAt(0);
                }

                // Join remaining parts and remove file extension
                var publicIdWithExtension = string.Join("/", publicIdParts);
                var publicId = Path.GetFileNameWithoutExtension(publicIdWithExtension);
                var folder = string.Join("/", publicIdParts.Take(publicIdParts.Count - 1));
                
                return string.IsNullOrEmpty(folder) ? publicId : $"{folder}/{publicId}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting public ID from URL: {Url}", imageUrl);
                return string.Empty;
            }
        }
    }
}
