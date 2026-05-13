using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;

namespace IsAuds.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportController : ControllerBase
{
    [HttpGet("events/get-import-template")]
    public IActionResult GetImportTemplate()
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Events Import");

        var headers = new[] { "Title", "Description", "StartDate", "EndDate", "Venue" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
        }

        // Add an example row
        ws.Cell(2, 1).Value = "Summer Music Festival";
        ws.Cell(2, 2).Value = "Annual outdoor concert";
        ws.Cell(2, 3).Value = new DateTime(2026, 7, 15, 18, 0, 0);
        ws.Cell(2, 4).Value = new DateTime(2026, 7, 15, 23, 0, 0);
        ws.Cell(2, 5).Value = "Central Arena";

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "events-import-template.xlsx");
    }
}