using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Test.Dtos.Platforms;
using Test.Services.Platforms;

namespace Test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class PlatformWellController : ControllerBase
    {
        private readonly IPlatformService _platformService;
        public PlatformWellController(
            IPlatformService platformService
        )
        {
            _platformService = platformService;
        }

        [HttpGet("GetPlatformsWellActual")]
        public async Task<IActionResult> GetPlatformsWellActual()
        {
            try
            {
                var platforms = await _platformService.GetPlatformsWellActual();
                return Ok(platforms);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Failed to retrieve platforms" });
            }
        }

        [HttpGet("GetPlatformsWellDummy")]
        public async Task<IActionResult> GetPlatformsWellDummy()
        {
            try
            {
                var platforms = await _platformService.GetPlatformsWellDummy();
                return Ok(platforms);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Failed to retrieve platforms" });
            }
        }


        [HttpPut("Upsert")]
        public async Task<IActionResult> Upsert([FromBody] UpsertPlatformDto dto)
        {
            try
            {
                await _platformService.Upsert(dto.UniqueName, dto.Latitude, dto.Longitude, dto.Wells);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Failed to upsert platform" });
            }
            return Ok(new { message = "Platform upserted successfully" });
        }
    }
}
