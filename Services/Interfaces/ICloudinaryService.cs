namespace yousssef.Services.Interfaces
{
    public interface ICloudinaryService
    {
        /// <summary>
        /// Upload an image to Cloudinary
        /// </summary>
        /// <param name="file">The image file to upload</param>
        /// <param name="folder">Folder name in Cloudinary (e.g., "profiles", "projects")</param>
        /// <returns>The public URL of the uploaded image</returns>
        Task<string> UploadImageAsync(IFormFile file, string folder);

        /// <summary>
        /// Upload multiple images to Cloudinary
        /// </summary>
        /// <param name="files">List of image files</param>
        /// <param name="folder">Folder name in Cloudinary</param>
        /// <returns>List of public URLs</returns>
        Task<List<string>> UploadMultipleImagesAsync(List<IFormFile> files, string folder);

        /// <summary>
        /// Delete an image from Cloudinary by URL
        /// </summary>
        /// <param name="imageUrl">The Cloudinary image URL</param>
        /// <returns>True if deleted successfully</returns>
        Task<bool> DeleteImageAsync(string imageUrl);

        /// <summary>
        /// Extract public ID from Cloudinary URL
        /// </summary>
        /// <param name="imageUrl">The Cloudinary URL</param>
        /// <returns>Public ID</returns>
        string GetPublicIdFromUrl(string imageUrl);
    }
}
