using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    { 
        [HttpGet] 
        public string getstring()
        {
            return "welcome to my API";
        }
        [HttpGet]
        [Route("{id}")]
        public string getById(int id) 
        {
            return "hi" + id; 
        }
    }
}
