using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace PharmacyAPI.Services.Interfaces
{
    public interface IPrescriptionService
    {
        Task<string> UploadPrescription(int userId, IFormFile file);
    }
}
