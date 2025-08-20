using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MiddlewareREvisit.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {

        [HttpGet]
        [Route("/error")]
        public IActionResult Get()
        {
            throw new Exception("There was a problem fulfilling the request....");
            
        
        }

        [HttpGet("exampel")]
        public IActionResult Get(int id)
        {
            if (id == 0)
            {
                throw new Exception("ID cannot be zero");

            }
            return Ok();


        }


    }
}
