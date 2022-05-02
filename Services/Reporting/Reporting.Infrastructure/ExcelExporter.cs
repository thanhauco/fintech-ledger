using OfficeOpenXml;

public class ExcelExporter
{
    public byte[] ExportTransactions(IEnumerable<Transaction> transactions)
    {
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("Transactions");
        // Fill sheet
        return package.GetAsByteArray();
    }
}