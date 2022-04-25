[HttpPost("check")]
public IActionResult Check([FromBody] Transaction tx)
{
    var isFraud = _engine.CheckFraud(tx);
    return Ok(new { IsFraud = isFraud });
}