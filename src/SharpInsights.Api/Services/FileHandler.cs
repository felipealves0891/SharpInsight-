using System.IO.Compression;

namespace SharpInsights.Api.Services
{
    public class FileHandler
    {
        private readonly IConfiguration _configuration;

        public FileHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> ImportFile(IFormFile file)
        {
            var path = _configuration["TempFolder"] ?? ".";
            var name = $"{Guid.NewGuid().ToString("N")}_{file.FileName}";
            var fullName = Path.Combine(path, name);

            using var stream = File.Create(fullName);
            await file.CopyToAsync(stream);

            return fullName;
        }

        public async Task<string> UnZipFile(string filename)
        {
            var path = _configuration["TempFolder"] ?? ".";
            var directory = Path.GetFileNameWithoutExtension(filename);
            var extractPath = Path.Combine(path, directory);

            ZipFile.ExtractToDirectory(filename, extractPath);
            return await Task.FromResult(extractPath);
        }

        public async Task<string?> FindSolution(string directory) 
        { 
            var files = Directory.GetFiles($"{directory}/");

            foreach (var file in files)
                if (file.EndsWith(".sln"))
                    return await Task.FromResult(file);

            return null;
        }
    }
}
