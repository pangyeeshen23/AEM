using Microsoft.AspNetCore.Mvc;
using Test.Dtos;
using Test.Services;

namespace Test.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public AccountController(
            IAccountService accountService
        )
        {
            _accountService = accountService;
        }

        [HttpGet("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                await _accountService.Login(dto.Username, dto.Password);
            }
            catch(Exception ex)
            {
                return BadRequest(new { message = "Invalid username or password" });
            }
            return Ok(new { message = "Login successful" });
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                await _accountService.RegisterAsync(dto.Username, dto.Password);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Registration failed" });
            }
            return Ok(new { message = "Registration successful" });
        }
    }
}
