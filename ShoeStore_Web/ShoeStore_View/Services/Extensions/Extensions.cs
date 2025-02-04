namespace ShoeStore_View.Services.Extensions
{
    public static class Extensions
    {
        public static bool IsFileExtensionAllowed(this IFormFile file, string[] allowedExtensions)
        {
            var extension = Path.GetExtension(file.FileName);
            return allowedExtensions.Contains(extension);
        }
    }
}
