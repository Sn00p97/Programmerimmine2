using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public class LocalFileClient : IFileClient
    {
        private readonly string _filesRoot;

        public LocalFileClient(string filesRoot)
        {
            _filesRoot = filesRoot;
        }

        public async Task Save(string fileStore, string folder, string fileName, Stream inputStream)
        {
            var folderPath = GetFolderPath(fileStore, folder);
            var filePath = Path.Combine(folderPath, fileName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            using var fileStream = new FileStream(filePath, FileMode.Create);
            await inputStream.CopyToAsync(fileStream);
        }

        public Task Delete(string fileStore, string folder, string fileName)
        {
            var filePath = Path.Combine(GetFolderPath(fileStore, folder), fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

        public Task<Stream> Get(string fileStore, string folder, string fileName)
        {
            var filePath = Path.Combine(GetFolderPath(fileStore, folder), fileName);

            if (!File.Exists(filePath))
            {
                return Task.FromResult<Stream>(null);
            }

            Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return Task.FromResult(stream);
        }

        public Task<IList<string>> List(string fileStore, string folder)
        {
            var folderPath = GetFolderPath(fileStore, folder);
            IList<string> files = new List<string>();

            if (Directory.Exists(folderPath))
            {
                files = Directory.GetFiles(folderPath)
                    .Select(path => Path.GetFileName(path))
                    .OrderBy(name => name)
                    .ToList();
            }

            return Task.FromResult(files);
        }

        private string GetFolderPath(string fileStore, string folder)
        {
            return Path.Combine(_filesRoot, fileStore, folder);
        }
    }
}
