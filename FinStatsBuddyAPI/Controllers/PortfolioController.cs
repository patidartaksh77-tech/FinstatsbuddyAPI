using Microsoft.AspNetCore.Mvc;

namespace FinStatsBuddyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetPortfolio()
        {
            var portfolio = new
            {
                totalValue = 5800000,
                holdings = new
                {
                    BTC = 0.1,
                    ETH = 1.5
                }
            };

            return Ok(portfolio);
        }
    }
}