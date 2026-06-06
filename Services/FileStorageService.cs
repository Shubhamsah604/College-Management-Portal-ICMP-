namespace ISMTCollegePortal.Services;

public class FileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;

    public FileStorageService(IWebHostEnvironment environment, IConfiguration configuration)
    {
        _environment = environment;
        _configuration = configuration;
    }

    public async Task<(string FilePath, string FileName)> SaveFileAsync(IFormFile file, string folder)
    {
        var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(uploadsRoot);

        var safeFileName = $"{Guid.NewGuid():N}_{Path.GetFileName(file.FileName)}";
        var physicalPath = Path.Combine(uploadsRoot, safeFileName);
        var relativePath = Path.Combine("uploads", folder, safeFileName).Replace('\\', '/');

        await using var stream = new FileStream(physicalPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return (relativePath, file.FileName);
    }

    public Task DeleteFileAsync(string filePath)
    {
        var physicalPath = Path.Combine(_environment.WebRootPath, filePath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(physicalPath))
            File.Delete(physicalPath);
        return Task.CompletedTask;
    }

    public string GetFileUrl(string filePath) => "/" + filePath.Replace('\\', '/');
}
