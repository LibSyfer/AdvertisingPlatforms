using Microsoft.AspNetCore.Mvc;

namespace AdvertisingPlatforms.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdvertisingPlatformsController : ControllerBase
    {
        private readonly ILogger<AdvertisingPlatformsController> _logger;
        private readonly AdPlatformStorageService _storageService;

        public AdvertisingPlatformsController(ILogger<AdvertisingPlatformsController> logger, AdPlatformStorageService storageService)
        {
            _logger = logger;
            _storageService = storageService;
        }


        [HttpPost]
        public async Task<IActionResult> LoadPlatforms(IFormFile file, CancellationToken cancellationToken)
        {
            if (file.Length == 0)
            {
                return BadRequest("Empty file");
            }

            try
            {
                using var fileStream = file.OpenReadStream();
                _storageService.Load(fileStream);

                return Ok("Data success loaded");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing file");
                return StatusCode(500, "Error processing file");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPlatformByLocation(string location, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(location))
            {
                return BadRequest("Location parameter required");
            }

            var platforms = _storageService.Find(location);

            return Ok(platforms);
        }
    }
}
