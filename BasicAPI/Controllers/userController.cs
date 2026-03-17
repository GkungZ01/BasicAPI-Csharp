using Microsoft.AspNetCore.Mvc;
using BasicAPI.Data;
using BasicAPI.Models;

namespace TestBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class userController : Controller
{
    private readonly AppDbContext _context;

    public userController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("GetAll")]
    public IActionResult GetAll()
    {
        List<UserEntity> users = UserService.GetAll(_context);
        return Ok(users);
    }
}
