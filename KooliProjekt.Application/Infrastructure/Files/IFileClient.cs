using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public interface IFileClient
    {
        Task Save(string fileStore, string folder, string fileName, Stream inputStream);
        Task Delete(string fileStore, string folder, string fileName);
        Task<Stream> Get(string fileStore, string folder, string fileName);
        Task<IList<string>> List(string fileStore, string folder);
    }
}
