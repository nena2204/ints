using ClosedXML.Excel;
using EventsManagement.Domain.Enums;
using IsAuds.Domain.Models;
using IsAuds.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace IsAuds.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportController : ControllerBase
{
    
    private readonly IExcelImportService _importService;
    private readonly IEventService _eventService;

    public ImportController(IExcelImportService importService, IEventService eventService)
    {
        _importService = importService;
        _eventService = eventService;
    }

    [HttpPost("events")]
    public async Task<IActionResult> ImportEvents(IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("No file uploaded");
        }

        var ext = Path.GetExtension(file.FileName).ToLower();
        if (ext != ".xlsx")
        {
            return BadRequest("Only .xlsx supported");
        }

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest("File exceeds 5 MB");

        using var stream = file.OpenReadStream();
        var result = await _importService.ImportEventsAsync(stream);

        if (result.HasErrors)
        {
            return Ok(new
            {
                success = false,
                totalRows = result.TotalRows,
                successCount = result.SuccessfulRecords.Count,
                errorCount = result.Errors.Count,
                errors = result.Errors
            });
        }

        var events = result.SuccessfulRecords.Select(dto => new Event
        {
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            VenueId = dto.VenueId,
            Status = EventStatus.Draft
        }).ToList();

        await _eventService.AddRangeAsync(events);

        return Ok(new
        {
            success = true,
            totalRows = result.TotalRows,
            createdCount = events.Count
        });
    }
    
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