namespace Simulation1.Utilities
{
    public static class FileUploadExtension
    {
        public static string SaveImage(this IFormFile formFile, IWebHostEnvironment env, string folder)
        {
            string path = Path.Combine(env.WebRootPath, folder);
            string fileName = formFile.FileName;
            string fullPath = Path.Combine(path, fileName);
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            using (FileStream strem = new FileStream(fullPath, FileMode.Create))
            {
                formFile.CopyTo(strem);
            }
            return fileName;
        }
    }
}