using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Test.Dtos.Platforms;
using Test.Services.Platforms;

namespace Test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class PlatformController : ControllerBase
    {
        private readonly IPlatformService _platformService;
        public PlatformController(
            IPlatformService platformService
        )
        {
            _platformService = platformService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var platforms = await _platformService.GetAll();
                return Ok(platforms);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Failed to retrieve platforms" });
            }
        }

        [HttpPut("Upsert")]
        public async Task<IActionResult> Upsert([FromBody] PlatformDto dto)
        {
            try
            {
                await _platformService.Upsert(dto.UniqueName, dto.Latitude, dto.Longitude);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Failed to upsert platform" });
            }
            return Ok(new { message = "Platform upserted successfully" });
        }
    }
}
