using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace lection312.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        // GET: api/<AuthController>
        [Authorize]
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<AuthController>/5
        [AllowAnonymous]
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return id.ToString();
        }

        // POST auth/register>
        [HttpPost("register")]
        public IActionResult Post([FromBody] string login, string password)
        {
            //return Ok($"new user, {login}, {password}");
            return Ok(GenerateToken(login, "visitor"));
        }

        private string GenerateToken(string userName, string role)
        {
            //Secret in app.config
            var secret = "12345678123456781234567812345678"; //32 bytes
            var key = Encoding.UTF8.GetBytes(secret);
            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>()
            {
                new(ClaimTypes.NameIdentifier, "123"),
                new(ClaimTypes.Role, role),
                new("login", userName),
                new("role", role),
                new("role", "guest")
            };

            var token = new JwtSecurityToken(
                credentials,
                claims claims, 
                expires: DateTime.UtcNow.AddMinutes(15)
                );
            return new JwtSecurityTokenHandler().WriteToken(Ok(token));
        }
    }
}
