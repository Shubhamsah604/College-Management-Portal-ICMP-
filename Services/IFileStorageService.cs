namespace ISMTCollegePortal.Services;

public interface IFileStorageService
{
    Task<(string FilePath, string FileName)> SaveFileAsync(IFormFile file, string folder);
    Task DeleteFileAsync(string filePath);
    string GetFileUrl(string filePath);
}
