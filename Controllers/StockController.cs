using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using stock_test_api.Data;
using stock_test_api.Models;

namespace stock_test_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : ControllerBase
    {
        private readonly StockDbContext _context;

        public StockController(StockDbContext context)
        {
            _context = context;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Stock stock)
        {
            _context.Stock.Add(stock);
            await _context.SaveChangesAsync();
            return Ok(stock);
        }

        // READ ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Stock
                .ToListAsync());
        }

        // READ BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var stock = await _context.Stock
                .FirstOrDefaultAsync(s => s.Stock_Id == id);

            return stock == null ? NotFound() : Ok(stock);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Stock stock)
        {
            if (id != stock.Stock_Id)
                return BadRequest();

            _context.Entry(stock).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var stock = await _context.Stock.FindAsync(id);
            if (stock == null)
                return NotFound();

            _context.Stock.Remove(stock);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
