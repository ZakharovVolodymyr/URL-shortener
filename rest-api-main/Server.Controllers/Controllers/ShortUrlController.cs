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

    [HttpPost]
    public async Task<ActionResult<IEnumerable<ShortUrlEntity>>> Create([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Файл обязателен.");

        List<ShortUrlEntity> results = new();

        using (var reader = new StreamReader(file.OpenReadStream()))
        {
            while (!reader.EndOfStream)
            {
                var line = (await reader.ReadLineAsync())?.Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue; // пропускаем пустые строки

                // Разбиваем CSV строку по запятой
                var fields = line.Split(',');

                if (fields.Length < 5)
                {
                    //Console.WriteLine($"Строка пропущена: '{line}' (не хватает столбцов)");
                    continue;
                }

                try
                {
                    var person = new ShortUrlEntity
                    {
                        Name = fields[0],
                        DateOfBirth = DateTime.Parse(fields[1]),
                        Married = bool.Parse(fields[2]),
                        Phone = fields[3],
                        Salary = decimal.Parse(fields[4], System.Globalization.CultureInfo.InvariantCulture)
                    };

                    // Тут вместо _service.Create(line) вызываем сервис для сохранения PersonEntity
                    var result = _service.Create(person.Name, person.DateOfBirth, person.Married, person.Phone, person.Salary);
                    results.Add(result);
                }
                catch (Exception ex)
                {
                    //Console.WriteLine($"Ошибка при обработке строки '{line}': {ex.Message}");
                }
            }
        }

        if (results.Count == 0)
            return BadRequest("Файл не содержит корректных URL.");

        return Created(nameof(Create), results);
    }

    //// GET /shorturl/{shortened}
    //[HttpGet("{shortened}")]
    //public ActionResult<ShortUrlEntity> GetByShortened(string shortened)
    //{
    //    var result = _service.GetByShortenedUrl(shortened);
    //    if (result == null)
    //        return NotFound();

    //    return Ok(result);
    //}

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
