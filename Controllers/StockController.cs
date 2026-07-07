using KilicDenizLogistic.Business;
using KilicDenizLogistic.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace KilicDenizLogistic.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : ControllerBase
    {
        private readonly IStockService _stockService;

        public StockController(IStockService stockService)
        {
            _stockService = stockService;
        }

        // Depoya Balık Girişi Yap (POST api/stock)
        [HttpPost]
        public async Task<IActionResult> Entry([FromBody] Stock stock)
        {
            var result = await _stockService.EntryStockAsync(stock);
            return Ok(result);
        }

        // Balıkları FIFO sırasına göre getir (GET api/stock/fifo?fishType=Levrek)
        [HttpGet("fifo")]
        public async Task<IActionResult> GetFifo([FromQuery] string fishType)
        {
            var result = await _stockService.GetFifoStocksAsync(fishType);
            return Ok(result);
        }
    }
}