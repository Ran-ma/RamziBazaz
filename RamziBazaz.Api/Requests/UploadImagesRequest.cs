using Microsoft.AspNetCore.Http;

namespace RamziBazaz.Api.Requests;

public class UploadImagesRequest
{
    public List<IFormFile> Files { get; set; } = new();
}
