using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

using Microsoft.EntityFrameworkCore;
using anhthu_asp.net.Data;
using anhthu_asp.net.Models;

namespace anhthu_asp.net.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoinsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CoinsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Coin>>> GetCoins()
        {
            return await _context.Coins.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Coin>> GetCoin(int id)
        {
            var coin = await _context.Coins.FindAsync(id);
            if (coin == null) return NotFound();
            return coin;
        }

        [HttpPost]
        public async Task<ActionResult<Coin>> PostCoin(Coin coin)
        {
            coin.LastUpdated = DateTime.Now;
            _context.Coins.Add(coin);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCoin), new { id = coin.Id }, coin);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCoin(int id, Coin coin)
        {
            if (id != coin.Id) return BadRequest();
            coin.LastUpdated = DateTime.Now;
            _context.Entry(coin).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoin(int id)
        {
            var coin = await _context.Coins.FindAsync(id);
            if (coin == null) return NotFound();
            _context.Coins.Remove(coin);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}