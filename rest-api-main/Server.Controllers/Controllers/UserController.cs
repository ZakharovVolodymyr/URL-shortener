using Domain;
using Microsoft.AspNetCore.Mvc;
using Server.BusinessLogic;

namespace Server.Controllers.Controllers;

[Route("userRoute")]
public class UserController(IUserService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetUsers()
    {
        var users = service.GetAll();
        return Ok(users);
    }
    
    [HttpGet("{login}")]
    public IActionResult GetUser([FromRoute] string login, string password)
    {
        var user = service.Get(login, password);
        return user is null ? NotFound() : Ok(user);
    }
    
    [HttpPost]
    public IActionResult AddUser([FromBody] User user)
    {
        User tmp = service.Add(user);
        return Ok(tmp);
    }
    
    [HttpPut]
    public IActionResult UpdateUser([FromBody] User user)
    {
        service.Update(user);
        return NoContent();
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser([FromRoute] int id)
    {
        service.Remove(id);
        return NoContent();
    }
}