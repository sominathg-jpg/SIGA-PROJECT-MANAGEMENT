namespace SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces
{
    public interface IFileUpload
    {
       
            Task<string> UploadFileAsync(IFormFile file, string folderName = "uploads");
            void DeleteFile(string filePath);
        
    }
}
