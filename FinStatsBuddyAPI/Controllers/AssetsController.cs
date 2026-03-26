using FinStatsBuddyAPI.Models;
using FinStatsBuddyAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinStatsBuddyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase
    {
        private readonly CoinGeckoService _service;

        public AssetsController(CoinGeckoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAssets()
        {
            var btc = await _service.GetPrice("bitcoin");
            var eth = await _service.GetPrice("ethereum");

            var assets = new List<AssetModel>
            {
                new AssetModel
                {
                    Name="BTC",
                    Price=btc,
                    Recommendation="BUY"
                },
                new AssetModel
                {
                    Name="ETH",
                    Price=eth,
                    Recommendation="HOLD"
                }
            };

            return Ok(new { assets });
        }
    }
}