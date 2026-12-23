using GymSystem.Services.Interfaces;

namespace GymSystem.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly IHostEnvironment env;

        public AttachmentService(IHostEnvironment env)
        {
            this.env = env;
        }
        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;
            if (fileStream.Length > MaxFileSize) return null;
            var Extension=Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(Extension) || !AllowedExtensions.Contains(Extension)) return null;
            //Locate the folder
            var uploadFolderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(uploadFolderPath);
            //Make fileName Unique
            var storedFileName = $"{Guid.NewGuid()}{Extension}";
            //Full Path
            var fileFullPath = Path.Combine(uploadFolderPath, storedFileName);

            try
            {
                //copy to file stream
                using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
           


        }
        public bool Delete(string fileName, string folderName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(fullPath))
                {
                    return false;
                }
                File.Delete(fullPath);
                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;
            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(fullPath)) return null;
            var contentType = Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "applicatin/octet"
            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return (stream, contentType);
        }
        private string GetFolderPath(string folderName)
        {
            return Path.Combine(env.ContentRootPath, folderName);
        }

       
    }
}
