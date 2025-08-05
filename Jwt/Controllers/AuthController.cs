using Jwt.DbContext;
using Jwt.Entities;
using Jwt.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Jwt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly JwtHelper _jwtHelper;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _jwtHelper = new JwtHelper(_configuration);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserEntity loginUser)
        {
            var user = _context.Users.FirstOrDefault(u =>
                u.Email == loginUser.Email && u.Password == loginUser.Password);

            if (user == null)
                return Unauthorized("Geçersiz kullanıcı adı veya şifre");

            var token = _jwtHelper.GenerateJwtToken(user);

            return Ok(new { token });
        }
    }


}

