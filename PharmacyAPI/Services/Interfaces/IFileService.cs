using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace PharmacyAPI.Services.Interfaces
{
    public interface IFileService
    {
        Task<string> SavePrescriptionAsync(IFormFile file);
        Task DeleteFileAsync(string relativePath);
    }
}
