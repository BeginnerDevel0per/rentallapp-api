using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RentallApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {



        [HttpGet]
        public IActionResult deneme()
        {
          return  Ok();
        }
        
    }
}
