using Microsoft.AspNetCore.Http;

namespace PharmacyAPI.DTOs
{
    public class PrescriptionUploadDto
    {
        public int UserId { get; set; }
        public IFormFile? File { get; set; }
    }
}
