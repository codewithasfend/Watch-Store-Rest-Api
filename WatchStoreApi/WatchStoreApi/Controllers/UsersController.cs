using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WatchStoreApi.Data;
using WatchStoreApi.Models;

namespace WatchStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private ApiDbContext dbContext;
        private IConfiguration config;
        public UsersController(ApiDbContext dbContext, IConfiguration config)
        {
            this.dbContext = dbContext;
            this.config = config;
        }

        // api/users/register
        [HttpPost("[action]")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            var existingUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
            if (existingUser != null)
            {
                return BadRequest("User with same email already exists...");
            }

            var passwordHasher = new PasswordHasher<User>();
            user.PasswordHash = passwordHasher.HashPassword(user, user.PasswordHash);

            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();
            return StatusCode(StatusCodes.Status201Created);
        }


        // api/users/login
        [HttpPost("[action]")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var currentUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (currentUser == null)
            {
                return NotFound("User not found.");
            }

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(currentUser, currentUser.PasswordHash, request.Password);
            if (result != PasswordVerificationResult.Success)
            {
                return NotFound("Invalid Password.");
            }
            // Generate JWT

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Claims

            var claims = new[]
            {
                new Claim(ClaimTypes.Email,request.Email),
                new Claim(ClaimTypes.Role, currentUser.Role)
            };

            var token = new JwtSecurityToken(issuer: config["Jwt:Issuer"], audience: config["Jwt:Audience"], claims: claims, expires: DateTime.Now.AddDays(60), signingCredentials: credentials);
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return new ObjectResult(new
            {
                access_token = jwt,
                token_type = "bearer",
                user_id = currentUser.Id,
                user_name = currentUser.Name
            });
        }

    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
