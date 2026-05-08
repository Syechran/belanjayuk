using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Dtos;
using BelanjaYuk.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly BelanjaYukDbContext _context;

        public AuthController(BelanjaYukDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
            {
                return BadRequest("Email sudah terdaftar.");
            }
            if (await _context.Users.AnyAsync(u => u.UserName == registerDto.UserName))
            {
                return BadRequest("Username sudah digunakan.");
            }

            var newUser = new User
            {
                IdUser = "USR" + Guid.NewGuid().ToString().Substring(0, 5),
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                IsActive = true,
                DateIn = DateTime.UtcNow,
                UserIn = "SYSTEM",
                IdGender = "GEN001"
            };

            var passwordHash = registerDto.Password;

            var newUserPassword = new UserPassword
            {
                IdUserPassword = "PWD" + Guid.NewGuid().ToString().Substring(0, 5),
                IdUser = newUser.IdUser,
                PasswordHashed = passwordHash,
                DateIn = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            _context.UserPasswords.Add(newUserPassword);

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Registrasi berhasil!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null)
            {
                return Unauthorized("Email atau password salah.");
            }

            var userPassword = await _context.UserPasswords.FirstOrDefaultAsync(p => p.IdUser == user.IdUser);

            if (userPassword == null || userPassword.PasswordHashed != loginDto.Password)
            {
                return Unauthorized("Email atau password salah.");
            }

            return Ok(new { Message = "Login berhasil!", UserId = user.IdUser, Name = user.FirstName });
        }
    }
}