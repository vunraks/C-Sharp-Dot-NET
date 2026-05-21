using Microsoft.AspNetCore.Mvc;

namespace dz1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NamesController : ControllerBase
    {
        private static List<string> Names = new List<string>
        {
            "Alex",
            "John",
            "Mike",
            "Alex",
            "Sara"
        };

        [HttpPost("GetName")]
        public IActionResult GetByName([FromForm] string name)
        {
            var seeName = Names.Where(x => x == name).ToList();

            return Ok(seeName);
        }
    }
}