using Microsoft.AspNetCore.Mvc;
using Test.Dtos.Accounts;
using Test.Services.Accounts;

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

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                string token = await _accountService.Login(dto.Username, dto.Password);
                return Ok(new { message = "Login successful", token = token });   
            }
            catch(Exception)
            {
                return BadRequest(new { message = "Invalid username or password" });
            }
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                await _accountService.Register(dto.Username, dto.Password);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Registration failed" });
            }
            return Ok(new { message = "Registration successful" });
        }
    }
}
