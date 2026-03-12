
namespace Core.Utilities
{
    public static class FileUtils
    {
        public static string GetAbsolutePath(this string relativePath)
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(baseDirectory, relativePath);
        }
    }
}