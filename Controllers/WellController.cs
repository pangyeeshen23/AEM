using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Test.Dtos.Platforms;
using Test.Repositories.Wells;
using Test.Services.Wells;

namespace Test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class WellController : ControllerBase
    {
        private readonly IWellService _wellService;
        public WellController(
            IWellService wellService
        )
        {
            _wellService = wellService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var wells = await _wellService.GetAll();
                return Ok(wells);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Invalid username or password" });
            }
        }

        [HttpPut("Upsert")]
        public async Task<IActionResult> Upsert([FromBody] PlatformDto dto)
        {
            try
            {
                await _wellService.Upsert(dto.UniqueName, dto.Latitude, dto.Longitude);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Registration failed" });
            }
            return Ok(new { message = "Registration successful" });
        }
    }
}
