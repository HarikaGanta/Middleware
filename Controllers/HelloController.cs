using Microsoft.AspNetCore.Mvc;



[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public string Get() => "Hello from Controller!";

    [HttpGet("time")]
    public string GetTime() => DateTime.Now.ToString();
}
