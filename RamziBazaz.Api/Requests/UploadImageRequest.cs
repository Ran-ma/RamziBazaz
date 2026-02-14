using Microsoft.AspNetCore.Http;

namespace RamziBazaz.Api.Requests;

public class UploadImageRequest
{
    public IFormFile File { get; set; } = default!;
}
