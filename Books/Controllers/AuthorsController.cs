using Books.BL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Books.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                List<Author> authorList = Author.GetAllAuthors();
                return Ok(authorList);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
