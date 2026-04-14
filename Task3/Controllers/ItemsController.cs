using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("items")]
public class ItemsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { items = new[] { "item1", "item2" } });
    }

    [HttpPost]
    public IActionResult Create()
    {
        return Ok(new { status = "created" });
    }
}
