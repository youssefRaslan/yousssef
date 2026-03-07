namespace yousssef.Services.Interfaces
{
    public interface IFileUploadService
    {
        Task<string> UploadImageAsync(IFormFile file, string folder);
        Task<string> UploadFileAsync(IFormFile file, string folder);
        bool DeleteFile(string filePath);
        Task<List<string>> UploadMultipleImagesAsync(List<IFormFile> files, string folder);
    }
}
