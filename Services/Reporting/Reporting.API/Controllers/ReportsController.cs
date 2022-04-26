[HttpGet("statement/{accountId}")]
public async Task<IActionResult> GetStatement(string accountId)
{
    var pdf = await _exporter.ExportStatementAsync(accountId);
    return File(pdf, "application/pdf", "statement.pdf");
}