using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Dtos;
using BelanjaYuk.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellersController : ControllerBase
    {
        private readonly BelanjaYukDbContext _context;

        public SellersController(BelanjaYukDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSeller(RegisterSellerDto registerSellerDto)
        {
            if (await _context.Sellers.AnyAsync(s => s.IdUser == registerSellerDto.IdUser))
            {
                return BadRequest("User ini sudah memiliki toko.");
            }

            var newSeller = new Seller
            {
                IdUserSeller = "SEL" + Guid.NewGuid().ToString().Substring(0, 5),
                IdUser = registerSellerDto.IdUser,
                StoreName = registerSellerDto.StoreName,
                SellerDesc = registerSellerDto.SellerDesc,
                Address = registerSellerDto.Address,
                PhoneNumber = registerSellerDto.PhoneNumber,
                DateIn = DateTime.UtcNow
            };

            _context.Sellers.Add(newSeller);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Pendaftaran toko berhasil!", Seller = newSeller });
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<Seller>> GetSellerByUserId(string userId)
        {
            var seller = await _context.Sellers.FirstOrDefaultAsync(s => s.IdUser == userId);

            if (seller == null)
            {
                return NotFound("Seller tidak ditemukan untuk user ini.");
            }

            return Ok(seller);
        }
    }
}