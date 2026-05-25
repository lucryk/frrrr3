using Microsoft.AspNetCore.Mvc;
using Task3_SecureApi.Config;

namespace Task3_SecureApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly AppSettings _settings;

    public TestController(AppSettings settings)
    {
        _settings = settings;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { message = "Сервер работает", mode = _settings.Mode });
    }

    [HttpPost]
    public IActionResult Post([FromBody] object data)
    {
        return Ok(new { received = data, mode = _settings.Mode });
    }
}