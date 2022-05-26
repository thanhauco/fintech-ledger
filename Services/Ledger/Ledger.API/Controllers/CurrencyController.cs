[HttpGet("convert")]
public IActionResult Convert(decimal amount, string from, string to)
{
    var result = _converter.Convert(amount, from, to);
    return Ok(new { Amount = result });
}