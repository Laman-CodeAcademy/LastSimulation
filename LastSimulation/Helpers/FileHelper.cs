namespace LastSimulation.Helpers
{
    public static class FileHelper
    {
        public static bool CheckType(this IFormFile file, string type)
        {
            return file.ContentType.Contains(type);
        }
        public static bool CheckSize(this IFormFile file, int mb)
        {
            return file.Length<mb*1024*1024;
        }

        public static async Task<string> FileUploadAsync(this IFormFile file, string folderPath)
        {
            var uniqueFileName = Guid.NewGuid().ToString() + file.FileName;
            var path = Path.Combine(folderPath,uniqueFileName);
            using FileStream stream = new(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return uniqueFileName;
        }

        public static void DeleteFile(string folderPath)
        {
            if (File.Exists(folderPath))
            {
                File.Delete(folderPath);        
            }
        }

    }
}
