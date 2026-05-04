using Microsoft.AspNetCore.Mvc;
using MyFirstApp.Models;

namespace MyFirstApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private static List<User> users = new List<User>();

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(users);
    }

    [HttpPost]
    public IActionResult Create(User user)
    {
        user.Id = users.Count + 1;
        users.Add(user);
        return Ok(user);
    }
}