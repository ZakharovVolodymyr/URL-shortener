using Microsoft.AspNetCore.Mvc;
using Server.BusinessLogic;
using Domain;

namespace Server.Controllers;

[ApiController]
[Route("shorturl")]
public class ShortUrlController : ControllerBase
{
    private readonly IShortUrlService _service;

    public ShortUrlController(IShortUrlService service)
    {
        _service = service;
    }

    // POST /shorturl
    [HttpPost]
    public ActionResult<ShortUrlEntity> Create([FromBody] ShortUrlEntity request)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
            return BadRequest("URL is required.");

        var result = _service.Create(request.Url);

        return CreatedAtAction(nameof(GetByShortened), new { shortened = result.ShortenedUrl }, result);
    }

    // GET /shorturl/{shortened}
    [HttpGet("{shortened}")]
    public ActionResult<ShortUrlEntity> GetByShortened(string shortened)
    {
        var result = _service.GetByShortenedUrl(shortened);
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    // GET /shorturl
    [HttpGet]
    public ActionResult<IReadOnlyCollection<ShortUrlEntity>> GetAll()
    {
        var result = _service.GetAll();
        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser([FromRoute] int id)
    {
        _service.Remove(id);
        return NoContent();
    }
}
