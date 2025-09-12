using Microsoft.AspNetCore.Mvc;
using Server.BusinessLogic;

namespace Server.Controllers;

[ApiController]
[Route("go")]
public class RedirectController : ControllerBase
{
    private readonly IShortUrlService _service;

    public RedirectController(IShortUrlService service)
    {
        _service = service;
    }

    //// GET /go/{shortened}
    //[HttpGet("{shortened}")]
    //public IActionResult RedirectToOriginal(string shortened)
    //{
    //    var shortUrl = _service.GetByShortenedUrl(shortened);

    //    if (shortUrl == null)
    //        return NotFound("Shortened URL not found.");

    //    return Redirect(shortUrl.Url);
    //}
}
