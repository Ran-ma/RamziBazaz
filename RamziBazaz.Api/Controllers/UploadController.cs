using Microsoft.AspNetCore.Mvc;
using RamziBazaz.Api.Requests;
using RamziBazaz.Core.DTOs;

namespace RamziBazaz.Api.Controllers
{
    [Route("api/upload")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public UploadController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost("hotel")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadHotelImage([FromForm] UploadImageRequest request)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
                return BadRequest("No file");

            if (file.Length > 5_000_000)
                return BadRequest("Max size 5MB");

            var folder = Path.Combine(_env.WebRootPath, "uploads", "hotels");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(folder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return Ok(ApiResponse<string>.Ok($"/uploads/hotels/{fileName}"));
        }

        [HttpPost("market")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMarketImage([FromForm] UploadImageRequest request)
        {
            var file = request.File;

            if (file == null || file.Length == 0)
                return BadRequest("No file");

            if (file.Length > 5_000_000)
                return BadRequest("Max size 5MB");

            var folder = Path.Combine(_env.WebRootPath, "uploads", "markets");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(folder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return Ok(ApiResponse<string>.Ok($"/uploads/markets/{fileName}"));
        }
    }
}


//using Microsoft.AspNetCore.Mvc;
//using RamziBazaz.Core.DTOs;

//namespace RamziBazaz.Api.Controllers;

//[Route("api/upload")]
//[ApiController]
//public class UploadController : ControllerBase
//{
//    private readonly IWebHostEnvironment _env;

//    public UploadController(IWebHostEnvironment env)
//    {
//        _env = env;
//    }

//    // =========================
//    // Upload hotel image
//    // POST: api/upload/hotel
//    // =========================
//    [HttpPost("hotel")]
//    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
//    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
//    public async Task<ActionResult<ApiResponse<string>>> UploadHotelImage([FromForm] IFormFile file)
//    {
//        if (file == null || file.Length == 0)
//            return BadRequest(ApiResponse<object>.Fail("No file uploaded", "NO_FILE"));

//        if (file.Length > 5_000_000)
//            return BadRequest(ApiResponse<object>.Fail("Max size 5MB", "FILE_TOO_LARGE"));

//        var folder = Path.Combine(_env.WebRootPath, "uploads", "hotels");

//        if (!Directory.Exists(folder))
//            Directory.CreateDirectory(folder);

//        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
//        var filePath = Path.Combine(folder, fileName);

//        await using var stream = new FileStream(filePath, FileMode.Create);
//        await file.CopyToAsync(stream);

//        var url = $"/uploads/hotels/{fileName}";

//        return Ok(ApiResponse<string>.Ok(url, "Image uploaded successfully"));
//    }

//    // =========================
//    // Upload market image
//    // POST: api/upload/market
//    // =========================
//    [HttpPost("market")]
//    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
//    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
//    public async Task<ActionResult<ApiResponse<string>>> UploadMarketImage([FromForm] IFormFile file)
//    {
//        if (file == null || file.Length == 0)
//            return BadRequest(ApiResponse<object>.Fail("No file uploaded", "NO_FILE"));

//        if (file.Length > 5_000_000)
//            return BadRequest(ApiResponse<object>.Fail("Max size 5MB", "FILE_TOO_LARGE"));

//        var folder = Path.Combine(_env.WebRootPath, "uploads", "markets");

//        if (!Directory.Exists(folder))
//            Directory.CreateDirectory(folder);

//        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
//        var filePath = Path.Combine(folder, fileName);

//        await using var stream = new FileStream(filePath, FileMode.Create);
//        await file.CopyToAsync(stream);

//        var url = $"/uploads/markets/{fileName}";

//        return Ok(ApiResponse<string>.Ok(url, "Image uploaded successfully"));
//    }
//}
