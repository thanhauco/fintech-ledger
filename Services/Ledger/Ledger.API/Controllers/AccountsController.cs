[ResponseCache(Duration = 60)]
[HttpGet("{id}")]
public async Task<IActionResult> Get(Guid id)
{
    // ...
}