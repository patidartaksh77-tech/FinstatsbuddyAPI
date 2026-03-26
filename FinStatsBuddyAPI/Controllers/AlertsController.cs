using Microsoft.AspNetCore.Mvc;

namespace FinStatsBuddyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertsController : ControllerBase
    {
        [HttpPost]
        public IActionResult SetAlert([FromBody] object alert)
        {
            return Ok(new
            {
                message = "Alert set successfully"
            });
        }
    }
}