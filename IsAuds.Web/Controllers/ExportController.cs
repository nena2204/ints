using IsAuds.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace IsAuds.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExportController:ControllerBase
{
    private readonly IExcelExportService _excelExportService;

    public ExportController(IExcelExportService excelExportService)
    {
        _excelExportService = excelExportService;
    }
    
    
    [HttpGet("resevations/{eventId}")]
    public async Task<IActionResult> ExportAsync(Guid eventId)
    {
        var bytes = await _excelExportService.ExportToExcel(eventId);
        
        return File(
            bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"reservations-{eventId:N}.xlsx"
        );
    }
}