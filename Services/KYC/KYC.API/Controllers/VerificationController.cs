[HttpPost("verify")]
public async Task<IActionResult> Verify([FromBody] VerificationRequest request)
{
    var result = await _verifier.VerifyDocumentAsync(request.Url);
    return Ok(new { Verified = result });
}