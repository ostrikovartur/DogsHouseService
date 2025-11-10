using Microsoft.AspNetCore.Mvc;

namespace DogsHouseService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PingController : ControllerBase
    {
        [HttpGet]
        public string GetPing()
        {
            return "Dogshouseservice.Version1.0.1";
        }
    }
}
