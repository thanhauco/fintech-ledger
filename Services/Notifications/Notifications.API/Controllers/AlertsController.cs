[HttpPost("sms")]
public async Task<IActionResult> SendSms([FromBody] SmsRequest request)
{
    await _smsService.SendSmsAsync(request.Number, request.Message);
    return Ok();
}