using RctDataFeed10.Shared.Services;

namespace RctDataFeed10.Web.Services;

public class FileDownloadService : IFileDownloadService
{
    public async Task<string> DownloadFileAsync(MemoryStream stream, string fileName)
    {
        var dataFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

        if (!Directory.Exists(dataFolderPath))
        {
            Directory.CreateDirectory(dataFolderPath);
        }

        var filePath = Path.Combine(dataFolderPath, fileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        {
            await stream.CopyToAsync(fileStream);
        }

        return $"Download Complete. The file has been saved to {filePath}";
    }
}
