using Microsoft.AspNetCore.StaticFiles;

namespace ShoeStore_View.Services.File
{
    public class FileServices
    {
        public static string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                      + "_"
                      + Guid.NewGuid().ToString().Substring(0, 4)
                      + Path.GetExtension(fileName);
        }
        public static IFormFile ConvertToIFormFile(string filePath)
        {
            if (!System.IO.File.Exists(filePath))
                return null;
            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                var formFile = new FormFile(fileStream, 0, fileStream.Length, "file", Path.GetFileName(filePath))
                {
                    Headers = new HeaderDictionary(),
                    ContentType = GetContentType(filePath)
                };

                return formFile;
            }
        }
        public static string GetContentType(string filePath)
        {
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(filePath, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }
    }
}
