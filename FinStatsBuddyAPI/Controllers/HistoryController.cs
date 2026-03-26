using FinStatsBuddyAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinStatsBuddyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryController : ControllerBase
    {
        private readonly CoinGeckoService _service;

        public HistoryController(CoinGeckoService service)
        {
            _service = service;
        }

        [HttpGet("{asset}")]
        public async Task<IActionResult> GetHistory(string asset)
        {
            var history = await _service.GetHistory(asset);

            return Ok(history);
        }
    }
}